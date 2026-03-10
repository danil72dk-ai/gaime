using System;
using UnityEngine;

namespace TaigaSurvival.Survival
{
    public enum StatusEffectType
    {
        None,
        Hypothermia,
        Infection,
        Injury
    }

    public class PlayerStats : MonoBehaviour
    {
        [Header("Core")]
        [SerializeField] private float maxHealth = 100f;
        [SerializeField] private float health = 100f;
        [SerializeField] private float hunger = 100f;
        [SerializeField] private float thirst = 100f;
        [SerializeField] private float bodyTemperature = 36.6f;
        [SerializeField] private float energy = 100f;

        [Header("Drain rates per second")]
        [SerializeField] private float hungerDrain = 0.8f;
        [SerializeField] private float thirstDrain = 1.2f;
        [SerializeField] private float energyDrain = 0.6f;

        [Header("Temperature")]
        [SerializeField] private float ambientTemperature = -10f;
        [SerializeField] private float clothingWarmthBonus;

        public event Action OnStatsChanged;

        public float Health => health;
        public float Hunger => hunger;
        public float Thirst => thirst;
        public float BodyTemperature => bodyTemperature;
        public float Energy => energy;

        public StatusEffectType ActiveStatus { get; private set; }

        private void Update()
        {
            float dt = Time.deltaTime;
            hunger = Mathf.Max(0f, hunger - hungerDrain * dt);
            thirst = Mathf.Max(0f, thirst - thirstDrain * dt);
            energy = Mathf.Max(0f, energy - energyDrain * dt);

            float targetTemperature = 36.6f + (ambientTemperature / 20f) + clothingWarmthBonus;
            bodyTemperature = Mathf.MoveTowards(bodyTemperature, targetTemperature, dt * 0.3f);

            EvaluateStatusEffects(dt);
            OnStatsChanged?.Invoke();
        }

        public void ModifyAmbientTemperature(float value) => ambientTemperature = value;
        public void AddWarmth(float value) => clothingWarmthBonus = value;

        public void Restore(float hungerPoints, float thirstPoints, float energyPoints, float healPoints)
        {
            hunger = Mathf.Clamp(hunger + hungerPoints, 0f, 100f);
            thirst = Mathf.Clamp(thirst + thirstPoints, 0f, 100f);
            energy = Mathf.Clamp(energy + energyPoints, 0f, 100f);
            health = Mathf.Clamp(health + healPoints, 0f, maxHealth);
            OnStatsChanged?.Invoke();
        }

        public void ApplyDamage(float amount)
        {
            health = Mathf.Clamp(health - amount, 0f, maxHealth);
            if (health <= 0f)
            {
                ActiveStatus = StatusEffectType.Injury;
            }
            OnStatsChanged?.Invoke();
        }

        private void EvaluateStatusEffects(float dt)
        {
            ActiveStatus = StatusEffectType.None;

            if (bodyTemperature < 34.5f)
            {
                ActiveStatus = StatusEffectType.Hypothermia;
                health = Mathf.Max(0f, health - 3f * dt);
            }
            else if (hunger < 5f || thirst < 5f)
            {
                ActiveStatus = StatusEffectType.Infection;
                health = Mathf.Max(0f, health - 1.5f * dt);
            }

            if (energy < 10f)
            {
                health = Mathf.Max(0f, health - 0.5f * dt);
            }
        }
    }
}
