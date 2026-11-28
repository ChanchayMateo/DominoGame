
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoOpponentHandView : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Image tileBackPrefab;

    private List<Image> spawnedTiles = new List<Image>();

    public void DisplayCount(int count)
    {
        ClearHand();

        for (int i = 0; i < count; i++)
        {
            Image tile = Instantiate(tileBackPrefab, transform);
            spawnedTiles.Add(tile);
        }
    }

    private void ClearHand()
    {
        foreach (Image tile in spawnedTiles)
        {
            if (tile != null)
                Destroy(tile.gameObject);
        }

        spawnedTiles.Clear();
    }
}
