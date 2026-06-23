using UnityEngine;

public class SoundPanelToggle : MonoBehaviour
{
    [Header("References")]

    // 열고 닫을 사운드 설정 패널
    [SerializeField] private GameObject soundPanel;

    [Header("Settings")]

    // 시작할 때 패널을 열어둘지 여부
    [SerializeField] private bool startOpen = false;

    private void Start()
    {
        if (soundPanel != null)
        {
            soundPanel.SetActive(startOpen);
        }
    }

    public void TogglePanel()
    {
        if (soundPanel == null)
        {
            Debug.LogWarning("SoundPanelToggle: SoundPanel이 연결되지 않았습니다.");
            return;
        }

        soundPanel.SetActive(!soundPanel.activeSelf);
    }

    public void OpenPanel()
    {
        if (soundPanel != null)
            soundPanel.SetActive(true);
    }

    public void ClosePanel()
    {
        if (soundPanel != null)
            soundPanel.SetActive(false);
    }
}