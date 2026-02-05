using UnityEngine;

namespace LongNardi.Physics
{
    /// <summary>
    /// 3D Die prefab with physics components
    /// Task W3-001: Create Dice Prefab
    /// </summary>
    public class Die : MonoBehaviour
    {
        [Header("Physics Settings")]
        [SerializeField] private float _mass = 0.025f;  // kg - realistic bone die
        [SerializeField] private float _drag = 0.5f;
        [SerializeField] private float _angularDrag = 0.8f;
        [SerializeField] private PhysicMaterial _physicsMaterial;

        [Header("Components")]
        private Rigidbody _rigidbody;
        private BoxCollider _collider;

        // Pips (dots) on each face
        [SerializeField] private Transform[] _pips = new Transform[6];

        // Current face value (1-6)
        public int Value { get; private set; }
        public bool IsSettled { get; private set; }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
            _collider = GetComponent<BoxCollider>();

            ConfigurePhysics();
        }

        private void ConfigurePhysics()
        {
            // Set rigidbody properties
            _rigidbody.mass = _mass;
            _rigidbody.drag = _drag;
            _rigidbody.angularDrag = _angularDrag;

            // Apply physics material if provided
            if (_physicsMaterial != null)
            {
                _collider.material = _physicsMaterial;
            }
            else
            {
                // Create default material with Long Nardi board characteristics
                _collider.material = new PhysicMaterial
                {
                    friction = 0.6f,   // Wood surface friction
                    bounciness = 0.4f,  // Slight bounce
                    dynamicFriction = 0.6f,
                    staticFriction = 0.6f
                };
            }

            // Use gravity
            _rigidbody.useGravity = true;
        }

        /// <summary>
        /// Throw the die with initial force and torque
        /// </summary>
        public void Throw(Vector3 force, Vector3 torque)
        {
            _rigidbody.isKinematic = false;
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;

            _rigidbody.AddForce(force, ForceMode.Impulse);
            _rigidbody.AddTorque(torque, ForceMode.Impulse);

            IsSettled = false;
        }

        /// <summary>
        /// Force the die to stop (for timeout enforcement)
        /// </summary>
        public void ForceSettle()
        {
            _rigidbody.velocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        /// <summary>
        /// Update which face is pointing up
        /// Should be called when die is settled
        /// </summary>
        public void DetermineUpwardFace()
        {
            Vector3 up = transform.up;
            int bestFace = 1;
            float maxDot = -Mathf.Infinity;

            // Check each pip face (transform should be named or indexed)
            for (int i = 0; i < _pips.Length; i++)
            {
                if (_pips[i] == null) continue;

                Vector3 faceDirection = _pips[i].forward;  // Assuming pip faces outward
                float dot = Vector3.Dot(up, faceDirection);

                if (dot > maxDot)
                {
                    maxDot = dot;
                    bestFace = i + 1;  // 0-indexed to 1-indexed
                }
            }

            Value = bestFace;
            IsSettled = true;
        }

        /// <summary>
        /// Reset die to initial position (cupped hand)
        /// </summary>
        public void ResetToCup(Vector3 cupPosition, Quaternion cupRotation)
        {
            _rigidbody.isKinematic = true;
            transform.position = cupPosition;
            transform.rotation = cupRotation;
            IsSettled = false;
            Value = 0;
        }

        private void OnCollisionEnter(Collision collision)
        {
            // Optional: Play collision sound
            // Could trigger haptic feedback
        }
    }

    /// <summary>
    /// Configuration for dice physical properties
    /// </summary>
    [CreateAssetMenu(fileName = "DiceConfig", menuName = "Long Nardi/Dice Config")]
    public class DiceConfig : ScriptableObject
    {
        [Header("Physics")]
        public float mass = 0.025f;
        public float drag = 0.5f;
        public float angularDrag = 0.8f;
        public float friction = 0.6f;
        public float bounciness = 0.4f;

        [Header("Appearance")]
        public Material dieMaterial;
        public Texture2D[] pipTextures = new Texture2D[6];

        [Header("Haptics")]
        public float lightHapticIntensity = 0.1f;
        public float mediumHapticIntensity = 0.3f;
        public float heavyHapticIntensity = 0.5f;
    }
}
