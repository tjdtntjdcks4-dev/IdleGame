using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossHpUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BossSummonCtrl bossSummonCtrl;
    [SerializeField] private GameObject rootPanel;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text bossNameText;

    private BossStats currentBossStats;

    private void Awake()
    {
        if (rootPanel == null)
            rootPanel = gameObject;

        Hide();
    }

    private void Start()
    {
        RegisterBossSummonCtrl();
    }

    private void OnDisable()
    {
        UnregisterBossSummonCtrl();
        UnbindCurrentBoss();
    }

    private void RegisterBossSummonCtrl()
    {
        if (bossSummonCtrl == null)
            bossSummonCtrl = FindObjectOfType<BossSummonCtrl>();

        if (bossSummonCtrl == null)
        {
            Debug.LogWarning("BossHpUI: BossSummonCtrl을 찾을 수 없습니다.");
            return;
        }

        bossSummonCtrl.OnBossSpawned -= HandleBossSpawned;
        bossSummonCtrl.OnBossSpawned += HandleBossSpawned;

        bossSummonCtrl.OnBossDespawned -= HandleBossDespawned;
        bossSummonCtrl.OnBossDespawned += HandleBossDespawned;
    }

    private void UnregisterBossSummonCtrl()
    {
        if (bossSummonCtrl == null)
            return;

        bossSummonCtrl.OnBossSpawned -= HandleBossSpawned;
        bossSummonCtrl.OnBossDespawned -= HandleBossDespawned;
    }

    private void HandleBossSpawned(BossStats bossStats)
    {
        UnbindCurrentBoss();

        currentBossStats = bossStats;

        if (currentBossStats == null)
        {
            Hide();
            return;
        }

        currentBossStats.OnHealthChanged -= UpdateHpUI;
        currentBossStats.OnHealthChanged += UpdateHpUI;

        currentBossStats.OnDead -= HandleCurrentBossDead;
        currentBossStats.OnDead += HandleCurrentBossDead;

        Show();

        UpdateHpUI(
            currentBossStats.CurrentHealth,
            currentBossStats.MaxHealth
        );

        if (bossNameText != null)
        {
            bossNameText.text = currentBossStats.gameObject.name.Replace("(Clone)", "");
        }
    }

    private void HandleBossDespawned()
    {
        UnbindCurrentBoss();
        Hide();
    }

    private void HandleCurrentBossDead()
    {
        UnbindCurrentBoss();
        Hide();
    }

    private void UpdateHpUI(int currentHealth, int maxHealth)
    {
        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }

        if (hpText != null)
        {
            hpText.text = $"{currentHealth} / {maxHealth}";
        }
    }

    private void UnbindCurrentBoss()
    {
        if (currentBossStats == null)
            return;

        currentBossStats.OnHealthChanged -= UpdateHpUI;
        currentBossStats.OnDead -= HandleCurrentBossDead;

        currentBossStats = null;
    }

    private void Show()
    {
        if (rootPanel != null)
            rootPanel.SetActive(true);
    }

    private void Hide()
    {
        if (rootPanel != null)
            rootPanel.SetActive(false);
    }
}