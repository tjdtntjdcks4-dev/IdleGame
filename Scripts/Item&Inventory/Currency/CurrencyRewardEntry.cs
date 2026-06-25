using System;
using UnityEngine;

[Serializable]
public class CurrencyRewardEntry
{
    [Header("Currency")]
    [SerializeField] private CurrencyType currencyType;

    [Header("Amount")]
    [SerializeField] private int amount = 1;

    [Header("Drop Chance")]
    [SerializeField, Range(0f, 100f)] private float dropChance = 100f;

    public CurrencyType CurrencyType => currencyType;

    public bool TryGetRewardAmount(out int rewardAmount)
    {
        rewardAmount = 0;

        if (amount <= 0)
        {
            return false;
        }

        if (dropChance <= 0f)
        {
            return false;
        }

        float randomValue = UnityEngine.Random.Range(0f, 100f);

        if (randomValue > dropChance)
        {
            return false;
        }

        rewardAmount = amount;
        return true;
    }
}