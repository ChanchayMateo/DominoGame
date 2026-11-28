
using System;
using System.Collections.Generic;
using UnityEngine;

public class DominoHandView : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private DominoTileView tilePrefab;
    [SerializeField] private Transform handContainer;

    private List<DominoTileView> spawnedTiles =
        new List<DominoTileView>();

    public event Action<int> OnTileSelected;

    public void DisplayHand(IReadOnlyList<DominoTileData> hand)
    {
        ClearHand();

        if (hand == null)
            return;

        foreach (DominoTileData tile in hand)
        {
            DominoTileView tileView =
                Instantiate(tilePrefab, handContainer);

            tileView.SetTile(tile);
            tileView.OnTileClicked += HandleTileClicked;

            spawnedTiles.Add(tileView);
        }
    }

    private void HandleTileClicked(DominoTileView tileView)
    {
        if (tileView == null)
            return;

        SelectTile(tileView.TileId);
        OnTileSelected?.Invoke(tileView.TileId);
    }

    public void SelectTile(int tileId)
    {
        foreach (DominoTileView tile in spawnedTiles)
        {
            if (tile != null)
                tile.SetSelected(tile.TileId == tileId);
        }
    }

    public void ClearHand()
    {
        foreach (DominoTileView tile in spawnedTiles)
        {
            if (tile != null)
            {
                tile.OnTileClicked -= HandleTileClicked;
                Destroy(tile.gameObject);
            }
        }

        spawnedTiles.Clear();
    }
}
