
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;

public class DominoUIManager : MonoBehaviour
{
    [Header("Game Manager")]
    [SerializeField] private DominoGameManager gameManager;

    [Header("Vistas")]
    [SerializeField] private DominoHandView playerHandView;
    [SerializeField] private DominoOpponentHandView opponentHandView;
    [SerializeField] private DominoBoardView boardView;

    [Header("Textos")]
    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text opponentInfoText;
    [SerializeField] private TMP_Text messageText;
    [SerializeField] private TMP_Text deckCountText;

    [Header("Botones del juego")]
    [SerializeField] private Button drawButton;
    [SerializeField] private Button passButton;
    [SerializeField] private Button playLeftButton;
    [SerializeField] private Button playRightButton;

    [Header("Online")]
    [SerializeField] private DominoOnlineActions onlineActions;
    [SerializeField] private DominoOnlineManager onlineManager;

    [Header("Paneles de resultado")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject losePanel;

    [Header("Botones de resultado")]
    [SerializeField] private Button winReturnButton;
    [SerializeField] private Button loseReturnButton;

    private int selectedTileId = -1;

    private void Awake()
    {
        if (onlineActions == null)
            onlineActions = FindFirstObjectByType<DominoOnlineActions>();

        if (onlineManager == null)
            onlineManager = FindFirstObjectByType<DominoOnlineManager>();
    }

    private void OnEnable()
    {
        if (gameManager != null)
        {
            gameManager.OnTurnChanged += HandleTurnChanged;
            gameManager.OnTilePlayed += HandleTilePlayed;
            gameManager.OnTileDrawn += HandleTileDrawn;
            gameManager.OnMessage += HandleMessage;
            gameManager.OnGameFinished += HandleGameFinished;
            gameManager.OnOnlineStateChanged += HandleOnlineStateChanged;
        }

        if (playerHandView != null)
            playerHandView.OnTileSelected += HandleTileSelected;

        if (drawButton != null)
            drawButton.onClick.AddListener(DrawTile);

        if (passButton != null)
            passButton.onClick.AddListener(PassTurn);

        if (playLeftButton != null)
            playLeftButton.onClick.AddListener(PlayLeft);

        if (playRightButton != null)
            playRightButton.onClick.AddListener(PlayRight);
        
        if (winReturnButton != null)
            winReturnButton.onClick.AddListener(ReturnToMenuAfterGame);

        if (loseReturnButton != null)
            loseReturnButton.onClick.AddListener(ReturnToMenuAfterGame);
    }

    private void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);

        if (losePanel != null)
            losePanel.SetActive(false);

        RefreshAll();

        
        if (gameManager != null && gameManager.IsGameFinished)
            ShowResultPanels();
    }

    private void OnDisable()
    {
        if (gameManager != null)
        {
            gameManager.OnTurnChanged -= HandleTurnChanged;
            gameManager.OnTilePlayed -= HandleTilePlayed;
            gameManager.OnTileDrawn -= HandleTileDrawn;
            gameManager.OnMessage -= HandleMessage;
            gameManager.OnGameFinished -= HandleGameFinished;
            gameManager.OnOnlineStateChanged -= HandleOnlineStateChanged;
        }

        if (playerHandView != null)
            playerHandView.OnTileSelected -= HandleTileSelected;

        if (drawButton != null)
            drawButton.onClick.RemoveListener(DrawTile);

        if (passButton != null)
            passButton.onClick.RemoveListener(PassTurn);

        if (playLeftButton != null)
            playLeftButton.onClick.RemoveListener(PlayLeft);

        if (playRightButton != null)
            playRightButton.onClick.RemoveListener(PlayRight);

        if (winReturnButton != null)
            winReturnButton.onClick.RemoveListener(ReturnToMenuAfterGame);

        if (loseReturnButton != null)
            loseReturnButton.onClick.RemoveListener(ReturnToMenuAfterGame);
        }

    // ACTUALIZAR TODA LA INTERFAZ

    private void RefreshAll()
    {
        if (gameManager == null)
            return;

        DominoPlayer current = gameManager.CurrentPlayer;
        DominoPlayer local = onlineManager != null
            ? onlineManager.LocalPlayer
            : null;

        if (local == null)
        {
            if (playerNameText != null)
                playerNameText.text = "Esperando a que inicie la partida...";

            if (playerHandView != null)
                playerHandView.ClearHand();

            UpdateButtons();
            return;
        }

        DominoPlayer opponent = null;

        foreach (DominoPlayer player in gameManager.Players)
        {
            if (player.ActorNumber != local.ActorNumber)
            {
                opponent = player;
                break;
            }
        }

        bool isLocalTurn = current != null &&
                           current.ActorNumber == local.ActorNumber;

        if (playerNameText != null)
        {
            string turnStatus = current == null
                ? "Esperando turno"
                : isLocalTurn
                    ? "Tu turno"
                    : "Turno de " + current.PlayerName;

            playerNameText.text =
                turnStatus +
                " | " + local.PlayerName;
        }

        if (opponentInfoText != null && opponent != null)
        {
            opponentInfoText.text =
                opponent.PlayerName + ": " +
                onlineManager.OpponentTileCount + " fichas";
        }

        if (deckCountText != null)
        {
            deckCountText.text =
                "Fichas en el mazo: " + gameManager.RemainingDeckTiles;
        }

        if (playerHandView != null)
            playerHandView.DisplayHand(local.Hand);

        if (opponentHandView != null)
        {
            opponentHandView.DisplayCount(
                opponent != null ? onlineManager.OpponentTileCount : 0
            );
        }

        if (boardView != null)
            boardView.DisplayBoard(gameManager.Board);

        selectedTileId = gameManager.Board.IsEmpty() &&
                         gameManager.OpeningTileId >= 0 &&
                         local.HasTile(gameManager.OpeningTileId)
            ? gameManager.OpeningTileId
            : -1;

        if (selectedTileId >= 0 && playerHandView != null)
            playerHandView.SelectTile(selectedTileId);

        UpdateButtons();
    }

    // EVENTOS DEL JUEGO

    private void HandleTurnChanged(DominoPlayer player)
    {
        RefreshAll();
    }

    private void HandleOnlineStateChanged()
    {
        RefreshAll();
    }

    private void HandleTilePlayed(DominoTileData tile, BoardSide side)
    {
        RefreshAll();
    }

    private void HandleTileDrawn(DominoPlayer player, DominoTileData tile)
    {
        RefreshAll();
    }

    private void HandleTileSelected(int tileId)
    {
        selectedTileId = tileId;

        DominoPlayer local = onlineManager != null
            ? onlineManager.LocalPlayer
            : null;

        if (gameManager != null &&
            gameManager.Board.IsEmpty() &&
            gameManager.OpeningTileId >= 0 &&
            local != null &&
            local.HasTile(gameManager.OpeningTileId) &&
            tileId != gameManager.OpeningTileId)
        {
            selectedTileId = gameManager.OpeningTileId;

            if (playerHandView != null)
                playerHandView.SelectTile(selectedTileId);

            if (messageText != null)
                messageText.text =
                    "La ficha inicial es la que está resaltada.";
        }
        else if (messageText != null)
        {
            messageText.text =
                "Ficha seleccionada. Elige un extremo compatible.";
        }

        if (playerHandView != null &&
            (gameManager == null ||
             !gameManager.Board.IsEmpty() ||
             gameManager.OpeningTileId < 0))
        {
            playerHandView.SelectTile(tileId);
        }

        UpdateButtons();
    }

    private void HandleMessage(string message)
    {
        if (messageText != null)
            messageText.text = message;

        UpdateButtons();
    }

    private void HandleGameFinished(DominoPlayer winner, DominoPlayer loser)
    {
        RefreshAll();
        ShowResultPanels();

        if (messageText != null && winner != null)
        {
            messageText.text = winner.ActorNumber ==
                PhotonNetwork.LocalPlayer.ActorNumber
                    ? "¡Ganaste la partida!"
                    : "¡Perdiste la partida!";
        }
    }

    // ACCIONES DE LOS BOTONES

    public void DrawTile()
    {
        if (gameManager == null)
            return;

        if (onlineActions != null)
            onlineActions.DrawTile();
    }

    public void PassTurn()
    {
        if (gameManager == null)
            return;

        if (onlineActions != null)
            onlineActions.PassTurn();
    }

    public void PlayLeft()
    {
        PlaySelectedTile(BoardSide.Left);
    }

    public void PlayRight()
    {
        PlaySelectedTile(BoardSide.Right);
    }

    private void PlaySelectedTile(BoardSide side)
    {
        if (gameManager == null || selectedTileId < 0)
        {
            if (messageText != null)
                messageText.text = "Primero selecciona una ficha.";

            return;
        }

        if (onlineActions != null)
            onlineActions.PlayTile(selectedTileId, side);
    }

    // ACTUALIZAR BOTONES

    private void UpdateButtons()
    {
        DominoPlayer local = onlineManager != null
            ? onlineManager.LocalPlayer
            : null;

        bool isLocalTurn = gameManager != null &&
                           gameManager.CurrentPlayer != null &&
                           local != null &&
                           gameManager.CurrentPlayer.ActorNumber == local.ActorNumber;

        bool canInteract =
            PhotonNetwork.InRoom &&
            gameManager != null &&
            !gameManager.IsGameFinished &&
            isLocalTurn;

        if (drawButton != null)
            drawButton.interactable =
                canInteract && gameManager.CanDraw();

        if (passButton != null)
            passButton.interactable =
                canInteract && gameManager.CanPass();

        if (playLeftButton != null)
            playLeftButton.interactable =
                canInteract &&
                selectedTileId >= 0 &&
                gameManager.CanPlayTile(selectedTileId, BoardSide.Left);

        if (playRightButton != null)
            playRightButton.interactable =
                canInteract &&
                selectedTileId >= 0 &&
                gameManager.CanPlayTile(selectedTileId, BoardSide.Right);
    }
    private void ShowResultPanels()
    {
        if (!PhotonNetwork.InRoom || gameManager == null)
            return;

        if (!gameManager.IsGameFinished)
            return;

        int winnerActor = gameManager.WinnerActorNumber;
        int localActor = PhotonNetwork.LocalPlayer.ActorNumber;

        
        if (winnerActor < 0)
            return;

        bool localPlayerWon = winnerActor == localActor;

        if (winPanel != null)
            winPanel.SetActive(localPlayerWon);

        if (losePanel != null)
            losePanel.SetActive(!localPlayerWon);
    }

    // Botón del menú de pausa
    public void ReturnToMenu()
    {
        if (onlineManager != null)
            onlineManager.SalirTodosAlMenu();
    }

    // Botón del panel de victoria o derrota
    public void ReturnToMenuAfterGame()
    {
        if (onlineManager != null)
            onlineManager.SalirIndividualAlMenu();
    }
}
