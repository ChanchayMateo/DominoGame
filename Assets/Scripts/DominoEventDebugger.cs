using UnityEngine;

public class DominoEventDebugger : MonoBehaviour
{
    [SerializeField] private DominoGameManager gameManager;

    private void OnEnable()
    {
        if (gameManager == null)
            return;

        gameManager.OnTurnChanged += OnTurnChanged;
        gameManager.OnTilePlayed += OnTilePlayed;
        gameManager.OnMessage += OnMessage;
    }

    private void OnDisable()
    {
        if (gameManager == null)
            return;

        gameManager.OnTurnChanged -= OnTurnChanged;
        gameManager.OnTilePlayed -= OnTilePlayed;
        gameManager.OnMessage -= OnMessage;
    }

    private void OnTurnChanged(DominoPlayer player)
    {
        Debug.Log(
            " Nuevo turno: " +
            player.PlayerName);
    }

    private void OnTilePlayed(
        DominoTileData tile,
        BoardSide side)
    {
        Debug.Log(
            " Ficha jugada: " +
            tile + " / " + side);
    }

    private void OnMessage(string message)
    {
        Debug.Log(" " + message);
    }
}