using UnityEngine;
using TMPro;

public class AddMoneyCEO : MonoBehaviour
{
    private int money = 100000000;
    private TextMeshProUGUI textMeshPro;

    void Start()
    {
        textMeshPro = gameObject.GetComponent<TextMeshProUGUI>();
        textMeshPro.text = "$" + money.ToString();
    }

    void Update()
    {
        money += 11;
        textMeshPro.text = "$" + money.ToString();
    }

    private void OnEnable()
    {
        Button.CompletionRewardReceived += AddCompletionReward;
        OtherButton.RewardReceived += AddCompletionReward;
    }

    private void OnDisable()
    {
        Button.CompletionRewardReceived -= AddCompletionReward;
        OtherButton.RewardReceived -= AddCompletionReward;
    }

    private void AddCompletionReward()
    {
        money *= 5;
        textMeshPro.text = "$" + money.ToString();
    }
}