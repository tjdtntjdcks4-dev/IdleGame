using UnityEngine;

public class CurrencyRewardDropper : MonoBehaviour
{
    [Header("Reward Data")]
    [SerializeField] private CurrencyRewardData rewardData;

    private bool hasDropped;

    private void OnEnable()
    {
        hasDropped = false;
    }

    public void DropReward()
    {
        if (hasDropped)
        {
            return;
        }

        hasDropped = true;

        if (rewardData == null)
        {
            Debug.LogWarning($"{name}: CurrencyRewardData가 연결되지 않았습니다.", this);
            return;
        }

        rewardData.GiveRewards();
    }
}