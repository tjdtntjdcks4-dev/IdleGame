using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoBehaviour
{
    // ================================
    // 싱글톤
    // ================================

    public static SoundManager Instance { get; private set; }


    // ================================
    // Audio Mixer
    // ================================

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [SerializeField] private AudioMixerGroup bgmGroup;
    [SerializeField] private AudioMixerGroup sfxGroup;


    // ================================
    // Audio Sources
    // ================================

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;


    // ================================
    // BGM
    // ================================

    [Header("BGM")]
    [SerializeField] private AudioClip startBGM;


    // ================================
    // Mixer Parameter Names
    // ================================

    private const string MASTER_VOLUME = "MasterVolume";
    private const string BGM_VOLUME = "BGMVolume";
    private const string SFX_VOLUME = "SFXVolume";


    private void Awake()
    {
        // 싱글톤 중복 방지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // 씬이 바뀌어도 유지
        DontDestroyOnLoad(gameObject);

        // AudioSource 준비
        CreateAudioSourcesIfNeeded();

        // 테스트용: 매번 기본 볼륨으로 시작
        ResetVolumeSettings();
    }

    private void Start()
    {
        // 시작 BGM 자동 재생
        if (startBGM != null)
        {
            PlayBGM(startBGM);
        }
    }


    // ================================
    // AudioSource 준비
    // ================================

    private void CreateAudioSourcesIfNeeded()
    {
        if (bgmSource == null)
        {
            GameObject bgmObject = new GameObject("BgmSource");
            bgmObject.transform.SetParent(transform);

            bgmSource = bgmObject.AddComponent<AudioSource>();
        }

        bgmSource.loop = true;
        bgmSource.playOnAwake = false;
        bgmSource.spatialBlend = 0f;

        if (bgmGroup != null)
            bgmSource.outputAudioMixerGroup = bgmGroup;


        if (sfxSource == null)
        {
            GameObject sfxObject = new GameObject("SfxSource");
            sfxObject.transform.SetParent(transform);

            sfxSource = sfxObject.AddComponent<AudioSource>();
        }

        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;

        if (sfxGroup != null)
            sfxSource.outputAudioMixerGroup = sfxGroup;
    }


    // ================================
    // BGM 재생
    // ================================

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("SoundManager: 재생할 BGM이 없습니다.");
            return;
        }

        if (bgmSource == null)
        {
            Debug.LogWarning("SoundManager: BGM Source가 없습니다.");
            return;
        }

        // 같은 BGM이 이미 재생 중이면 다시 재생하지 않음
        if (bgmSource.clip == clip && bgmSource.isPlaying)
            return;

        bgmSource.clip = clip;
        bgmSource.Play();

        Debug.Log($"BGM 재생: {clip.name}");
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }


    // ================================
    // SFX 재생
    // ================================

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("SoundManager: 재생할 SFX가 없습니다.");
            return;
        }

        if (sfxSource == null)
        {
            Debug.LogWarning("SoundManager: SFX Source가 없습니다.");
            return;
        }

        sfxSource.PlayOneShot(clip);
    }


    // ================================
    // 볼륨 설정
    // Slider 값은 0 ~ 1
    // ================================

    public void SetMasterVolume(float value)
    {
        SetMixerVolume(MASTER_VOLUME, value);
    }

    public void SetBGMVolume(float value)
    {
        SetMixerVolume(BGM_VOLUME, value);
    }

    public void SetSFXVolume(float value)
    {
        SetMixerVolume(SFX_VOLUME, value);
    }


    // ================================
    // Mixer 볼륨 적용
    // ================================

    private void SetMixerVolume(string parameterName, float value)
    {
        if (audioMixer == null)
        {
            Debug.LogWarning("SoundManager: AudioMixer가 연결되지 않았습니다.");
            return;
        }

        // 0은 Log10 계산이 안 되므로 아주 작은 값으로 보정
        value = Mathf.Clamp(value, 0.0001f, 1f);

        // Slider 0~1 값을 dB 값으로 변환
        float volumeDB = Mathf.Log10(value) * 20f;

        bool result = audioMixer.SetFloat(parameterName, volumeDB);

        if (!result)
        {
            Debug.LogWarning($"SoundManager: Mixer Parameter '{parameterName}'를 찾지 못했습니다.");
        }
    }


    // ================================
    // 테스트용 기본 볼륨 초기화
    // ================================

    private void ResetVolumeSettings()
    {
        SetMixerVolume(MASTER_VOLUME, 1f);
        SetMixerVolume(BGM_VOLUME, 1f);
        SetMixerVolume(SFX_VOLUME, 1f);
    }


    // ================================
    // UI Slider 초기값용
    // 저장 기능 제거 상태라 항상 1 반환
    // ================================

    public float GetMasterVolume()
    {
        return 1f;
    }

    public float GetBGMVolume()
    {
        return 1f;
    }

    public float GetSFXVolume()
    {
        return 1f;
    }
}