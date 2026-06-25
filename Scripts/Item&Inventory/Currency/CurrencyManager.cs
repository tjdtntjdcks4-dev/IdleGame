using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance { get; private set; }

    [Header("Runtime Currency")]
    [SerializeField] private long gold;
    [SerializeField] private long diamond;

    public event Action<CurrencyType, long> OnCurrencyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        NotifyAllCurrencies();
    }

    public long GetCurrency(CurrencyType currencyType)
    {
        switch (currencyType)
        {
            case CurrencyType.Gold:
                return gold;

            case CurrencyType.Diamond:
                return diamond;

            default:
                return 0;
        }
    }

    public void AddCurrency(CurrencyType currencyType, long amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("추가할 재화 수량은 1 이상이어야 합니다.");
            return;
        }

        long currentAmount = GetCurrency(currencyType);
        SetCurrency(currencyType, currentAmount + amount);

        Debug.Log($"{currencyType} {amount} 획득 / 현재 보유량: {GetCurrency(currencyType)}");
    }

    public bool HasEnoughCurrency(CurrencyType currencyType, long amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        return GetCurrency(currencyType) >= amount;
    }

    public bool SpendCurrency(CurrencyType currencyType, long amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("사용할 재화 수량은 1 이상이어야 합니다.");
            return false;
        }

        if (!HasEnoughCurrency(currencyType, amount))
        {
            Debug.LogWarning($"{currencyType}가 부족합니다. 필요 수량: {amount}");
            return false;
        }

        long currentAmount = GetCurrency(currencyType);
        SetCurrency(currencyType, currentAmount - amount);

        return true;
    }

    public void SetCurrency(CurrencyType currencyType, long amount)
    {
        if (amount < 0)
        {
            amount = 0;
        }

        switch (currencyType)
        {
            case CurrencyType.Gold:
                gold = amount;
                break;

            case CurrencyType.Diamond:
                diamond = amount;
                break;
        }

        OnCurrencyChanged?.Invoke(currencyType, amount);
    }

    public void NotifyAllCurrencies()
    {
        OnCurrencyChanged?.Invoke(CurrencyType.Gold, gold);
        OnCurrencyChanged?.Invoke(CurrencyType.Diamond, diamond);
    }
}