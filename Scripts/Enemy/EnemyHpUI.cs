using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHpUI : MonoBehaviour 
{
    // ================================
    // 참조
    // ================================

    [Header("References")]

    // 체력을 표시할 적 스탯
    [SerializeField] private EnemyStats enemyStats;

    // HP 게이지로 사용할 Slider
    [SerializeField] private Slider hpSlider;

    // HP 수치를 표시할 텍스트
    // 예: 35 / 50
    [SerializeField] private TextMeshProUGUI hpText;

    // HP UI 전체 오브젝트
    // 사망 시 이 오브젝트를 숨김
    [SerializeField] private GameObject hpUIRoot;


    // ================================
    // Unity 생명주기
    // ================================

    private void Awake()
    {
        // EnemyStats를 직접 넣지 않았으면 부모 또는 자기 자신에서 자동으로 찾음
        if (enemyStats == null)
            enemyStats = GetComponentInParent<EnemyStats>();

        // UI Root를 안 넣었으면 자기 오브젝트를 Root로 사용
        if (hpUIRoot == null)
            hpUIRoot = gameObject;
    }

    private void OnEnable()
    {
        if (enemyStats == null)
            return;

        // 체력 변경 이벤트 등록
        enemyStats.OnHealthChanged += UpdateHpUI;

        // 사망 이벤트 등록
        enemyStats.OnDead += HideHpUI;
    }

    private void Start()
    {
        if (enemyStats == null)
            return;

        // 시작 시 현재 체력 값을 UI에 반영
        UpdateHpUI(enemyStats.CurrentHealth, enemyStats.MaxHealth);
    }

    private void OnDisable()
    {
        if (enemyStats == null)
            return;

        // 이벤트 중복 등록 방지를 위해 해제
        enemyStats.OnHealthChanged -= UpdateHpUI;
        enemyStats.OnDead -= HideHpUI;
    }


    // ================================
    // HP UI 갱신
    // ================================

    private void UpdateHpUI(int currentHealth, int maxHealth)
    {
        // UI가 꺼져 있다면 켬
        if (hpUIRoot != null && !hpUIRoot.activeSelf)
            hpUIRoot.SetActive(true);

        // Slider 값 갱신
        if (hpSlider != null)
        {
            hpSlider.maxValue = maxHealth;
            hpSlider.value = currentHealth;
        }

        // 체력 수치 텍스트 갱신
        if (hpText != null)
        {
            hpText.text = $"{currentHealth} / {maxHealth}";
        }
    }


    // ================================
    // HP UI 숨기기
    // ================================

    private void HideHpUI()
    {
        if (hpUIRoot != null)
            hpUIRoot.SetActive(false);
    }
}