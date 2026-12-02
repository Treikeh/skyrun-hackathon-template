using SkyRun.Flight;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SkyRun.UI
{
    /// <summary>
    /// Multi-touch safe hold-to-boost button for mobile portrait play and desktop clicks.
    /// Tracks the specific pointerId holding the button so steering with another finger never cancels boost.
    /// </summary>
    public class SkyRunTouchBoostButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private SkyRunFlightController flightController;
        [SerializeField] private float pressedScale = 0.92f;

        private Vector3 defaultScale = Vector3.one;
        private int activePointerId = int.MinValue;

        private void Awake()
        {
            defaultScale = transform.localScale;
            ResolveController();
        }

        public void SetFlightController(SkyRunFlightController controller)
        {
            flightController = controller;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            ResolveController();
            activePointerId = eventData.pointerId;
            if (flightController != null) flightController.SetTouchBoost(true);
            transform.localScale = defaultScale * pressedScale;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            ReleaseBoost();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            ReleaseBoost();
        }

        private void OnDisable()
        {
            ReleaseBoost();
        }

        private void ResolveController()
        {
            if (flightController == null)
            {
                flightController = FindFirstObjectByType<SkyRunFlightController>();
            }
        }

        private void ReleaseBoost()
        {
            activePointerId = int.MinValue;
            if (flightController != null) flightController.SetTouchBoost(false);
            transform.localScale = defaultScale;
        }
    }
}
