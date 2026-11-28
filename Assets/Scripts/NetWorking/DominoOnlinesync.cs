using System;

[Serializable]
public class DominoOnlineSync
{
    public int localPlayerActorNumber;
    public int[] playerActorNumbers;
    public string[] playerNames;

    public int[] localHandTileIds;
    public int[] localHandLeftValues;
    public int[] localHandRightValues;

    public int[] boardTileIds;
    public int[] boardLeftValues;
    public int[] boardRightValues;
    public int[] boardSides;

    public int currentActorNumber;
    public int deckCount;
    public int openingTileId;
    public int opponentTileCount;
    public int winnerActorNumber;
    public bool gameFinished;
    public string message;

    public DominoOnlineSync()
    {
        playerActorNumbers = new int[0];
        playerNames = new string[0];
        localHandTileIds = new int[0];
        localHandLeftValues = new int[0];
        localHandRightValues = new int[0];
        boardTileIds = new int[0];
        boardLeftValues = new int[0];
        boardRightValues = new int[0];
        boardSides = new int[0];
        winnerActorNumber = -1;
    }
}
