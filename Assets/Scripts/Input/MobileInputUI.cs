using UnityEngine;
using UnityEngine.EventSystems;

namespace TaigaSurvival.Input
{
    public class MobileInputUI : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private RectTransform joystickRoot;
        [SerializeField] private RectTransform joystickKnob;
        [SerializeField] private float maxRadius = 80f;

        public Vector2 MoveAxis { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool InteractPressed { get; private set; }

        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

        public void OnDrag(PointerEventData eventData)
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(joystickRoot, eventData.position, eventData.pressEventCamera, out local);
            local = Vector2.ClampMagnitude(local, maxRadius);
            joystickKnob.anchoredPosition = local;
            MoveAxis = local / maxRadius;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            MoveAxis = Vector2.zero;
            joystickKnob.anchoredPosition = Vector2.zero;
        }

        public void OnAttackButton(bool pressed) => AttackPressed = pressed;
        public void OnInteractButton(bool pressed) => InteractPressed = pressed;
    }
}
