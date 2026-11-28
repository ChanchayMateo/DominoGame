
using System.Collections.Generic;

public class DominoBoard
{
    public class Placement
    {
        public DominoTileData Tile { get; private set; }
        public BoardSide Side { get; private set; }
        public bool IsReversed { get; private set; }

        public Placement(
            DominoTileData tile,
            BoardSide side,
            bool isReversed)
        {
            Tile = tile;
            Side = side;
            IsReversed = isReversed;
        }
    }

    private List<DominoTileData> placedTiles =
        new List<DominoTileData>();

    private List<Placement> placements =
        new List<Placement>();

    private FoodIngredient leftOpenValue;
    private FoodIngredient rightOpenValue;

    public IReadOnlyList<DominoTileData> PlacedTiles =>
        placedTiles;

    public IReadOnlyList<Placement> Placements =>
        placements;

    public FoodIngredient LeftOpenValue =>
        leftOpenValue;

    public FoodIngredient RightOpenValue =>
        rightOpenValue;

    public bool IsEmpty()
    {
        return placedTiles.Count == 0;
    }

    public int TileCount => placedTiles.Count;

    // Comprueba si una ficha puede colocarse.
    public bool CanPlace(
        DominoTileData tile,
        BoardSide side)
    {
        if (tile == null ||
            (side != BoardSide.Left && side != BoardSide.Right))
            return false;

        if (IsEmpty())
            return true;

        FoodIngredient openValue =
            side == BoardSide.Left
            ? leftOpenValue
            : rightOpenValue;

        return tile.ContainsValue(openValue);
    }

    // TryPlace con dos argumentos.
    public bool TryPlace(
        DominoTileData tile,
        BoardSide side)
    {
        if (!CanPlace(tile, side))
            return false;

        // Primera ficha: centro del tablero.
        if (IsEmpty())
        {
            placedTiles.Add(tile);

            placements.Add(
                new Placement(tile, side, false)
            );

            leftOpenValue = tile.leftValue;
            rightOpenValue = tile.rightValue;

            return true;
        }

        FoodIngredient openValue =
            side == BoardSide.Left
            ? leftOpenValue
            : rightOpenValue;

        bool leftFits = tile.leftValue == openValue;
        bool rightFits = tile.rightValue == openValue;

        bool reversed = side == BoardSide.Left
            ? leftFits
            : rightFits;

        FoodIngredient newOpenValue;

        if (side == BoardSide.Left)
        {
            newOpenValue = leftFits
                ? tile.rightValue
                : tile.leftValue;

            leftOpenValue = newOpenValue;
        }
        else
        {
            newOpenValue = rightFits
                ? tile.leftValue
                : tile.rightValue;

            rightOpenValue = newOpenValue;
        }

        placedTiles.Add(tile);

        placements.Add(
            new Placement(tile, side, reversed)
        );

        return true;
    }
    public bool TryPlace(
        DominoTileData tile,
        BoardSide side,
        out string message)
    {
        message = "";

        if (!CanPlace(tile, side))
        {
            message =
                "La ficha no puede conectarse en ese extremo.";

            return false;
        }

        if (!TryPlace(tile, side))
        {
            message = "No se pudo colocar la ficha.";
            return false;
        }

        message = "Ficha colocada correctamente.";

        return true;
    }
 // Comprueba si existe alguna jugada válida.
    public bool HasAnyValidMove(
        IReadOnlyList<DominoTileData> hand)
    {
        if (hand == null)
            return false;

        foreach (DominoTileData tile in hand)
        {
            if (CanPlace(tile, BoardSide.Left) ||
                CanPlace(tile, BoardSide.Right))
            {
                return true;
            }
        }

        return false;
    }

    // Limpia el tablero.
    public void Clear()
    {
        placedTiles.Clear();
        placements.Clear();

        leftOpenValue = default;
        rightOpenValue = default;
    }
}
