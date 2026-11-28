using UnityEngine;

public class GameOverState : IGameState
{
    public void Enter()
    {
        Debug.Log("La partida ha terminado.");
    }

    public void Execute()
    {
    }

    public void Exit()
    {
    }
}