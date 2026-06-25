using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCurrencyRewardData", menuName = "IdleGame/Reward/Currency Reward Data")]
public class CurrencyRewardData : ScriptableObject
{
    [Header("Currency Rewards")]
    [SerializeField] private List<CurrencyRewardEntry> rewards = new List<CurrencyRewardEntry>();

    public IReadOnlyList<CurrencyRewardEntry> Rewards => rewards;

    public void GiveRewards()
    {
        if (CurrencyManager.Instance == null)
        {
            Debug.LogWarning("CurrencyRewardData: CurrencyManager가 없습니다.");
            return;
        }

        foreach (CurrencyRewardEntry reward in rewards)
        {
            if (reward == null)
            {
                continue;
            }

            if (reward.TryGetRewardAmount(out int amount))
            {
                CurrencyManager.Instance.AddCurrency(reward.CurrencyType, amount);
            }
        }
    }
}