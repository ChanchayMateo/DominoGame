using System.Collections.Generic;

public class DominoPlayer
{
    public int ActorNumber { get; private set; }

    public string PlayerName { get; private set; }

    private List<DominoTileData> hand =
        new List<DominoTileData>();

    public IReadOnlyList<DominoTileData> Hand => hand;

    public int TileCount => hand.Count;

    public bool IsConnected { get; set; }

    public DominoPlayer(int actorNumber, string playerName)
    {
        ActorNumber = actorNumber;
        PlayerName = playerName;
        IsConnected = true;
    }

    public void AddTile(DominoTileData tile)
    {
        if (tile == null)
            return;

        tile.SetOwner(ActorNumber);
        hand.Add(tile);
    }

    public DominoTileData RemoveTile(int tileId)
    {
        DominoTileData tile =
            hand.Find(t => t.tileId == tileId);

        if (tile == null)
            return null;

        hand.Remove(tile);

        tile.SetOwner(-1);

        return tile;
    }

    public DominoTileData GetTile(int tileId)
    {
        return hand.Find(t => t.tileId == tileId);
    }

    public bool HasTile(int tileId)
    {
        return hand.Exists(t => t.tileId == tileId);
    }

    public void ClearHand()
    {
        foreach (DominoTileData tile in hand)
        {
            tile.SetOwner(-1);
        }

        hand.Clear();
    }
}