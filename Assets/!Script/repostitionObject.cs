
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

namespace UnityEngine.XR.Interaction.Toolkit.Samples.ARStarterAssets
{
    /// <summary>
    /// Repositions an object on physics trigger enter with an <see cref="ARPlane"/>, with the bottom of the object on the plane surface.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class ARContactRepositionTrigger : MonoBehaviour
    {
        [SerializeField]
        [Tooltip("The object to reposition when contacting an AR plane.")]
        GameObject m_ObjectToReposition;

        /// <summary>
        /// The object to reposition when contacting an AR plane.
        /// </summary>
        public GameObject objectToReposition
        {
            get => m_ObjectToReposition;
            set => m_ObjectToReposition = value;
        }

        [SerializeField]
        [Tooltip("Whether to require that the AR Plane has an alignment of horizontal up to reposition on it.")]
        bool m_RequireHorizontalUpSurface = true;

        /// <summary>
        /// Whether to require that the <see cref="ARPlane"/> has an alignment of <see cref="PlaneAlignment.HorizontalUp"/> to reposition on it.
        /// </summary>
        public bool requireHorizontalUpSurface
        {
            get => m_RequireHorizontalUpSurface;
            set => m_RequireHorizontalUpSurface = value;
        }

        [SerializeField]
        [Tooltip("Whether to maintain the object's current rotation when repositioning.")]
        bool m_MaintainRotation = false;

        /// <summary>
        /// Whether to maintain the object's current rotation when repositioning.
        /// </summary>
        public bool maintainRotation
        {
            get => m_MaintainRotation;
            set => m_MaintainRotation = value;
        }

        [SerializeField]
        [Tooltip("Additional vertical offset to apply after positioning.")]
        float m_VerticalOffset = 0f;

        /// <summary>
        /// Additional vertical offset to apply after positioning.
        /// </summary>
        public float verticalOffset
        {
            get => m_VerticalOffset;
            set => m_VerticalOffset = value;
        }

        private Bounds m_ObjectBounds;

        /// <summary>
        /// See <see cref="MonoBehaviour"/>.
        /// </summary>
        void Start()
        {
            if (m_ObjectToReposition != null)
            {
                CalculateObjectBounds();
            }
        }

        void OnValidate()
        {
            if (m_ObjectToReposition != null)
            {
                CalculateObjectBounds();
            }
        }

        void CalculateObjectBounds()
        {
            var renderers = m_ObjectToReposition.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                m_ObjectBounds = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                {
                    m_ObjectBounds.Encapsulate(renderers[i].bounds);
                }
            }
            else
            {
                m_ObjectBounds = new Bounds(m_ObjectToReposition.transform.position, Vector3.zero);
            }
        }

        /// <summary>
        /// See <see cref="MonoBehaviour"/>.
        /// </summary>
        void OnTriggerEnter(Collider other)
        {
            if (m_ObjectToReposition == null)
                return;

            if (!TryGetSpawnSurfaceData(other, out var surfacePosition, out var surfaceNormal))
                return;

            var infinitePlane = new Plane(surfaceNormal, surfacePosition);
            var contactPoint = infinitePlane.ClosestPointOnPlane(transform.position);
            
            // Calculate the bottom offset
            float bottomOffset = m_ObjectBounds.extents.y;
            
            // Position the object so its bottom sits on the plane
            Vector3 finalPosition = contactPoint + (surfaceNormal * bottomOffset) + (surfaceNormal * m_VerticalOffset);

            if (m_MaintainRotation)
            {
                m_ObjectToReposition.SetActive(true);
                m_ObjectToReposition.transform.position = finalPosition;
            }
            else
            {
                m_ObjectToReposition.SetActive(true);
                // Align the object's up direction with the surface normal
                Quaternion newRotation = Quaternion.FromToRotation(Vector3.up, surfaceNormal) * m_ObjectToReposition.transform.rotation;
                m_ObjectToReposition.transform.SetPositionAndRotation(finalPosition, newRotation);
            }
        }

        /// <summary>
        /// Tries to get the surface position and normal from an object to potentially reposition on.
        /// </summary>
        public bool TryGetSpawnSurfaceData(Collider objectCollider, out Vector3 surfacePosition, out Vector3 surfaceNormal)
        {
            surfacePosition = default;
            surfaceNormal = default;

            var arPlane = objectCollider.GetComponent<ARPlane>();
            if (arPlane == null)
                return false;

            if (m_RequireHorizontalUpSurface && arPlane.alignment != PlaneAlignment.HorizontalUp)
                return false;

            surfaceNormal = arPlane.normal;
            surfacePosition = arPlane.center;
            return true;
        }
    }
}
