using UnityEngine;

public class TurnState : IGameState
{
    private DominoGameManager gameManager;

    public TurnState(DominoGameManager manager)
    {
        gameManager = manager;
    }

    public void Enter()
    {
        Debug.Log(
            "Turno de: " +
            gameManager.CurrentPlayer.PlayerName);

        gameManager.NotifyTurnChanged();
    }

    public void Execute()
    {
    }

    public void Exit()
    {
        Debug.Log("Finalizando turno.");
    }
}