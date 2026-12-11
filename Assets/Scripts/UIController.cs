using UnityEngine;

public class UIController : MonoBehaviour
{
    [SerializeField] private GameObject[] interactionCanvases;

    private void Awake()
    {
        foreach (GameObject canvas in interactionCanvases)
        {
            if (canvas != null)
                canvas.SetActive(false);
        }
    }

    public void ShowInteractionUI(int canvasIndex)
    {
        if (canvasIndex < 0 || canvasIndex >= interactionCanvases.Length)
        {
            Debug.LogError($"Invalid interaction UI index: {canvasIndex}.", this);
            return;
        }

        for (int i = 0; i < interactionCanvases.Length; i++)
        {
            if (interactionCanvases[i] != null)
                interactionCanvases[i].SetActive(i == canvasIndex);
        }
    }
}