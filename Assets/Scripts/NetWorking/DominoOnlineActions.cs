using UnityEngine;

public class DominoOnlineActions : MonoBehaviour
{
    [SerializeField] private DominoOnlineManager onlineManager;

    private void Awake()
    {
        if (onlineManager == null)
            onlineManager = FindFirstObjectByType<DominoOnlineManager>();
    }

    public void PlayTile(int tileId, BoardSide side)
    {
        if (onlineManager != null)
            onlineManager.RequestPlayTile(tileId, side);
    }

    public void DrawTile()
    {
        if (onlineManager != null)
            onlineManager.RequestDrawTile();
    }

    public void PassTurn()
    {
        if (onlineManager != null)
            onlineManager.RequestPassTurn();
    }
}