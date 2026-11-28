
using System;

[Serializable]
public class DominoTileData
{
    public int tileId;
    public FoodIngredient leftValue;
    public FoodIngredient rightValue;
    public int ownerActorNumber;

    public DominoTileData(int id, FoodIngredient left, FoodIngredient right)
    {
        tileId = id;
        leftValue = left;
        rightValue = right;
        ownerActorNumber = -1;
    }

    public bool IsOwned() => ownerActorNumber != -1;

    public void SetOwner(int actorNumber)
    {
        ownerActorNumber = actorNumber;
    }

    public FoodIngredient GetValue(BoardSide side)
    {
        return side == BoardSide.Left ? leftValue : rightValue;
    }

    public FoodIngredient GetOtherValue(FoodIngredient value)
    {
        if (leftValue == value) return rightValue;
        if (rightValue == value) return leftValue;

        return leftValue;
    }

    public bool ContainsValue(FoodIngredient value)
    {
        return leftValue == value || rightValue == value;
    }

    public override string ToString()
    {
        return $"{leftValue} - {rightValue}";
    }
}
