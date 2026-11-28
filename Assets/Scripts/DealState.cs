using UnityEngine;

public class DealState : IGameState
{
    private DominoGameManager gameManager;

    public DealState(DominoGameManager manager)
    {
        gameManager = manager;
    }

    public void Enter()
    {
        

        gameManager.DealTiles();

        gameManager.StartFirstTurn();
    }

    public void Execute()
    {
    }

    public void Exit()
    {
        
    }
}