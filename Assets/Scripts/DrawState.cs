using UnityEngine;

public class DrawState : IGameState
{
    private DominoGameManager gameManager;

    public DrawState(DominoGameManager manager)
    {
        gameManager = manager;
    }

    public void Enter()
    {
        Debug.Log("El jugador debe robar una ficha.");
    }

    public void Execute()
    {
    }

    public void Exit()
    {
    }
}