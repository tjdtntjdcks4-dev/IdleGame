using System;
using UnityEngine;

public class KillCountManager : MonoBehaviour
{
    // ================================
    // 싱글톤
    // ================================

    public static KillCountManager Instance { get; private set; }


    // ================================
    // 카운트 설정
    // ================================

    [Header("Kill Count Settings")]

    // 현재 처치한 적 수
    [SerializeField] private int currentKillCount = 0;

    // 최대 처치 카운트
    [SerializeField] private int maxKillCount = 10;


    // ================================
    // 외부 접근용 프로퍼티
    // ================================

    public int CurrentKillCount => currentKillCount;
    public int MaxKillCount => maxKillCount;

    public bool IsMaxReached => currentKillCount >= maxKillCount;


    // ================================
    // 이벤트
    // ================================

    public event Action<int, int> OnKillCountChanged;
    public event Action OnMaxKillCountReached;


    private void Awake()
    {
        // 싱글톤 중복 방지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        // 시작 시 현재 카운트 상태 알림
        OnKillCountChanged?.Invoke(currentKillCount, maxKillCount);
    }


    // ================================
    // 처치 카운트 증가
    // ================================

    public void AddKill()
    {
        // 이미 최대치에 도달했다면 증가하지 않음
        if (IsMaxReached)
        {
            Debug.Log($"처치 카운트 최대치 도달 상태: {currentKillCount} / {maxKillCount}");
            return;
        }

        currentKillCount++;
        currentKillCount = Mathf.Clamp(currentKillCount, 0, maxKillCount);

        Debug.Log($"적 처치 카운트: {currentKillCount} / {maxKillCount}");

        OnKillCountChanged?.Invoke(currentKillCount, maxKillCount);

        if (IsMaxReached)
        {
            Debug.Log("최대 처치 카운트 도달");
            OnMaxKillCountReached?.Invoke();
        }
    }


    // ================================
    // 처치 카운트 초기화
    // ================================

    public void ResetKillCount()
    {
        currentKillCount = 0;

        Debug.Log($"적 처치 카운트 초기화: {currentKillCount} / {maxKillCount}");

        OnKillCountChanged?.Invoke(currentKillCount, maxKillCount);
    }


    // ================================
    // 최대 처치 카운트 변경
    // ================================

    public void SetMaxKillCount(int value)
    {
        maxKillCount = Mathf.Max(1, value);
        currentKillCount = Mathf.Clamp(currentKillCount, 0, maxKillCount);

        Debug.Log($"최대 처치 카운트 변경: {currentKillCount} / {maxKillCount}");

        OnKillCountChanged?.Invoke(currentKillCount, maxKillCount);
    }
}