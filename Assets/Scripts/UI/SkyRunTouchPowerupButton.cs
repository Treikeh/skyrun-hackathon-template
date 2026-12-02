using SkyRun.Flight;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SkyRun.UI
{
    /// <summary>
    /// Instant tap-to-use Powerup button (triggers on PointerDown so slight thumb movement on mobile never drops taps).
    /// Auto-resolves SkyRunPlaceholderItemUser if the serialized reference is cleared.
    /// </summary>
    public class SkyRunTouchPowerupButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private SkyRunPlaceholderItemUser itemUser;
        [SerializeField] private float pressedScale = 0.92f;

        private Vector3 defaultScale = Vector3.one;

        private void Awake()
        {
            defaultScale = transform.localScale;
            ResolveItemUser();
        }

        public void SetItemUser(SkyRunPlaceholderItemUser user)
        {
            itemUser = user;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            ResolveItemUser();
            transform.localScale = defaultScale * pressedScale;
            if (itemUser != null)
            {
                itemUser.UseHeldPowerup();
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            transform.localScale = defaultScale;
        }

        private void OnDisable()
        {
            transform.localScale = defaultScale;
        }

        private void ResolveItemUser()
        {
            if (itemUser == null)
            {
                itemUser = FindFirstObjectByType<SkyRunPlaceholderItemUser>();
            }
        }
    }
}
