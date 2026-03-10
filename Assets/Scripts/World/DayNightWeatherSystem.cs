using System;
using TaigaSurvival.Survival;
using UnityEngine;

namespace TaigaSurvival.World
{
    public enum WeatherType
    {
        Clear,
        Rain,
        Snow,
        Fog,
        Blizzard
    }

    public class DayNightWeatherSystem : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private float dayDurationMinutes = 20f;
        [SerializeField, Range(0f, 24f)] private float timeOfDay = 8f;

        [Header("Weather")]
        [SerializeField] private WeatherType currentWeather;
        [SerializeField] private float weatherChangeInterval = 180f;
        [SerializeField] private ParticleSystem rainFx;
        [SerializeField] private ParticleSystem snowFx;

        private float weatherTimer;

        public event Action<WeatherType> OnWeatherChanged;

        private void Update()
        {
            AdvanceTime();
            UpdateSun();
            UpdateWeather();
            ApplyTemperatureEffects();
        }

        private void AdvanceTime()
        {
            float hoursPerSecond = 24f / (dayDurationMinutes * 60f);
            timeOfDay += Time.deltaTime * hoursPerSecond;
            if (timeOfDay >= 24f)
            {
                timeOfDay -= 24f;
            }
        }

        private void UpdateSun()
        {
            if (sun == null)
            {
                return;
            }

            float angle = (timeOfDay / 24f) * 360f - 90f;
            sun.transform.rotation = Quaternion.Euler(angle, 35f, 0f);
            sun.intensity = timeOfDay is > 6f and < 20f ? 1f : 0.2f;
        }

        private void UpdateWeather()
        {
            weatherTimer += Time.deltaTime;
            if (weatherTimer < weatherChangeInterval)
            {
                return;
            }

            weatherTimer = 0f;
            currentWeather = (WeatherType)UnityEngine.Random.Range(0, Enum.GetValues(typeof(WeatherType)).Length);
            ApplyWeatherVfx();
            OnWeatherChanged?.Invoke(currentWeather);
        }

        private void ApplyWeatherVfx()
        {
            if (rainFx != null)
            {
                if (currentWeather == WeatherType.Rain) rainFx.Play(); else rainFx.Stop();
            }
            if (snowFx != null)
            {
                if (currentWeather == WeatherType.Snow || currentWeather == WeatherType.Blizzard) snowFx.Play(); else snowFx.Stop();
            }
        }

        private void ApplyTemperatureEffects()
        {
            if (playerStats == null)
            {
                return;
            }

            float baseTemp = timeOfDay is > 10f and < 17f ? -4f : -17f;
            float weatherPenalty = currentWeather switch
            {
                WeatherType.Clear => 0f,
                WeatherType.Rain => -2f,
                WeatherType.Fog => -1f,
                WeatherType.Snow => -6f,
                WeatherType.Blizzard => -12f,
                _ => 0f
            };

            playerStats.ModifyAmbientTemperature(baseTemp + weatherPenalty);
        }
    }
}
