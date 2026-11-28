using UnityEngine;

public class DominoUIEvents : MonoBehaviour
{
    [SerializeField] private DominoGameManager gameManager;

    private void OnEnable()
    {
        if (gameManager == null)
            return;

        gameManager.OnTurnChanged += UpdateTurn;
        gameManager.OnTilePlayed += UpdateBoard;
        gameManager.OnTileDrawn += UpdateDraw;
        gameManager.OnPlayerPassed += UpdatePass;
        gameManager.OnMessage += ShowMessage;
        gameManager.OnGameFinished += ShowResults;
    }

    private void OnDisable()
    {
        if (gameManager == null)
            return;

        gameManager.OnTurnChanged -= UpdateTurn;
        gameManager.OnTilePlayed -= UpdateBoard;
        gameManager.OnTileDrawn -= UpdateDraw;
        gameManager.OnPlayerPassed -= UpdatePass;
        gameManager.OnMessage -= ShowMessage;
        gameManager.OnGameFinished -= ShowResults;
    }

    private void UpdateTurn(DominoPlayer player)
    {
        Debug.Log("HUD: Turno de " + player.PlayerName);
    }

    private void UpdateBoard(
        DominoTileData tile,
        BoardSide side)
    {
        Debug.Log(
            "HUD: Ficha colocada: " + tile +
            " en " + side);
    }

    private void UpdateDraw(
        DominoPlayer player,
        DominoTileData tile)
    {
        Debug.Log(
            "HUD: " + player.PlayerName +
            " robó " + tile);
    }

    private void UpdatePass(DominoPlayer player)
    {
        Debug.Log(
            "HUD: " + player.PlayerName +
            " pasó.");
    }

    private void ShowMessage(string message)
    {
        Debug.Log("MENSAJE HUD: " + message);
    }

    private void ShowResults(
        DominoPlayer winner,
        DominoPlayer loser)
    {
        Debug.Log(
            "GANADOR: " + winner.PlayerName);

        Debug.Log(
            "PERDEDOR: " + loser.PlayerName);
    }
}