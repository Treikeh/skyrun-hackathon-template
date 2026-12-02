using UnityEngine;

namespace SkyRun.Optimization
{
    /// <summary>
    /// Lightweight, zero-allocation distance culler for pre-placed cloud banks and distant track props.
    /// Disables renderers beyond cullDistance (matching fog end) to save WebGL/mobile GPU work.
    /// </summary>
    public class SkyRunDistanceCuller : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Transform referenceTransform;
        [SerializeField] private Renderer[] managedRenderers;

        [Header("Culling Settings")]
        [Tooltip("Renderers further than this distance from referenceTransform are disabled.")]
        [SerializeField] private float cullDistance = 420f;
        [Tooltip("Throttled check interval in seconds to keep Update cost minimal.")]
        [SerializeField] private float checkInterval = 0.2f;

        private Vector3[] cachedPositions;
        private float cullDistanceSqr;
        private float nextCheckTime;
        private int activeCount;

        public int ActiveRendererCount => activeCount;
        public int TotalRendererCount => managedRenderers != null ? managedRenderers.Length : 0;

        public void Configure(Transform target, Renderer[] renderers, float distance = 420f)
        {
            referenceTransform = target;
            managedRenderers = renderers;
            cullDistance = distance;
            CachePositions();
        }

        private void Awake()
        {
            if (referenceTransform == null && Camera.main != null)
            {
                referenceTransform = Camera.main.transform;
            }

            cullDistanceSqr = cullDistance * cullDistance;
            CachePositions();
        }

        private void OnValidate()
        {
            cullDistanceSqr = cullDistance * cullDistance;
        }

        private void Update()
        {
            if (referenceTransform == null || managedRenderers == null || managedRenderers.Length == 0) return;
            if (Time.time < nextCheckTime) return;

            nextCheckTime = Time.time + checkInterval;
            Vector3 refPos = referenceTransform.position;
            int visible = 0;

            for (int i = 0; i < managedRenderers.Length; i++)
            {
                Renderer r = managedRenderers[i];
                if (r == null) continue;

                Vector3 delta = cachedPositions[i] - refPos;
                bool shouldBeVisible = delta.sqrMagnitude <= cullDistanceSqr;

                if (r.enabled != shouldBeVisible)
                {
                    r.enabled = shouldBeVisible;
                }

                if (shouldBeVisible) visible++;
            }

            activeCount = visible;
        }

        private void CachePositions()
        {
            if (managedRenderers == null)
            {
                cachedPositions = null;
                return;
            }

            cachedPositions = new Vector3[managedRenderers.Length];
            for (int i = 0; i < managedRenderers.Length; i++)
            {
                if (managedRenderers[i] != null)
                {
                    cachedPositions[i] = managedRenderers[i].transform.position;
                }
            }
        }
    }
}
