
using System;
using UnityEngine;
using UnityEngine.UI;

public class DominoTileView : MonoBehaviour
{
    [Serializable]
    public class IngredientSprite
    {
        public FoodIngredient ingredient;
        public Sprite sprite;
    }

    [Header("Imágenes de la ficha")]
    [SerializeField] private Image leftIngredient;
    [SerializeField] private Image rightIngredient;
    [SerializeField] private Image tileBackground;

    [Header("Configuración")]
    [SerializeField] private IngredientSprite[] ingredientSprites;

    private Button button;
    private DominoTileData tileData;

    public event Action<DominoTileView> OnTileClicked;

    public int TileId => tileData != null ? tileData.tileId : -1;

    public Vector2 VisualSize
    {
        get
        {
            if (tileBackground != null)
                return tileBackground.rectTransform.rect.size;

            RectTransform rectTransform =
                GetComponent<RectTransform>();

            return rectTransform != null
                ? rectTransform.rect.size
                : Vector2.zero;
        }
    }

    private void Awake()
    {
        button = GetComponent<Button>();

        if (button != null)
            button.onClick.AddListener(HandleClick);
    }

    public void SetTile(DominoTileData data)
    {
        tileData = data;

        if (tileData == null)
            return;

        leftIngredient.sprite = GetIngredientSprite(tileData.leftValue);
        rightIngredient.sprite = GetIngredientSprite(tileData.rightValue);

        leftIngredient.enabled = leftIngredient.sprite != null;
        rightIngredient.enabled = rightIngredient.sprite != null;
    }

    private Sprite GetIngredientSprite(FoodIngredient ingredient)
    {
        foreach (IngredientSprite entry in ingredientSprites)
        {
            if (entry.ingredient == ingredient)
                return entry.sprite;
        }

        Debug.LogWarning("No se encontró la imagen para: " + ingredient);
        return null;
    }

    private void HandleClick()
    {
        OnTileClicked?.Invoke(this);
    }

    public void SetSelected(bool selected)
    {
        if (tileBackground == null)
            return;

        tileBackground.color = selected
            ? new Color(1f, 0.85f, 0.45f)
            : Color.white;
    }
}
