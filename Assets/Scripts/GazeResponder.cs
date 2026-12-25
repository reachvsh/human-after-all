using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace HumanAfterAll
{
    /// <summary>
    /// A grabbable object that warms up while the user looks at it or holds it,
    /// and cools down when it is left alone.
    /// </summary>
    [RequireComponent(typeof(XRGrabInteractable))]
    public class GazeResponder : MonoBehaviour
    {
        [SerializeField] Color coolColor = new Color(0.35f, 0.45f, 0.6f);
        [SerializeField] Color warmColor = new Color(1f, 0.6f, 0.25f);

        [Tooltip("Seconds of attention needed to warm up fully.")]
        [SerializeField, Min(0.05f)] float warmUpSeconds = 1f;

        [Tooltip("Runs each time the object becomes fully warm.")]
        [SerializeField] UnityEvent onFullyWarm = new UnityEvent();

        XRGrabInteractable grab;
        Renderer body;
        bool gazed;
        float warmth;

        void Awake()
        {
            grab = GetComponent<XRGrabInteractable>();
            body = GetComponentInChildren<Renderer>();
            ApplyColor();
        }

        void Update()
        {
            var target = gazed || grab.isSelected ? 1f : 0f;
            if (Mathf.Approximately(warmth, target))
                return;

            warmth = Mathf.MoveTowards(warmth, target, Time.deltaTime / warmUpSeconds);
            ApplyColor();

            if (warmth >= 1f)
                onFullyWarm.Invoke();
        }

        public void SetGazed(bool value) => gazed = value;

        void ApplyColor()
        {
            if (body != null)
                body.material.color = Color.Lerp(coolColor, warmColor, warmth);
        }
    }
}
