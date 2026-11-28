
using System;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class DominoGameManager : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] private int tilesPerPlayer = 7;

    private DominoDeck deck;
    private DominoBoard board;
    private GameStateMachine stateMachine;

    private List<DominoPlayer> players = new List<DominoPlayer>();
    private int currentPlayerIndex;
    private int consecutivePasses;
    private bool gameFinished;
    private int winnerActorNumber = -1;

    private int openingTileId = -1;
    private int remoteDeckCount;

    private string lastMessage;

    // EVENTOS
    public event Action<DominoPlayer> OnTurnChanged;
    public event Action<DominoTileData, BoardSide> OnTilePlayed;
    public event Action<DominoPlayer, DominoTileData> OnTileDrawn;
    public event Action<DominoPlayer> OnPlayerPassed;
    public event Action<DominoPlayer, DominoPlayer> OnGameFinished;
    public event Action<string> OnMessage;
    public event Action OnOnlineStateChanged;

    public DominoPlayer CurrentPlayer =>
        players.Count > 0 &&
        currentPlayerIndex >= 0 &&
        currentPlayerIndex < players.Count
            ? players[currentPlayerIndex]
            : null;

    public IReadOnlyList<DominoPlayer> Players => players;

    public DominoBoard Board => board;

    public int RemainingDeckTiles =>
        PhotonNetwork.InRoom && !PhotonNetwork.IsMasterClient
            ? remoteDeckCount
            : deck != null ? deck.RemainingTiles() : 0;

    public bool IsGameFinished => gameFinished;

    public int OpeningTileId => openingTileId;

    public int WinnerActorNumber => winnerActorNumber;

    public string LastMessage => lastMessage;

    // INICIALIZACIÓN

    private void Awake()
    {
        deck = new DominoDeck();
        board = new DominoBoard();
        stateMachine = new GameStateMachine();
    }

    private void Update()
    {
        stateMachine?.Update();
    }
    private void ResetGame()
    {
        foreach (DominoPlayer player in players)
            player.ClearHand();

        players.Clear();

        deck.Clear();
        board.Clear();

        deck = new DominoDeck();
        deck.Shuffle();

        currentPlayerIndex = 0;
        consecutivePasses = 0;

        gameFinished = false;
        winnerActorNumber = -1;
        openingTileId = -1;
        remoteDeckCount = 0;
        lastMessage = string.Empty;
    }
    // REPARTIR FICHAS
    public void DealTiles()
    {
        deck.Shuffle();

        foreach (DominoPlayer player in players)
        {
            for (int i = 0; i < tilesPerPlayer; i++)
            {
                DominoTileData tile = deck.Draw();

                if (tile != null)
                    player.AddTile(tile);
            }
        }

        Debug.Log("Fichas restantes: " + deck.RemainingTiles());

        NotifyMessage("Se repartieron las fichas.");
    }

    // INICIO DE PARTIDA ONLINE

    public void InitializeOnlinePlayers(List<DominoPlayer> onlinePlayers)
    {
        if (onlinePlayers == null || onlinePlayers.Count != 2)
        {
            Debug.LogError("Se necesitan exactamente 2 jugadores online.");
            return;
        }

        ResetGame();

        players.AddRange(onlinePlayers);

        Debug.Log("Jugadores preparados para la partida online: " + players.Count);
    }

    public void StartOnlineGame()
    {
        if (players.Count != 2)
        {
            Debug.LogError("La partida online necesita exactamente 2 jugadores.");
            return;
        }

        stateMachine.ChangeState(new DealState(this));
    }

    // PRIMER TURNO

    public void StartFirstTurn()
    {
        if (players.Count != 2)
            return;

        currentPlayerIndex = FindOpeningPlayer(out openingTileId);

        stateMachine.ChangeState(new TurnState(this));

        DominoTileData openingTile = CurrentPlayer.GetTile(openingTileId);

        string openingTileName =
            CompatibilityMatrix.GetConceptName(openingTile.leftValue) +
            " - " +
            CompatibilityMatrix.GetConceptName(openingTile.rightValue);

        NotifyMessage(
            "Abre " + CurrentPlayer.PlayerName +
            " con " + openingTileName + "."
        );
    }

    private int FindOpeningPlayer(out int tileId)
    {
        int openingPlayerIndex = 0;
        int highestDouble = -1;
        int highestTileValue = -1;

        tileId = -1;

        for (int playerIndex = 0; playerIndex < players.Count; playerIndex++)
        {
            foreach (DominoTileData tile in players[playerIndex].Hand)
            {
                if (tile.leftValue == tile.rightValue)
                {
                    int value = (int)tile.leftValue;

                    if (value > highestDouble)
                    {
                        highestDouble = value;
                        openingPlayerIndex = playerIndex;
                        tileId = tile.tileId;
                    }
                }
                else if (highestDouble < 0)
                {
                    int value = (int)tile.leftValue + (int)tile.rightValue;

                    if (value > highestTileValue)
                    {
                        highestTileValue = value;
                        openingPlayerIndex = playerIndex;
                        tileId = tile.tileId;
                    }
                }
            }
        }

        return openingPlayerIndex;
    }

    // JUGAR FICHA

    public bool CanPlayTile(int tileId, BoardSide side)
    {
        if (gameFinished || CurrentPlayer == null)
            return false;

        DominoTileData tile = CurrentPlayer.GetTile(tileId);

        if (tile == null)
            return false;

        if (board.IsEmpty() &&
            openingTileId >= 0 &&
            tileId != openingTileId)
            return false;

        return board.CanPlace(tile, side);
    }

    public bool PlayTile(int tileId, BoardSide side)
    {
        if (gameFinished || CurrentPlayer == null)
            return false;

        DominoTileData tile = CurrentPlayer.GetTile(tileId);

        if (tile == null)
        {
            NotifyMessage("No tienes esa ficha en tu mano.");
            return false;
        }

        if (board.IsEmpty() &&
            openingTileId >= 0 &&
            tileId != openingTileId)
        {
            NotifyMessage(
                "Debes iniciar con la ficha doble más alta; " +
                "si nadie tiene dobles, con la ficha de mayor valor."
            );

            return false;
        }

        if (!board.CanPlace(tile, side))
        {
            NotifyMessage(
                "No puedes colocar esa ficha a la " +
                (side == BoardSide.Left ? "izquierda" : "derecha") +
                ": debe coincidir con el ingrediente abierto."
            );

            return false;
        }

        if (!board.TryPlace(tile, side, out string error))
        {
            NotifyMessage(error);
            return false;
        }

        DominoTileData playedTile = CurrentPlayer.RemoveTile(tileId);

        consecutivePasses = 0;
        openingTileId = -1;

        OnTilePlayed?.Invoke(playedTile, side);

        NotifyMessage(CurrentPlayer.PlayerName + " colocó una ficha.");

        if (CurrentPlayer.TileCount == 0)
        {
            FinishGame(CurrentPlayer);
            return true;
        }

        ChangePlayer();

        return true;
    }

    // ROBAR FICHA

    public bool CanDraw()
    {
        return !gameFinished &&
               CurrentPlayer != null &&
               !board.HasAnyValidMove(CurrentPlayer.Hand) &&
               RemainingDeckTiles > 0;
    }

    public bool DrawTile()
    {
        if (gameFinished || CurrentPlayer == null)
            return false;

        if (board.HasAnyValidMove(CurrentPlayer.Hand))
        {
            NotifyMessage("No puedes robar si ya tienes una jugada válida.");
            return false;
        }

        if (deck.RemainingTiles() <= 0)
        {
            NotifyMessage("No quedan fichas para robar.");
            return false;
        }

        stateMachine.ChangeState(new DrawState(this));

        DominoTileData tile = deck.Draw();

        if (tile == null)
            return false;

        CurrentPlayer.AddTile(tile);

        OnTileDrawn?.Invoke(CurrentPlayer, tile);

        if (board.HasAnyValidMove(CurrentPlayer.Hand))
        {
            NotifyMessage(
                CurrentPlayer.PlayerName +
                " robó una ficha y ahora tiene una jugada válida."
            );
        }
        else if (deck.RemainingTiles() == 0)
        {
            NotifyMessage(
                CurrentPlayer.PlayerName +
                " robó la última ficha, pero no puede jugar. " +
                "Ahora puede pasar el turno."
            );
        }
        else
        {
            NotifyMessage(
                CurrentPlayer.PlayerName +
                " robó una ficha. No puede jugar; debe robar otra."
            );
        }

        return true;
    }

    // PASAR TURNO

    public bool CanPass()
    {
        return !gameFinished &&
               CurrentPlayer != null &&
               !board.HasAnyValidMove(CurrentPlayer.Hand) &&
               RemainingDeckTiles == 0;
    }

    public bool PassTurn()
    {
        if (gameFinished || CurrentPlayer == null)
            return false;

        if (board.HasAnyValidMove(CurrentPlayer.Hand))
        {
            NotifyMessage("No puedes pasar si tienes una jugada válida.");
            return false;
        }

        if (deck.RemainingTiles() > 0)
        {
            NotifyMessage("Todavía quedan fichas para robar; no puedes pasar.");
            return false;
        }

        OnPlayerPassed?.Invoke(CurrentPlayer);

        consecutivePasses++;

        NotifyMessage(
            CurrentPlayer.PlayerName +
            " pasó porque no tiene jugadas y el pozo está vacío."
        );

        if (consecutivePasses >= players.Count)
        {
            FinishBlockedGame();
            return true;
        }

        ChangePlayer();

        return true;
    }

    // CAMBIAR TURNO

    private void ChangePlayer()
    {
        if (players.Count == 0)
            return;

        currentPlayerIndex++;

        if (currentPlayerIndex >= players.Count)
            currentPlayerIndex = 0;

        stateMachine.ChangeState(new TurnState(this));

        if (!board.HasAnyValidMove(CurrentPlayer.Hand) &&
            deck.RemainingTiles() > 0)
        {
            stateMachine.ChangeState(new DrawState(this));
        }
    }

    // FINALIZAR PARTIDA

    private void FinishGame(DominoPlayer winner)
    {
        DominoPlayer loser = players.Find(player => player != winner);

        gameFinished = true;
        winnerActorNumber = winner.ActorNumber;

        stateMachine.ChangeState(new GameOverState());

        OnGameFinished?.Invoke(winner, loser);

        NotifyMessage(
            winner.PlayerName + " ganó la partida al quedarse sin fichas."
        );
    }

    private void FinishBlockedGame()
    {
        gameFinished = true;
        winnerActorNumber = -1;
        stateMachine.ChangeState(new GameOverState());

        NotifyMessage("La partida terminó bloqueada; nadie se quedó sin fichas.");
    }

    // NOTIFICACIONES

    public void NotifyTurnChanged()
    {
        OnTurnChanged?.Invoke(CurrentPlayer);
    }

    public void NotifyMessage(string message)
    {
        lastMessage = message;

        Debug.Log(message);

        OnMessage?.Invoke(message);
    }

    public void NotifyOnlineStateChanged()
    {
        OnOnlineStateChanged?.Invoke();
    }

    // JUGADORES ONLINE

    public DominoPlayer GetPlayerByActorNumber(int actorNumber)
    {
        return players.Find(player => player.ActorNumber == actorNumber);
    }

    // SINCRONIZACIÓN ONLINE

    public bool ApplyOnlineSnapshot(DominoOnlineSync snapshot)
    {
        if (snapshot == null ||
            snapshot.playerActorNumbers == null ||
            snapshot.playerNames == null ||
            snapshot.playerActorNumbers.Length != 2 ||
            snapshot.playerNames.Length != 2 ||
            snapshot.localHandTileIds == null ||
            snapshot.localHandLeftValues == null ||
            snapshot.localHandRightValues == null ||
            snapshot.localHandTileIds.Length != snapshot.localHandLeftValues.Length ||
            snapshot.localHandTileIds.Length != snapshot.localHandRightValues.Length ||
            snapshot.boardTileIds == null ||
            snapshot.boardLeftValues == null ||
            snapshot.boardRightValues == null ||
            snapshot.boardSides == null ||
            snapshot.boardTileIds.Length != snapshot.boardLeftValues.Length ||
            snapshot.boardTileIds.Length != snapshot.boardRightValues.Length ||
            snapshot.boardTileIds.Length != snapshot.boardSides.Length ||
            snapshot.deckCount < 0 ||
            snapshot.opponentTileCount < 0 ||
            Array.IndexOf(snapshot.playerActorNumbers, snapshot.localPlayerActorNumber) < 0 ||
            Array.IndexOf(snapshot.playerActorNumbers, snapshot.currentActorNumber) < 0 ||
            (snapshot.gameFinished &&
             snapshot.winnerActorNumber != -1 &&
             Array.IndexOf(snapshot.playerActorNumbers, snapshot.winnerActorNumber) < 0))
        {
            Debug.LogError("El estado online recibido está incompleto o es inválido.");
            return false;
        }

        if (!PhotonNetwork.InRoom ||
            snapshot.localPlayerActorNumber != PhotonNetwork.LocalPlayer.ActorNumber)
        {
            Debug.LogError("El estado online recibido no corresponde a este jugador.");
            return false;
        }

        bool playersMatch = players.Count == snapshot.playerActorNumbers.Length;

        if (playersMatch)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].ActorNumber != snapshot.playerActorNumbers[i])
                {
                    playersMatch = false;
                    break;
                }
            }
        }

        if (!playersMatch)
        {
            ResetGame();

            for (int i = 0; i < snapshot.playerActorNumbers.Length; i++)
            {
                players.Add(new DominoPlayer(
                    snapshot.playerActorNumbers[i],
                    snapshot.playerNames[i]
                ));
            }
        }

        DominoPlayer localPlayer =
            GetPlayerByActorNumber(snapshot.localPlayerActorNumber);

        if (localPlayer == null)
        {
            Debug.LogError("No se encontró al jugador local en el estado online.");
            return false;
        }

        foreach (DominoPlayer player in players)
            player.ClearHand();

        for (int i = 0; i < snapshot.localHandTileIds.Length; i++)
        {
            localPlayer.AddTile(new DominoTileData(
                snapshot.localHandTileIds[i],
                (FoodIngredient)snapshot.localHandLeftValues[i],
                (FoodIngredient)snapshot.localHandRightValues[i]
            ));
        }

        DominoBoard synchronizedBoard = new DominoBoard();

        for (int i = 0; i < snapshot.boardTileIds.Length; i++)
        {
            DominoTileData tile = new DominoTileData(
                snapshot.boardTileIds[i],
                (FoodIngredient)snapshot.boardLeftValues[i],
                (FoodIngredient)snapshot.boardRightValues[i]
            );

            if (!synchronizedBoard.TryPlace(
                tile,
                (BoardSide)snapshot.boardSides[i],
                out string error))
            {
                Debug.LogError("No se pudo reconstruir el tablero online: " + error);
                return false;
            }
        }

        int currentIndex = Array.IndexOf(
            snapshot.playerActorNumbers,
            snapshot.currentActorNumber
        );

        board = synchronizedBoard;
        currentPlayerIndex = currentIndex;

        openingTileId = snapshot.openingTileId;
        remoteDeckCount = snapshot.deckCount;
        winnerActorNumber = snapshot.winnerActorNumber;

        bool wasGameFinished = gameFinished;
        gameFinished = snapshot.gameFinished;

        if (gameFinished)
        {
            stateMachine.ChangeState(new GameOverState());

            if (!wasGameFinished)
            {
                DominoPlayer winner =
                    GetPlayerByActorNumber(snapshot.winnerActorNumber);

                DominoPlayer loser = players.Find(player => player != winner);

                if (winner != null)
                    OnGameFinished?.Invoke(winner, loser);
            }
        }
        else
        {
            stateMachine.ChangeState(new TurnState(this));
        }

        if (!string.IsNullOrEmpty(snapshot.message))
            NotifyMessage(snapshot.message);

        OnOnlineStateChanged?.Invoke();

        return true;
    }
}
