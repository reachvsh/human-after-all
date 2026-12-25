using UnityEngine;

namespace HumanAfterAll
{
    /// <summary>
    /// Put this on the headset camera. Tells a GazeResponder when the user is facing it.
    /// Quest 2 has no eye tracking, so gaze means head direction.
    /// </summary>
    public class HeadGaze : MonoBehaviour
    {
        [SerializeField, Min(0.1f)] float maxDistance = 10f;

        [Tooltip("Aim forgiveness in meters. Larger values make objects easier to look at.")]
        [SerializeField, Min(0.001f)] float radius = 0.05f;

        [SerializeField] LayerMask layers = ~0;

        GazeResponder current;

        void Update()
        {
            GazeResponder next = null;
            if (Physics.SphereCast(transform.position, radius, transform.forward, out var hit,
                    maxDistance, layers, QueryTriggerInteraction.Ignore))
            {
                next = hit.collider.GetComponentInParent<GazeResponder>();
            }

            SetCurrent(next);
        }

        void OnDisable() => SetCurrent(null);

        void SetCurrent(GazeResponder next)
        {
            if (next == current)
                return;

            if (current != null)
                current.SetGazed(false);

            current = next;

            if (current != null)
                current.SetGazed(true);
        }
    }
}
