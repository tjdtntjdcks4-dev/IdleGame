using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHpUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TextMeshProUGUI hpText;
    [SerializeField] private GameObject hpUIRoot;

    [Header("Settings")]
    [SerializeField] private bool autoFindPlayer = true;

    private void Awake()
    {
        if (hpUIRoot == null)
            hpUIRoot = gameObject;
    }

    private void Start()
    {
        // Inspector에서 PlayerStats를 직접 넣어둔 경우도 등록 처리
        if (playerStats != null)
        {
            PlayerStats assignedPlayer = playerStats;
            playerStats = null;

            RegisterPlayer(assignedPlayer);
        }
        else
        {
            TryRegisterPlayer();
        }
    }

    private void Update()
    {
        if (autoFindPlayer && playerStats == null)
        {
            TryRegisterPlayer();
        }
    }

    private void OnDisable()
    {
        UnregisterPlayer();
    }

    private void TryRegisterPlayer()
    {
        if (playerStats != null)
            return;

        PlayerStats foundPlayer = FindObjectOfType<PlayerStats>();

        if (foundPlayer == null)
        {
            Debug.LogWarning("PlayerHpUI: 씬에서 PlayerStats를 찾지 못했습니다.");
            HideHpUI();
            return;
        }

        RegisterPlayer(foundPlayer);
    }

    private void RegisterPlayer(PlayerStats newPlayerStats)
    {
        if (newPlayerStats == null)
        {
            Debug.LogWarning("PlayerHpUI: 등록할 PlayerStats가 null입니다.");
            return;
        }

        UnregisterPlayer();

        playerStats = newPlayerStats;

        playerStats.OnHealthChanged += UpdateHpUI;
        playerStats.OnDead += HandlePlayerDead;

        ShowHpUI();

        UpdateHpUI(playerStats.CurrentHealth, playerStats.MaxHealth);

        Debug.Log($"PlayerHpUI: 플레이어 연결 완료 - {playerStats.gameObject.name}");
    }

    private void UnregisterPlayer()
    {
        if (playerStats == null)
            return;

        playerStats.OnHealthChanged -= UpdateHpUI;
        playerStats.OnDead -= HandlePlayerDead;

        playerStats = null;
    }

    private void UpdateHpUI(int currentHealth, int maxHealth)
    {
        ShowHpUI();

        if (hpSlider != null)
        {
            hpSlider.minValue = 0;
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }
        else
        {
            Debug.LogWarning("PlayerHpUI: Hp Slider가 연결되지 않았습니다.");
        }

        if (hpText != null)
        {
            hpText.text = $"{currentHealth} / {maxHealth}";
        }
        else
        {
            Debug.LogWarning("PlayerHpUI: Hp Text가 연결되지 않았습니다.");
        }

        Debug.Log($"PlayerHpUI 갱신: {currentHealth} / {maxHealth}");
    }

    private void HandlePlayerDead()
    {
        Debug.Log("PlayerHpUI: 플레이어 사망 감지, HP UI 숨김");

        HideHpUI();
        UnregisterPlayer();
    }

    private void ShowHpUI()
    {
        if (hpUIRoot != null && !hpUIRoot.activeSelf)
            hpUIRoot.SetActive(true);
    }

    private void HideHpUI()
    {
        if (hpUIRoot != null && hpUIRoot.activeSelf)
            hpUIRoot.SetActive(false);
    }
}