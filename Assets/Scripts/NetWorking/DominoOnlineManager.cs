using System;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

[RequireComponent(typeof(PhotonView))]
public class DominoOnlineManager : MonoBehaviourPunCallbacks
{
    [Header("Referencias")]
    [SerializeField] private DominoGameManager gameManager;

    private readonly HashSet<int> readyPlayers = new HashSet<int>();

    private bool gameInitialized;
    private int remoteDeckCount;
    private int opponentTileCount;
    private bool leavingRoom;

    public int OpponentTileCount => opponentTileCount;

    public int RemainingDeckTiles =>
        PhotonNetwork.IsMasterClient && gameManager != null
            ? gameManager.RemainingDeckTiles
            : remoteDeckCount;

    public DominoPlayer LocalPlayer
    {
        get
        {
            if (gameManager == null || !PhotonNetwork.InRoom)
                return null;

            return gameManager.GetPlayerByActorNumber(
                PhotonNetwork.LocalPlayer.ActorNumber
            );
        }
    }

    private void Awake()
    {
        if (gameManager == null)
            gameManager = FindFirstObjectByType<DominoGameManager>();
    }

    private void Start()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (gameManager == null)
        {
            Debug.LogError("No se encontró DominoGameManager para la partida online.");
            return;
        }

        if (PhotonNetwork.IsMasterClient)
        {
            readyPlayers.Add(PhotonNetwork.LocalPlayer.ActorNumber);
            TryStartOnlineGame();
        }
        else
        {
            photonView.RPC(nameof(RpcClientReady), RpcTarget.MasterClient);
        }
    }

    [PunRPC]
    private void RpcClientReady(PhotonMessageInfo info)
    {
        if (!PhotonNetwork.IsMasterClient ||
            gameInitialized ||
            info.Sender == null ||
            FindPhotonPlayer(info.Sender.ActorNumber) == null)
            return;

        readyPlayers.Add(info.Sender.ActorNumber);
        TryStartOnlineGame();
    }

    private void TryStartOnlineGame()
    {
        if (!PhotonNetwork.IsMasterClient ||
            gameInitialized ||
            PhotonNetwork.CurrentRoom == null ||
            PhotonNetwork.CurrentRoom.PlayerCount != 2 ||
            readyPlayers.Count < 2)
            return;

        Player[] photonPlayers = PhotonNetwork.PlayerList;

        Array.Sort(
            photonPlayers,
            (first, second) => first.ActorNumber.CompareTo(second.ActorNumber)
        );

        List<DominoPlayer> onlinePlayers = new List<DominoPlayer>();

        for (int i = 0; i < photonPlayers.Length; i++)
        {
            string playerName = string.IsNullOrEmpty(photonPlayers[i].NickName)
                ? "Jugador " + (i + 1)
                : photonPlayers[i].NickName;

            onlinePlayers.Add(
                new DominoPlayer(photonPlayers[i].ActorNumber, playerName)
            );
        }

        gameManager.InitializeOnlinePlayers(onlinePlayers);
        gameManager.StartOnlineGame();
        gameInitialized = true;

        UpdateOpponentCountForHost();
        BroadcastStateToOtherPlayers();
    }

    public void RequestPlayTile(int tileId, BoardSide side)
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (PhotonNetwork.IsMasterClient)
        {
            HostPlayTile(PhotonNetwork.LocalPlayer.ActorNumber, tileId, side);
        }
        else
        {
            photonView.RPC(
                nameof(RpcRequestPlayTile),
                RpcTarget.MasterClient,
                tileId,
                (int)side
            );
        }
    }

    [PunRPC]
    private void RpcRequestPlayTile(
        int tileId,
        int side,
        PhotonMessageInfo info)
    {
        if (PhotonNetwork.IsMasterClient && info.Sender != null)
        {
            HostPlayTile(
                info.Sender.ActorNumber,
                tileId,
                (BoardSide)side
            );
        }
    }

    private void HostPlayTile(int actor, int tileId, BoardSide side)
    {
        if (!IsPlayersTurn(actor) ||
            !gameManager.CanPlayTile(tileId, side) ||
            !gameManager.PlayTile(tileId, side))
            return;
        
        PlayTilePlacedSoundOnline();

        BroadcastStateToOtherPlayers();
    }

    public void RequestDrawTile()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (PhotonNetwork.IsMasterClient)
        {
            HostDrawTile(PhotonNetwork.LocalPlayer.ActorNumber);
        }
        else
        {
            photonView.RPC(nameof(RpcRequestDrawTile), RpcTarget.MasterClient);
        }
    }

    [PunRPC]
    private void RpcRequestDrawTile(PhotonMessageInfo info)
    {
        if (PhotonNetwork.IsMasterClient && info.Sender != null)
            HostDrawTile(info.Sender.ActorNumber);
    }

    private void HostDrawTile(int actor)
    {
        if (!IsPlayersTurn(actor) || !gameManager.CanDraw())
            return;

        if (gameManager.DrawTile())
            BroadcastStateToOtherPlayers();
    }

    public void RequestPassTurn()
    {
        if (!PhotonNetwork.InRoom)
            return;

        if (PhotonNetwork.IsMasterClient)
        {
            HostPassTurn(PhotonNetwork.LocalPlayer.ActorNumber);
        }
        else
        {
            photonView.RPC(nameof(RpcRequestPassTurn), RpcTarget.MasterClient);
        }
    }

    [PunRPC]
    private void RpcRequestPassTurn(PhotonMessageInfo info)
    {
        if (PhotonNetwork.IsMasterClient && info.Sender != null)
            HostPassTurn(info.Sender.ActorNumber);
    }

    private void HostPassTurn(int actor)
    {
        if (!IsPlayersTurn(actor) || !gameManager.CanPass())
            return;

        if (gameManager.PassTurn())
            BroadcastStateToOtherPlayers();
    }

    private bool IsPlayersTurn(int actor)
    {
        return gameInitialized &&
               gameManager != null &&
               gameManager.CurrentPlayer != null &&
               gameManager.CurrentPlayer.ActorNumber == actor;
    }

    private void BroadcastStateToOtherPlayers()
    {
        if (!PhotonNetwork.IsMasterClient ||
            !PhotonNetwork.InRoom ||
            gameManager == null)
            return;

        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (player.ActorNumber == PhotonNetwork.LocalPlayer.ActorNumber)
                continue;

            DominoOnlineSync snapshot = CreateSnapshotFor(player.ActorNumber);

            if (snapshot == null)
                continue;

            photonView.RPC(
                nameof(RpcReceiveState),
                player,
                JsonUtility.ToJson(snapshot)
            );
        }

        UpdateOpponentCountForHost();
    }

    private DominoOnlineSync CreateSnapshotFor(int recipientActor)
    {
        DominoPlayer localPlayer =
            gameManager.GetPlayerByActorNumber(recipientActor);

        if (localPlayer == null || gameManager.Players.Count != 2)
        {
            Debug.LogError("No se pudo crear el estado online para el jugador.");
            return null;
        }

        DominoOnlineSync snapshot = new DominoOnlineSync
        {
            localPlayerActorNumber = recipientActor,
            currentActorNumber = gameManager.CurrentPlayer != null
                ? gameManager.CurrentPlayer.ActorNumber
                : -1,
            deckCount = gameManager.RemainingDeckTiles,
            openingTileId = gameManager.OpeningTileId,
            opponentTileCount = GetOpponentTileCount(recipientActor),
            gameFinished = gameManager.IsGameFinished,
            winnerActorNumber = gameManager.WinnerActorNumber,
            message = gameManager.LastMessage
        };

        int playerCount = gameManager.Players.Count;
        snapshot.playerActorNumbers = new int[playerCount];
        snapshot.playerNames = new string[playerCount];

        for (int i = 0; i < playerCount; i++)
        {
            DominoPlayer player = gameManager.Players[i];
            snapshot.playerActorNumbers[i] = player.ActorNumber;
            snapshot.playerNames[i] = player.PlayerName;
        }

        snapshot.localHandTileIds = new int[localPlayer.TileCount];
        snapshot.localHandLeftValues = new int[localPlayer.TileCount];
        snapshot.localHandRightValues = new int[localPlayer.TileCount];

        for (int i = 0; i < localPlayer.TileCount; i++)
        {
            DominoTileData tile = localPlayer.Hand[i];
            snapshot.localHandTileIds[i] = tile.tileId;
            snapshot.localHandLeftValues[i] = (int)tile.leftValue;
            snapshot.localHandRightValues[i] = (int)tile.rightValue;
        }

        IReadOnlyList<DominoBoard.Placement> placements =
            gameManager.Board.Placements;

        snapshot.boardTileIds = new int[placements.Count];
        snapshot.boardLeftValues = new int[placements.Count];
        snapshot.boardRightValues = new int[placements.Count];
        snapshot.boardSides = new int[placements.Count];

        for (int i = 0; i < placements.Count; i++)
        {
            DominoBoard.Placement placement = placements[i];
            snapshot.boardTileIds[i] = placement.Tile.tileId;
            snapshot.boardLeftValues[i] = (int)placement.Tile.leftValue;
            snapshot.boardRightValues[i] = (int)placement.Tile.rightValue;
            snapshot.boardSides[i] = (int)placement.Side;
        }

        return snapshot;
    }

    [PunRPC]
    private void RpcReceiveState(string serializedState, PhotonMessageInfo info)
    {
        if (PhotonNetwork.IsMasterClient ||
            !PhotonNetwork.InRoom ||
            gameManager == null ||
            info.Sender == null ||
            PhotonNetwork.MasterClient == null ||
            info.Sender.ActorNumber != PhotonNetwork.MasterClient.ActorNumber)
            return;

        DominoOnlineSync snapshot =
            JsonUtility.FromJson<DominoOnlineSync>(serializedState);

        if (snapshot == null)
        {
            Debug.LogError("No se pudo interpretar el estado online recibido.");
            return;
        }

        int previousDeckCount = remoteDeckCount;
        int previousOpponentTileCount = opponentTileCount;
        remoteDeckCount = snapshot.deckCount;
        opponentTileCount = snapshot.opponentTileCount;

        if (!gameManager.ApplyOnlineSnapshot(snapshot))
        {
            remoteDeckCount = previousDeckCount;
            opponentTileCount = previousOpponentTileCount;
        }
    }

    private Player FindPhotonPlayer(int actor)
    {
        foreach (Player player in PhotonNetwork.PlayerList)
        {
            if (player.ActorNumber == actor)
                return player;
        }

        return null;
    }

    private int GetOpponentTileCount(int actor)
    {
        foreach (DominoPlayer player in gameManager.Players)
        {
            if (player.ActorNumber != actor)
                return player.TileCount;
        }

        return 0;
    }

    private void UpdateOpponentCountForHost()
    {
        if (!PhotonNetwork.InRoom)
            return;

        opponentTileCount = GetOpponentTileCount(
            PhotonNetwork.LocalPlayer.ActorNumber
        );

        gameManager.NotifyOnlineStateChanged();
    }
    public void SalirTodosAlMenu()
    {
        if (!PhotonNetwork.InRoom || leavingRoom)
            return;

        leavingRoom = true;

        photonView.RPC(
            nameof(RpcSalirTodosAlMenu),
            RpcTarget.All
        );
    }

    [PunRPC]
    private void RpcSalirTodosAlMenu()
    {
        if (!PhotonNetwork.InRoom)
            return;

        leavingRoom = true;
        PhotonNetwork.LeaveRoom();
    }

    public override void OnLeftRoom()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
    public void SalirIndividualAlMenu()
    {
        if (!PhotonNetwork.InRoom)
            return;

        PhotonNetwork.LeaveRoom();
    }
    [PunRPC]
    private void RPC_PlayTilePlacedSound()
    {
        DominoAudioEvents audio =
            FindFirstObjectByType<DominoAudioEvents>();

        if (audio != null)
            audio.PlayTilePlacedSound();
    }
    public void PlayTilePlacedSoundOnline()
    {
        photonView.RPC(
            nameof(RPC_PlayTilePlacedSound),
            RpcTarget.All
        );
    }
}
