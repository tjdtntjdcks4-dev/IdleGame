using UnityEngine;

public class MenuToggle : MonoBehaviour // 버튼 클릭시 Ui 생성
{
    [SerializeField] private GameObject menuPanel;

    public void ToggleMenu()
    {
        menuPanel.SetActive(!menuPanel.activeSelf);
    }
}