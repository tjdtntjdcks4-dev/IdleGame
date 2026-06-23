using TMPro;
using UnityEngine;

public class StageUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private StageManager stageManager;
    [SerializeField] private TMP_Text stageText;

    private void Start()
    {
        if (stageManager == null)
            stageManager = StageManager.Instance;

        if (stageText == null)
            stageText = GetComponent<TMP_Text>();

        if (stageManager == null)
        {
            Debug.LogWarning("StageUI: StageManager를 찾을 수 없습니다.");
            return;
        }

        if (stageText == null)
        {
            Debug.LogWarning("StageUI: Stage Text가 연결되지 않았습니다.");
            return;
        }

        stageManager.OnStageChanged -= HandleStageChanged;
        stageManager.OnStageChanged += HandleStageChanged;

        HandleStageChanged(
            stageManager.CurrentChapter,
            stageManager.CurrentStage
        );
    }

    private void OnDisable()
    {
        if (stageManager == null)
            return;

        stageManager.OnStageChanged -= HandleStageChanged;
    }

    private void HandleStageChanged(int chapter, int stage)
    {
        stageText.text = $"Stage {chapter}-{stage}";
    }
}