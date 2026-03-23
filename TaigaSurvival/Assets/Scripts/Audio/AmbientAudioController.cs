using UnityEngine;
using TaigaSurvival.World;

namespace TaigaSurvival.Audio
{
    public class AmbientAudioController : MonoBehaviour
    {
        [SerializeField] private AudioSource wind;
        [SerializeField] private AudioSource forest;
        [SerializeField] private AudioSource blizzard;
        [SerializeField] private WeatherSystem weather;

        private void Update()
        {
            if (weather == null) return;

            bool storm = weather.CurrentWeather == WeatherType.Blizzard;
            SetVolume(blizzard, storm ? 1f : 0f, 0.5f);
            SetVolume(wind, storm ? 0.9f : 0.4f, 0.3f);
            SetVolume(forest, storm ? 0.2f : 0.8f, 0.25f);
        }

        private void SetVolume(AudioSource src, float target, float speed)
        {
            if (src == null) return;
            src.volume = Mathf.MoveTowards(src.volume, target, Time.deltaTime * speed);
        }
    }
}
