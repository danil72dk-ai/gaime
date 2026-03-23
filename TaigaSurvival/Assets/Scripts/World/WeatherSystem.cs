using UnityEngine;

namespace TaigaSurvival.World
{
    public enum WeatherType { Clear, Rain, Snow, Fog, Blizzard }

    public class WeatherSystem : MonoBehaviour
    {
        [SerializeField] private float weatherDuration = 180f;
        [SerializeField] private ParticleSystem rainFx;
        [SerializeField] private ParticleSystem snowFx;
        [SerializeField] private ParticleSystem blizzardFx;
        [SerializeField] private GameObject fogVolume;

        public WeatherType CurrentWeather { get; private set; } = WeatherType.Clear;
        private float timer;

        private void Start() => ApplyWeather(CurrentWeather);

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer < weatherDuration) return;

            timer = 0f;
            CurrentWeather = (WeatherType)Random.Range(0, System.Enum.GetValues(typeof(WeatherType)).Length);
            ApplyWeather(CurrentWeather);
        }

        private void ApplyWeather(WeatherType type)
        {
            ToggleFx(rainFx, type == WeatherType.Rain);
            ToggleFx(snowFx, type == WeatherType.Snow);
            ToggleFx(blizzardFx, type == WeatherType.Blizzard);
            if (fogVolume != null) fogVolume.SetActive(type == WeatherType.Fog || type == WeatherType.Blizzard);

            RenderSettings.fog = type == WeatherType.Fog || type == WeatherType.Blizzard;
            RenderSettings.fogDensity = type == WeatherType.Blizzard ? 0.045f : 0.02f;
        }

        private static void ToggleFx(ParticleSystem fx, bool enabled)
        {
            if (fx == null) return;
            if (enabled && !fx.isPlaying) fx.Play();
            if (!enabled && fx.isPlaying) fx.Stop();
        }
    }
}
