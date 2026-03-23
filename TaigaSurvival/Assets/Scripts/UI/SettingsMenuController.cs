using UnityEngine;
using UnityEngine.UI;
using TaigaSurvival.Core;

namespace TaigaSurvival.UI
{
    public class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private GameSettings gameSettings;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider lookSensitivitySlider;
        [SerializeField] private Dropdown qualityDropdown;
        [SerializeField] private Toggle invertYToggle;

        private void Start()
        {
            if (gameSettings == null)
                gameSettings = GameSettings.Instance;

            SyncFromSettings();
        }

        public void OnMasterVolumeChanged(float value)
        {
            if (gameSettings == null) return;
            gameSettings.SetMasterVolume(value);
            gameSettings.Save();
        }

        public void OnMusicVolumeChanged(float value)
        {
            if (gameSettings == null) return;
            gameSettings.SetMusicVolume(value);
            gameSettings.Save();
        }

        public void OnSfxVolumeChanged(float value)
        {
            if (gameSettings == null) return;
            gameSettings.SetSfxVolume(value);
            gameSettings.Save();
        }

        public void OnLookSensitivityChanged(float value)
        {
            if (gameSettings == null) return;
            gameSettings.SetLookSensitivity(value);
            gameSettings.Save();
        }

        public void OnQualityChanged(int index)
        {
            if (gameSettings == null) return;
            gameSettings.SetQualityLevel(index);
            gameSettings.Save();
        }

        public void OnInvertYChanged(bool value)
        {
            if (gameSettings == null) return;
            gameSettings.SetInvertY(value);
            gameSettings.Save();
        }

        public void SyncFromSettings()
        {
            if (gameSettings == null) return;

            if (masterVolumeSlider != null) masterVolumeSlider.value = gameSettings.MasterVolume;
            if (musicVolumeSlider != null) musicVolumeSlider.value = gameSettings.MusicVolume;
            if (sfxVolumeSlider != null) sfxVolumeSlider.value = gameSettings.SfxVolume;
            if (lookSensitivitySlider != null) lookSensitivitySlider.value = gameSettings.LookSensitivity;
            if (qualityDropdown != null) qualityDropdown.value = gameSettings.QualityLevel;
            if (invertYToggle != null) invertYToggle.isOn = gameSettings.InvertY;
        }
    }
}
