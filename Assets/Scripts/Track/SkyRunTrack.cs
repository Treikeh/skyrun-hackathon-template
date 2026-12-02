using Dreamteck.Splines;
using UnityEngine;

namespace SkyRun.Track
{
    /// <summary>
    /// Core closed-loop spline track definition for SkyRun.
    /// Defines the playable flight corridor around a Dreamteck SplineComputer.
    /// </summary>
    [RequireComponent(typeof(SplineComputer))]
    public class SkyRunTrack : MonoBehaviour
    {
        [Header("Spline Reference")]
        [SerializeField] private SplineComputer splineComputer;

        [Header("Flight Corridor Bounds")]
        [Tooltip("Horizontal half-width of the playable flight corridor.")]
        [SerializeField] private float corridorHalfWidth = 14f;

        [Tooltip("Vertical half-height of the playable flight corridor.")]
        [SerializeField] private float corridorHalfHeight = 9f;

        [Header("Debug Gizmos")]
        [SerializeField] private bool drawCorridorGizmos = true;
        [SerializeField] private int gizmoSamples = 48;
        [SerializeField] private Color corridorColor = new Color(0.2f, 0.85f, 1f, 0.35f);

        private float cachedLength = 1f;

        public SplineComputer Spline => splineComputer != null ? splineComputer : (splineComputer = GetComponent<SplineComputer>());
        public float CorridorHalfWidth => corridorHalfWidth;
        public float CorridorHalfHeight => corridorHalfHeight;
        public float TotalLength => cachedLength;
        public bool IsClosed => splineComputer != null && splineComputer.isClosed;

        private void Awake()
        {
            if (splineComputer == null)
            {
                splineComputer = GetComponent<SplineComputer>();
            }

            RecalculateLength();
        }

        public void RecalculateLength()
        {
            if (splineComputer == null) return;
            float len = splineComputer.CalculateLength();
            cachedLength = len > 0.01f ? len : 1f;
        }

        /// <summary>
        /// Wraps a normalized spline percent into [0, 1) for closed-loop tracks.
        /// </summary>
        public double WrapPercent(double percent)
        {
            if (!IsClosed)
            {
                if (percent < 0.0) return 0.0;
                if (percent > 1.0) return 1.0;
                return percent;
            }

            double wrapped = percent % 1.0;
            if (wrapped < 0.0) wrapped += 1.0;
            return wrapped;
        }

        public SplineSample Evaluate(double percent)
        {
            return splineComputer.Evaluate(WrapPercent(percent), SplineComputer.EvaluateMode.Calculate);
        }

        public SplineSample Project(Vector3 worldPosition)
        {
            return splineComputer.Project(worldPosition);
        }

        /// <summary>
        /// Computes a world position offset inside the flight corridor at a given spline percent.
        /// </summary>
        public Vector3 GetCorridorWorldPosition(double percent, Vector2 localOffset, out SplineSample sample)
        {
            sample = Evaluate(percent);
            float clampedX = Mathf.Clamp(localOffset.x, -corridorHalfWidth, corridorHalfWidth);
            float clampedY = Mathf.Clamp(localOffset.y, -corridorHalfHeight, corridorHalfHeight);
            return sample.position + (sample.right * clampedX) + (sample.up * clampedY);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            if (!drawCorridorGizmos) return;
            if (splineComputer == null) splineComputer = GetComponent<SplineComputer>();
            if (splineComputer == null || splineComputer.pointCount < 2) return;

            Gizmos.color = corridorColor;
            int count = Mathf.Max(8, gizmoSamples);

            for (int i = 0; i < count; i++)
            {
                double t = (double)i / count;
                SplineSample s = splineComputer.Evaluate(t);
                Vector3 right = s.right * corridorHalfWidth;
                Vector3 up = s.up * corridorHalfHeight;

                Vector3 tl = s.position - right + up;
                Vector3 tr = s.position + right + up;
                Vector3 br = s.position + right - up;
                Vector3 bl = s.position - right - up;

                Gizmos.DrawLine(tl, tr);
                Gizmos.DrawLine(tr, br);
                Gizmos.DrawLine(br, bl);
                Gizmos.DrawLine(bl, tl);
            }
        }
#endif
    }
}
