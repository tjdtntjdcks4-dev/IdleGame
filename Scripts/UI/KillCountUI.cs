using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KillCountUI : MonoBehaviour
{
    // ================================
    // 참조
    // ================================

    [Header("References")]

    // 처치 카운트 매니저
    [SerializeField] private KillCountManager killCountManager;

    // 처치 수 표시 텍스트
    // 예: 3 / 10
    [SerializeField] private TextMeshProUGUI killCountText;

    // 처치 진행도를 표시할 Slider
    // 필요 없으면 비워둬도 됨
    [SerializeField] private Slider killCountSlider;

    // UI 전체 오브젝트
    // 필요 없으면 비워둬도 됨
    [SerializeField] private GameObject uiRoot;


    // ================================
    // Unity 생명주기
    // ================================

    private void Awake()
    {
        // UI Root를 안 넣었으면 자기 자신을 사용
        if (uiRoot == null)
            uiRoot = gameObject;
    }

    private void Start()
    {
        // KillCountManager 연결 시도
        RegisterKillCountManager();
    }

    private void OnDisable()
    {
        // 이벤트 해제
        UnregisterKillCountManager();
    }


    // ================================
    // KillCountManager 등록
    // ================================

    private void RegisterKillCountManager()
    {
        // Inspector에서 직접 넣지 않았다면 싱글톤으로 찾음
        if (killCountManager == null)
            killCountManager = KillCountManager.Instance;

        // 그래도 없으면 씬에서 직접 검색
        if (killCountManager == null)
            killCountManager = FindObjectOfType<KillCountManager>();

        if (killCountManager == null)
        {
            Debug.LogWarning("KillCountUI: KillCountManager를 찾을 수 없습니다.");
            HideUI();
            return;
        }

        // 이벤트 중복 등록 방지
        killCountManager.OnKillCountChanged -= UpdateKillCountUI;
        killCountManager.OnMaxKillCountReached -= HandleMaxKillCountReached;

        // 이벤트 등록
        killCountManager.OnKillCountChanged += UpdateKillCountUI;
        killCountManager.OnMaxKillCountReached += HandleMaxKillCountReached;

        ShowUI();

        // 시작 시 현재 값으로 UI 초기화
        UpdateKillCountUI(
            killCountManager.CurrentKillCount,
            killCountManager.MaxKillCount
        );

        Debug.Log("KillCountUI: KillCountManager 연결 완료");
    }

    private void UnregisterKillCountManager()
    {
        if (killCountManager == null)
            return;

        killCountManager.OnKillCountChanged -= UpdateKillCountUI;
        killCountManager.OnMaxKillCountReached -= HandleMaxKillCountReached;
    }


    // ================================
    // UI 갱신
    // ================================

    private void UpdateKillCountUI(int currentCount, int maxCount)
    {
        ShowUI();

        // 텍스트 갱신
        if (killCountText != null)
        {
            killCountText.text = $"{currentCount} / {maxCount}";
        }
        else
        {
            Debug.LogWarning("KillCountUI: KillCountText가 연결되지 않았습니다.");
        }

        // Slider 갱신
        if (killCountSlider != null)
        {
            killCountSlider.minValue = 0;
            killCountSlider.maxValue = maxCount;
            killCountSlider.value = currentCount;
        }

        Debug.Log($"KillCountUI 갱신: {currentCount} / {maxCount}");
    }


    // ================================
    // 최대 처치 수 도달 처리
    // ================================

    private void HandleMaxKillCountReached()
    {
        Debug.Log("KillCountUI: 최대 처치 카운트 도달");

        if (killCountText != null)
        {
            killCountText.text = $"{killCountManager.CurrentKillCount} / {killCountManager.MaxKillCount} Max";
        }
    }


    // ================================
    // UI 표시 / 숨김
    // ================================

    private void ShowUI()
    {
        if (uiRoot != null && !uiRoot.activeSelf)
            uiRoot.SetActive(true);
    }

    private void HideUI()
    {
        if (uiRoot != null && uiRoot.activeSelf)
            uiRoot.SetActive(false);
    }
}