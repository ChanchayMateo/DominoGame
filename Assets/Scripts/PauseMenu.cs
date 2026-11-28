using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [Header("Panel de pausa")]
    [SerializeField] private GameObject pausePanel;

    [Header("Manager online")]
    [SerializeField] private DominoOnlineManager onlineManager;

    private void Start()
    {
        pausePanel.SetActive(false);
    }

    // Abrir o cerrar el menú
    public void TogglePause()
    {
        pausePanel.SetActive(!pausePanel.activeSelf);
    }

    // Botón Reanudar
    public void Reanudar()
    {
        pausePanel.SetActive(false);
    }

    // Botón Salir
    public void Salir()
    {
        if (onlineManager == null)
        {
            Debug.LogError("No se encontró DominoOnlineManager.");
            return;
        }

        onlineManager.SalirTodosAlMenu();
    }
}