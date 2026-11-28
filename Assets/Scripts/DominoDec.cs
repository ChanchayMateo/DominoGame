
using System.Collections.Generic;
using UnityEngine;

public class DominoDeck
{
    private List<DominoTileData> tiles;

    public IReadOnlyList<DominoTileData> Tiles => tiles;

    public DominoDeck()
    {
        GenerateDeck();
    }

    private void GenerateDeck()
    {
        tiles = new List<DominoTileData>();

        FoodIngredient[] ingredients =
        {
            FoodIngredient.Tomato,
            FoodIngredient.Cheese,
            FoodIngredient.Bread,
            FoodIngredient.Lettuce,
            FoodIngredient.Onion,
            FoodIngredient.Meat,
            FoodIngredient.Ham
        };

        int id = 0;

        for (int i = 0; i < ingredients.Length; i++)
        {
            for (int j = i; j < ingredients.Length; j++)
            {
                DominoTileData tile =
                    new DominoTileData(
                        id,
                        ingredients[i],
                        ingredients[j]);

                tiles.Add(tile);

                id++;
            }
        }

        Debug.Log(
            $"Mazo creado. Total de fichas: {tiles.Count}");
    }

    public void Shuffle()
    {
        for (int i = tiles.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            DominoTileData temp = tiles[i];

            tiles[i] = tiles[randomIndex];

            tiles[randomIndex] = temp;
        }
    }

    public DominoTileData Draw()
    {
        if (tiles.Count == 0)
            return null;

        DominoTileData tile = tiles[0];

        tiles.RemoveAt(0);

        return tile;
    }

    public int RemainingTiles()
    {
        return tiles.Count;
    }

    public void Clear()
    {
        tiles.Clear();
    }
}
