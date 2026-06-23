using System;
using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance { get; private set; }

    [Header("Stage Settings")]
    [SerializeField] private int startChapter = 1;
    [SerializeField] private int startStage = 1;
    [SerializeField] private int maxStagePerChapter = 10;

    [Header("Runtime")]
    [SerializeField] private int currentChapter;
    [SerializeField] private int currentStage;

    public int CurrentChapter => currentChapter;
    public int CurrentStage => currentStage;
    public int MaxStagePerChapter => maxStagePerChapter;

    public string CurrentStageText => $"{currentChapter}-{currentStage}";

    public event Action<int, int> OnStageChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        currentChapter = startChapter;
        currentStage = startStage;
    }

    private void Start()
    {
        NotifyStageChanged();
    }

    public void AdvanceStage()
    {
        currentStage++;

        if (currentStage > maxStagePerChapter)
        {
            currentStage = 1;
            currentChapter++;
        }

        Debug.Log($"스테이지 이동: {CurrentStageText}");

        NotifyStageChanged();
    }

    public void ResetStage()
    {
        currentChapter = startChapter;
        currentStage = startStage;

        Debug.Log($"스테이지 초기화: {CurrentStageText}");

        NotifyStageChanged();
    }

    public void SetStage(int chapter, int stage)
    {
        if (chapter < 1)
            chapter = 1;

        if (stage < 1)
            stage = 1;

        currentChapter = chapter;
        currentStage = stage;

        if (currentStage > maxStagePerChapter)
        {
            currentStage = maxStagePerChapter;
        }

        Debug.Log($"스테이지 설정: {CurrentStageText}");

        NotifyStageChanged();
    }

    private void NotifyStageChanged()
    {
        OnStageChanged?.Invoke(currentChapter, currentStage);
    }
}