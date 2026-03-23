using UnityEngine;
using UnityEngine.UI;
using TaigaSurvival.Survival;

namespace TaigaSurvival.UI
{
    public class MobileHUDController : MonoBehaviour
    {
        [SerializeField] private PlayerSurvivalController survival;
        [SerializeField] private Slider healthBar;
        [SerializeField] private Slider hungerBar;
        [SerializeField] private Slider thirstBar;
        [SerializeField] private Slider tempBar;
        [SerializeField] private Slider energyBar;

        [Header("Mobile Controls")]
        [SerializeField] private VirtualJoystick movementJoystick;
        [SerializeField] private Button attackButton;
        [SerializeField] private Button interactButton;
        [SerializeField] private Button inventoryButton;
        [SerializeField] private Button mapButton;

        private const float MaxStat = 100f;

        private void Update()
        {
            if (survival == null) return;

            if (healthBar != null) healthBar.value = Mathf.Clamp01(survival.Health / MaxStat);
            if (hungerBar != null) hungerBar.value = Mathf.Clamp01(survival.Hunger / MaxStat);
            if (thirstBar != null) thirstBar.value = Mathf.Clamp01(survival.Thirst / MaxStat);
            if (tempBar != null) tempBar.value = Mathf.InverseLerp(30f, 39f, survival.BodyTemperature);
            if (energyBar != null) energyBar.value = Mathf.Clamp01(survival.Energy / MaxStat);
        }

        public Vector2 GetMovementInput() => movementJoystick != null ? movementJoystick.Value : Vector2.zero;
    }
}
