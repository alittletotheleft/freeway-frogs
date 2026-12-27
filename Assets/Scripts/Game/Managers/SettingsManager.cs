using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    [Header("Audio Mixer")]
    [Tooltip("Target AudioMixer where exposed volume parameters live.")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Exposed Mixer Parameter Names")]
    [SerializeField] private string masterParam = "MasterVolume";
    [SerializeField] private string musicParam = "MusicVolume";
    [SerializeField] private string sfxParam = "SFXVolume";

    [Header("UI Sliders (Optional)")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    // PlayerPrefs Keys
    private const string MasterPref = "Settings_MasterVolume";
    private const string MusicPref = "Settings_MusicVolume";
    private const string SFXPref = "Settings_SFXVolume";

    private const float MinDecibels = -80f;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        LoadAndApplyVolumes();
        HookUpSliders();
    }

    private void HookUpSliders()
    {
        float masterVal = PlayerPrefs.GetFloat(MasterPref, 0.75f);
        float musicVal = PlayerPrefs.GetFloat(MusicPref, 0.75f);
        float sfxVal = PlayerPrefs.GetFloat(SFXPref, 0.75f);

        if (masterSlider != null)
        {
            masterSlider.value = masterVal;
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        }

        if (musicSlider != null)
        {
            musicSlider.value = musicVal;
            musicSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxSlider != null)
        {
            sfxSlider.value = sfxVal;
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
        }
    }

    public void LoadAndApplyVolumes()
    {
        float masterVal = PlayerPrefs.GetFloat(MasterPref, 0.75f);
        float musicVal = PlayerPrefs.GetFloat(MusicPref, 0.75f);
        float sfxVal = PlayerPrefs.GetFloat(SFXPref, 0.75f);

        ApplyMixerVolume(masterParam, masterVal);
        ApplyMixerVolume(musicParam, musicVal);
        ApplyMixerVolume(sfxParam, sfxVal);
    }

    public void SetMasterVolume(float linearValue)
    {
        PlayerPrefs.SetFloat(MasterPref, linearValue);
        ApplyMixerVolume(masterParam, linearValue);
    }

    public void SetMusicVolume(float linearValue)
    {
        PlayerPrefs.SetFloat(MusicPref, linearValue);
        ApplyMixerVolume(musicParam, linearValue);
    }

    public void SetSFXVolume(float linearValue)
    {
        PlayerPrefs.SetFloat(SFXPref, linearValue);
        ApplyMixerVolume(sfxParam, linearValue);
    }

    private void ApplyMixerVolume(string parameterName, float linearValue)
    {
        if (audioMixer == null) return;

        // Linear (0.0001 - 1.0) to decibels (-80dB to 0dB)
        float clamped = Mathf.Clamp(linearValue, 0.0001f, 1f);
        float decibels = linearValue <= 0.0001f ? MinDecibels : Mathf.Log10(clamped) * 20f;

        audioMixer.SetFloat(parameterName, decibels);
    }

    private void OnDestroy()
    {
        if (masterSlider != null) masterSlider.onValueChanged.RemoveListener(SetMasterVolume);
        if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
    }
}