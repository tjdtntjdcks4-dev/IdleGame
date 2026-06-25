using TMPro;
using UnityEngine;

public class CurrencyUI : MonoBehaviour
{
    [Header("Currency Text")]
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI diamondText;

    private bool isSubscribed;

    private void OnEnable()
    {
        TrySubscribe();
        RefreshAll();
    }

    private void Start()
    {
        TrySubscribe();
        RefreshAll();
    }

    private void Update()
    {
        if (!isSubscribed)
        {
            TrySubscribe();
        }
    }

    private void OnDisable()
    {
        if (CurrencyManager.Instance != null && isSubscribed)
        {
            CurrencyManager.Instance.OnCurrencyChanged -= UpdateCurrencyText;
            isSubscribed = false;
        }
    }

    private void TrySubscribe()
    {
        if (isSubscribed)
        {
            return;
        }

        if (CurrencyManager.Instance == null)
        {
            return;
        }

        CurrencyManager.Instance.OnCurrencyChanged += UpdateCurrencyText;
        isSubscribed = true;

        RefreshAll();
    }

    private void UpdateCurrencyText(CurrencyType currencyType, long amount)
    {
        switch (currencyType)
        {
            case CurrencyType.Gold:
                if (goldText != null)
                {
                    goldText.text = FormatCurrency(amount);
                }
                break;

            case CurrencyType.Diamond:
                if (diamondText != null)
                {
                    diamondText.text = FormatCurrency(amount);
                }
                break;
        }
    }

    private void RefreshAll()
    {
        if (CurrencyManager.Instance == null)
        {
            return;
        }

        if (goldText != null)
        {
            goldText.text = FormatCurrency(CurrencyManager.Instance.GetCurrency(CurrencyType.Gold));
        }

        if (diamondText != null)
        {
            diamondText.text = FormatCurrency(CurrencyManager.Instance.GetCurrency(CurrencyType.Diamond));
        }
    }

    private string FormatCurrency(long amount)
    {
        return amount.ToString("N0");
    }
}