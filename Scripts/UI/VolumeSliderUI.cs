using UnityEngine;
using UnityEngine.UI;

public class VolumeSliderUI : MonoBehaviour
{
    public enum VolumeType
    {
        Master,
        BGM,
        SFX
    }

    // ================================
    // 참조
    // ================================

    [Header("References")]
    [SerializeField] private Slider volumeSlider;


    // ================================
    // 설정
    // ================================

    [Header("Settings")]
    [SerializeField] private VolumeType volumeType;


    private void Awake()
    {
        if (volumeSlider == null)
            volumeSlider = GetComponent<Slider>();
    }

    private void Start()
    {
        if (volumeSlider == null)
        {
            Debug.LogWarning("VolumeSliderUI: Slider가 없습니다.");
            return;
        }

        // Slider 기본 설정
        volumeSlider.minValue = 0f;
        volumeSlider.maxValue = 1f;
        volumeSlider.wholeNumbers = false;

        // 테스트용: 저장값 없이 항상 1에서 시작
        volumeSlider.value = 1f;

        // 시작 시 실제 볼륨도 1로 적용
        SetVolume(1f);

        // Slider 값 변경 이벤트 등록
        volumeSlider.onValueChanged.AddListener(SetVolume);
    }

    private void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(SetVolume);
    }


    // ================================
    // 볼륨 적용
    // ================================

    private void SetVolume(float value)
    {
        if (SoundManager.Instance == null)
        {
            Debug.LogWarning("VolumeSliderUI: SoundManager를 찾을 수 없습니다.");
            return;
        }

        switch (volumeType)
        {
            case VolumeType.Master:
                SoundManager.Instance.SetMasterVolume(value);
                break;

            case VolumeType.BGM:
                SoundManager.Instance.SetBGMVolume(value);
                break;

            case VolumeType.SFX:
                SoundManager.Instance.SetSFXVolume(value);
                break;
        }
    }
}