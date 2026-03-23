using UnityEngine;

namespace TaigaSurvival.World
{
    public class DayNightCycle : MonoBehaviour
    {
        [SerializeField] private Light sun;
        [SerializeField] private float dayDurationMinutes = 30f;
        [Range(0f, 24f)] [SerializeField] private float currentHour = 8f;

        public float NormalizedTime => currentHour / 24f;

        private void Update()
        {
            float hoursPerSecond = 24f / (dayDurationMinutes * 60f);
            currentHour = (currentHour + Time.deltaTime * hoursPerSecond) % 24f;

            if (sun != null)
            {
                float sunAngle = (NormalizedTime * 360f) - 90f;
                sun.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);
                sun.intensity = Mathf.Clamp01(Mathf.Sin(NormalizedTime * Mathf.PI));
            }
        }
    }
}
