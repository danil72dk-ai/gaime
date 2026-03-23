using UnityEngine;
using UnityEngine.Audio;

namespace TaigaSurvival.Core
{
    public class GameSettings : MonoBehaviour
    {
        private const string MasterVolumeKey = "settings.masterVolume";
        private const string MusicVolumeKey = "settings.musicVolume";
        private const string SfxVolumeKey = "settings.sfxVolume";
        private const string SensitivityKey = "settings.lookSensitivity";
        private const string QualityKey = "settings.qualityLevel";
        private const string InvertYKey = "settings.invertY";

        public static GameSettings Instance { get; private set; }

        [SerializeField] private AudioMixer audioMixer;
        [SerializeField] private float defaultMasterVolume = 0.85f;
        [SerializeField] private float defaultMusicVolume = 0.75f;
        [SerializeField] private float defaultSfxVolume = 0.9f;
        [SerializeField] private float defaultLookSensitivity = 1f;
        [SerializeField] private int defaultQualityLevel = 1;
        [SerializeField] private bool defaultInvertY;

        public float MasterVolume { get; private set; }
        public float MusicVolume { get; private set; }
        public float SfxVolume { get; private set; }
        public float LookSensitivity { get; private set; }
        public int QualityLevel { get; private set; }
        public bool InvertY { get; private set; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            Load();
            Apply();
        }

        public void SetMasterVolume(float value)
        {
            MasterVolume = Mathf.Clamp01(value);
            ApplyVolume("MasterVolume", MasterVolume);
        }

        public void SetMusicVolume(float value)
        {
            MusicVolume = Mathf.Clamp01(value);
            ApplyVolume("MusicVolume", MusicVolume);
        }

        public void SetSfxVolume(float value)
        {
            SfxVolume = Mathf.Clamp01(value);
            ApplyVolume("SfxVolume", SfxVolume);
        }

        public void SetLookSensitivity(float value) => LookSensitivity = Mathf.Clamp(value, 0.1f, 3f);

        public void SetQualityLevel(int value)
        {
            QualityLevel = Mathf.Clamp(value, 0, QualitySettings.names.Length - 1);
            QualitySettings.SetQualityLevel(QualityLevel, true);
        }

        public void SetInvertY(bool value) => InvertY = value;

        public void Save()
        {
            PlayerPrefs.SetFloat(MasterVolumeKey, MasterVolume);
            PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
            PlayerPrefs.SetFloat(SfxVolumeKey, SfxVolume);
            PlayerPrefs.SetFloat(SensitivityKey, LookSensitivity);
            PlayerPrefs.SetInt(QualityKey, QualityLevel);
            PlayerPrefs.SetInt(InvertYKey, InvertY ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void Load()
        {
            MasterVolume = PlayerPrefs.GetFloat(MasterVolumeKey, defaultMasterVolume);
            MusicVolume = PlayerPrefs.GetFloat(MusicVolumeKey, defaultMusicVolume);
            SfxVolume = PlayerPrefs.GetFloat(SfxVolumeKey, defaultSfxVolume);
            LookSensitivity = PlayerPrefs.GetFloat(SensitivityKey, defaultLookSensitivity);
            QualityLevel = PlayerPrefs.GetInt(QualityKey, Mathf.Clamp(defaultQualityLevel, 0, Mathf.Max(0, QualitySettings.names.Length - 1)));
            InvertY = PlayerPrefs.GetInt(InvertYKey, defaultInvertY ? 1 : 0) == 1;
        }

        public void Apply()
        {
            SetMasterVolume(MasterVolume);
            SetMusicVolume(MusicVolume);
            SetSfxVolume(SfxVolume);
            SetLookSensitivity(LookSensitivity);
            SetQualityLevel(QualityLevel);
            SetInvertY(InvertY);
        }

        private void ApplyVolume(string exposedParameter, float normalizedValue)
        {
            if (audioMixer == null) return;
            float db = Mathf.Lerp(-80f, 0f, normalizedValue);
            audioMixer.SetFloat(exposedParameter, db);
        }
    }
}
