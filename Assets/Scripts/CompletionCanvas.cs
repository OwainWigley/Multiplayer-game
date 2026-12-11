using TMPro;
using UnityEngine;

public class CompletionCanvas : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI completionText;

    public void SetPercentagePoints(float points)
    {
        if (completionText != null)
            completionText.text = "Development Completion: " + points + "%";
        if (points >= 100f)
            completionText.text = "Development Completion: 100%";
    }
}