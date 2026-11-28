using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DominoMenuController : MonoBehaviourPunCallbacks
{
    [Header("Paneles")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject createRoomPanel;
    [SerializeField] private GameObject joinRoomPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private GameObject creditos;

    [Header("Crear sala")]
    [SerializeField] private TMP_Text roomCodeText;
    [SerializeField] private TMP_Text playersText;
    [SerializeField] private TMP_Text waitingText;
    [SerializeField] private Button startButton;

    [Header("Unirse a sala")]
    [SerializeField] private TMP_InputField roomCodeInput;

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        createRoomPanel.SetActive(false);
        joinRoomPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        creditos.SetActive(false);
    }

    public void ShowCreateRoomPanel()
    {
        mainMenuPanel.SetActive(false);
        createRoomPanel.SetActive(true);
        joinRoomPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        creditos.SetActive(false);

        roomCodeText.text = "Generando código...";
        playersText.text = "Jugadores: 0/2";
        waitingText.text = "Esperando al segundo jugador...";
        startButton.interactable = false;

        string code = RoomCodeGenerator.GenerateCode();

        roomCodeText.text = "Código: " + code;

        DominoNetworkManager.Instance.CreateRoom(code);
    }

    public void ShowJoinRoomPanel()
    {
        mainMenuPanel.SetActive(false);
        createRoomPanel.SetActive(false);
        joinRoomPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
        creditos.SetActive(false);

        roomCodeInput.text = "";
    }
    public void ShowCreditos()
    {
        mainMenuPanel.SetActive(false);
        createRoomPanel.SetActive(false);
        joinRoomPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
        creditos.SetActive(true);
    }
    public void CloseCreditos()
    {
        creditos.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void ShowHowToPlay()
    {
        mainMenuPanel.SetActive(false);
        createRoomPanel.SetActive(false);
        joinRoomPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
        creditos.SetActive(false);
    }

    public void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
    }

    public void JoinRoom()
    {
        string code = roomCodeInput.text.Trim().ToUpper();

        if (code.Length != 4)
        {
            Debug.LogWarning("El código debe tener 4 caracteres.");
            return;
        }

        DominoNetworkManager.Instance.JoinRoom(code);
    }

    public void BackToMainMenu()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
        }

        ShowMainMenu();
    }

    public override void OnJoinedRoom()
    {
        mainMenuPanel.SetActive(false);
        joinRoomPanel.SetActive(false);
        createRoomPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
        creditos.SetActive(false);

        UpdateRoomUI();
    }

    public override void OnPlayerEnteredRoom(Player newPlayer)
    {
        UpdateRoomUI();
    }

    public override void OnPlayerLeftRoom(Player otherPlayer)
    {
        UpdateRoomUI();
    }

    private void UpdateRoomUI()
    {
        if (!PhotonNetwork.InRoom)
            return;

        bool isHost = PhotonNetwork.IsMasterClient;
        int currentPlayers = PhotonNetwork.CurrentRoom.PlayerCount;
        int maxPlayers = PhotonNetwork.CurrentRoom.MaxPlayers;

        playersText.text = "Jugadores: " + currentPlayers + "/" + maxPlayers;

        // El código solo lo ve el host.
        roomCodeText.gameObject.SetActive(isHost);

        // El invitado espera a que el host inicie.
        waitingText.gameObject.SetActive(!isHost || currentPlayers < 2);

        if (!isHost)
        {
            waitingText.text = "Esperando a que el anfitrión inicie la partida...";
        }
        else if (currentPlayers < 2)
        {
            waitingText.text = "Esperando al segundo jugador...";
        }
        else
        {
            waitingText.text = "¡Los dos jugadores están listos!";
        }

        // Solo el host puede iniciar y necesita 2 jugadores.
        startButton.gameObject.SetActive(isHost);
        startButton.interactable = isHost && currentPlayers == 2;
    }

    public void StartGame()
    {
        DominoNetworkManager.Instance.StartGame();
    }

    public override void OnMasterClientSwitched(Player newMasterClient)
    {
        UpdateRoomUI();
    }
    public void ExitGame()
    {
        Debug.Log("Cerrando el juego...");
        Application.Quit();
    }
}