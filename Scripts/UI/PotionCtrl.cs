using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionCtrl : MonoBehaviour
{
    // ================================
    // 포션 설정
    // ================================
    [Header("Potion Settings")]
    [SerializeField, Range(0f, 100f)] private float healPercent = 30f;
    [SerializeField] private float cooldownTime = 5f;

    // ================================
    // 플레이어 참조
    // ================================
    [Header("Player")]
    [SerializeField] private PlayerStats playerStats;
    [SerializeField] private bool autoFindPlayer = true;

    // ================================
    // UI 참조
    // ================================
    [Header("UI")]
    [SerializeField] private Button potionButton;
    [SerializeField] private Image potionIconImage;
    [SerializeField] private TextMeshProUGUI cooldownText;

    // ================================
    // UI 색상
    // ================================
    [Header("UI Color")]
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color cooldownColor = Color.gray;

    // ================================
    // 런타임 상태
    // ================================
    private bool isCooldown;
    private float cooldownTimer;

    private void Awake()
    {
        if (potionButton != null)
        {
            potionButton.onClick.AddListener(UsePotion);
        }

        RefreshUI();
    }

    private void Start()
    {
        TryFindPlayer();
        RefreshUI();
    }

    private void Update()
    {
        if (autoFindPlayer && playerStats == null)
        {
            TryFindPlayer();
        }

        UpdateCooldown();
    }

    private void OnDestroy()
    {
        if (potionButton != null)
        {
            potionButton.onClick.RemoveListener(UsePotion);
        }
    }

    // ================================
    // 포션 사용
    // ================================
    public void UsePotion()
    {
        if (isCooldown) return;

        if (playerStats == null)
        {
            TryFindPlayer();

            if (playerStats == null)
            {
                Debug.LogWarning("PotionCtrl: PlayerStats를 찾지 못했습니다.");
                return;
            }
        }

        if (playerStats.IsDead) return;

        if (playerStats.CurrentHealth >= playerStats.MaxHealth)
        {
            Debug.Log("체력이 이미 최대치입니다.");
            return;
        }

        int healValue = Mathf.CeilToInt(playerStats.MaxHealth * (healPercent / 100f));

        if (healValue <= 0)
        {
            Debug.LogWarning("PotionCtrl: 회복량이 0 이하입니다.");
            return;
        }

        playerStats.Heal(healValue);

        StartCooldown();
    }

    // ================================
    // 쿨타임 시작
    // ================================
    private void StartCooldown()
    {
        isCooldown = true;
        cooldownTimer = cooldownTime;

        RefreshUI();
    }

    // ================================
    // 쿨타임 갱신
    // ================================
    private void UpdateCooldown()
    {
        if (!isCooldown) return;

        cooldownTimer -= Time.deltaTime;

        if (cooldownTimer <= 0f)
        {
            cooldownTimer = 0f;
            isCooldown = false;
        }

        RefreshUI();
    }

    // ================================
    // UI 갱신
    // ================================
    private void RefreshUI()
    {
        if (potionButton != null)
        {
            potionButton.interactable = !isCooldown;
        }

        if (potionIconImage != null)
        {
            potionIconImage.color = isCooldown ? cooldownColor : availableColor;
        }

        if (cooldownText != null)
        {
            if (isCooldown)
            {
                cooldownText.gameObject.SetActive(true);
                cooldownText.text = Mathf.CeilToInt(cooldownTimer).ToString();
            }
            else
            {
                cooldownText.text = string.Empty;
                cooldownText.gameObject.SetActive(false);
            }
        }
    }

    // ================================
    // 플레이어 자동 탐색
    // ================================
    private void TryFindPlayer()
    {
        if (playerStats != null) return;

        playerStats = FindObjectOfType<PlayerStats>();
    }
}