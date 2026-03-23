using UnityEngine;
using TaigaSurvival.World;

namespace TaigaSurvival.Survival
{
    public class PlayerSurvivalController : MonoBehaviour
    {
        [Header("Base Stats")]
        [SerializeField] private float health = 100f;
        [SerializeField] private float hunger = 100f;
        [SerializeField] private float thirst = 100f;
        [SerializeField] private float bodyTemperature = 36.6f;
        [SerializeField] private float energy = 100f;

        [Header("Decay")]
        [SerializeField] private float hungerDecayPerMinute = 3f;
        [SerializeField] private float thirstDecayPerMinute = 5f;
        [SerializeField] private float energyDecayPerMinute = 2.5f;
        [SerializeField] private WeatherSystem weatherSystem;

        public bool IsSick { get; private set; }
        public bool IsInjured { get; private set; }

        public float Health => health;
        public float Hunger => hunger;
        public float Thirst => thirst;
        public float BodyTemperature => bodyTemperature;
        public float Energy => energy;

        private void Update()
        {
            float dt = Time.deltaTime / 60f;
            hunger = Mathf.Max(0f, hunger - hungerDecayPerMinute * dt);
            thirst = Mathf.Max(0f, thirst - thirstDecayPerMinute * dt);
            energy = Mathf.Max(0f, energy - energyDecayPerMinute * dt);

            UpdateTemperature(dt);
            UpdateHealth(dt);
        }

        private void UpdateTemperature(float dt)
        {
            float ambientPenalty = 0f;
            if (weatherSystem != null)
            {
                ambientPenalty = weatherSystem.CurrentWeather switch
                {
                    WeatherType.Snow => 0.6f,
                    WeatherType.Blizzard => 1.2f,
                    WeatherType.Rain => 0.4f,
                    _ => 0.1f
                };
            }

            bodyTemperature -= ambientPenalty * dt;
            bodyTemperature = Mathf.Clamp(bodyTemperature, 30f, 39f);

            if (bodyTemperature < 35f && Random.value < 0.0015f)
                IsSick = true;
        }

        private void UpdateHealth(float dt)
        {
            bool starving = hunger <= 0f;
            bool dehydrated = thirst <= 0f;
            bool freezing = bodyTemperature < 34f;

            if (starving || dehydrated || freezing)
                health -= 7f * dt;
            else if (health < 100f)
                health += 1.5f * dt;

            health = Mathf.Clamp(health, 0f, 100f);
        }

        public void WarmUp(float amount) => bodyTemperature = Mathf.Min(39f, bodyTemperature + amount);
        public void Eat(float food, float water)
        {
            hunger = Mathf.Clamp(hunger + food, 0f, 100f);
            thirst = Mathf.Clamp(thirst + water, 0f, 100f);
        }

        public void ApplyInjury() => IsInjured = true;
    }
}
