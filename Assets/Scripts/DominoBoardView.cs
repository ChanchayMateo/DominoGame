
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DominoBoardView : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private DominoTileView tilePrefab;
    [SerializeField] private Transform boardContainer;

    [Header("Distribución")]
    [SerializeField] private float spacing = 6f;
    [SerializeField, Range(0.25f, 1f)] private float boardTileScale = 0.55f;

    private List<DominoTileView> spawnedTiles =
        new List<DominoTileView>();

    public void DisplayBoard(DominoBoard board)
    {
        ClearBoard();

        if (board == null || board.IsEmpty())
            return;

        if (tilePrefab == null || boardContainer == null)
        {
            Debug.LogError("Faltan referencias del tablero.");
            return;
        }

        RectTransform boardRect =
            boardContainer as RectTransform;

        RectTransform prefabRect =
            tilePrefab.GetComponent<RectTransform>();

        if (boardRect == null || prefabRect == null)
        {
            Debug.LogError("Se necesitan RectTransform.");
            return;
        }

        Vector2 visualSize = tilePrefab.VisualSize;
        float tileLength = Mathf.Max(visualSize.x, visualSize.y);

        if (tileLength <= 0)
            tileLength = Mathf.Max(prefabRect.rect.width, prefabRect.rect.height);

        if (tileLength <= 0)
            tileLength = 120f;

        float scaledTileLength = tileLength * boardTileScale;
        float cellSize = scaledTileLength + spacing;

        float halfWidth =
            boardRect.rect.width * 0.5f - scaledTileLength * 0.5f;

        int cellsPerRow = Mathf.Max(
            1,
            Mathf.FloorToInt(halfWidth / cellSize)
        );

        int leftTiles = 0;
        int rightTiles = 0;

        for (int i = 1; i < board.Placements.Count; i++)
        {
            if (board.Placements[i].Side == BoardSide.Left)
                leftTiles++;
            else
                rightTiles++;
        }

        int rowsPerSide = Mathf.Max(
            1,
            Mathf.CeilToInt(
                Mathf.Max(leftTiles, rightTiles) /
                (float)cellsPerRow
            )
        );

        float rowCenterOffset = (rowsPerSide - 1) * 0.5f;
        int leftCount = 0;
        int rightCount = 0;

        foreach (DominoBoard.Placement placement
                 in board.Placements)
        {
            DominoTileView tileView =
                Instantiate(tilePrefab, boardContainer);

            tileView.SetTile(placement.Tile);

            Button button = tileView.GetComponent<Button>();

            if (button != null)
                button.interactable = false;

            RectTransform tileRect =
                tileView.GetComponent<RectTransform>();

            tileRect.anchorMin = new Vector2(0.5f, 0.5f);
            tileRect.anchorMax = new Vector2(0.5f, 0.5f);
            tileRect.pivot = new Vector2(0.5f, 0.5f);

            Vector2 position = Vector2.zero;
            bool isDouble =
                placement.Tile.leftValue == placement.Tile.rightValue;
            bool turnsRow = false;
            bool vertical = isDouble;
            bool connectionOnPositiveAxis = true;

            // Primera ficha en el centro.
            if (spawnedTiles.Count == 0)
            {
                position = Vector2.zero;
            }
            else
            {
                int index;
                int direction;

                if (placement.Side == BoardSide.Left)
                {
                    index = leftCount++;
                    direction = -1;
                }
                else
                {
                    index = rightCount++;
                    direction = 1;
                }

                int row = index / cellsPerRow;
                int offset = index % cellsPerRow;

                bool movingOutward = row % 2 == 0;

                int distance = movingOutward
                    ? offset + 1
                    : cellsPerRow - offset;

                float x = direction * distance * cellSize;
                float y = -(row - rowCenterOffset) * cellSize;

                position = new Vector2(x, y);
                turnsRow = row > 0 && offset == 0;
                vertical = turnsRow ^ isDouble;

                if (turnsRow)
                {
                    connectionOnPositiveAxis = true;
                }
                else
                {
                    connectionOnPositiveAxis =
                        placement.Side == BoardSide.Left
                            ? !movingOutward
                            : movingOutward;
                }
            }

            tileRect.anchoredPosition = position;

            // El eje largo del prefab es vertical; se gira para la fila horizontal.
            tileRect.localRotation = vertical
                ? Quaternion.identity
                : Quaternion.Euler(0f, 0f, 90f);

            // Orientación de los ingredientes.
            bool connectionIsLeftValue =
                placement.Side == BoardSide.Left
                ? placement.IsReversed
                : !placement.IsReversed;

            bool flip =
                spawnedTiles.Count > 0 &&
                connectionIsLeftValue != connectionOnPositiveAxis;

            tileRect.localScale = new Vector3(
                boardTileScale,
                flip ? -boardTileScale : boardTileScale,
                boardTileScale
            );

            spawnedTiles.Add(tileView);
        }
    }
    public void ClearBoard()
    {
        foreach (DominoTileView tile in spawnedTiles)
        {
            if (tile != null)
                Destroy(tile.gameObject);
        }

        spawnedTiles.Clear();
    }
}
