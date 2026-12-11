using UnityEngine;
using TMPro;

public class AddMoneyDeveloper : MonoBehaviour
{
    private int money = 5;
    private TextMeshProUGUI textMeshPro;
    private int completionReward = 5;

    void Start()
    {
        textMeshPro = gameObject.GetComponent<TextMeshProUGUI>();
        textMeshPro.text = "$" + money.ToString();

        InvokeRepeating(nameof(AddMoney), 5f, 5f);
    }

    private void AddMoney()
    {
        money += 1;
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
        money += completionReward;
        textMeshPro.text = "$" + money.ToString();
    }
}