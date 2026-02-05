using UnityEngine;

namespace LongNardi.Physics
{
    /// <summary>
    /// Forces dice to settle if taking too long
    /// Task W3-004: Implement Dice Settle Timeout
    /// </summary>
    public class DiceSettleEnforcer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Die[] _dice;
        [SerializeField] private DiceResultDetector _resultDetector;

        [Header("Settings")]
        [SerializeField] private float _settleTimeout = 3f;
        [SerializeField] private float _dampingFactor = 0.95f;
        [SerializeField] private float _minVelocityToForceSettle = 0.1f;

        private bool _isEnforcing = false;
        private float _throwTime;

        private void Start()
        {
            Reset();
        }

        /// <summary>
        /// Called when dice are thrown
        /// </summary>
        public void OnDiceThrown()
        {
            _throwTime = Time.time;
            _isEnforcing = false;
        }

        private void Update()
        {
            if (_isEnforcing) return;

            // Check for timeout
            float elapsedTime = Time.time - _throwTime;
            if (elapsedTime > _settleTimeout)
            {
                CheckAndForceSettle();
            }
        }

        /// <summary>
        /// Check if dice are taking too long and force settle
        /// </summary>
        private void CheckAndForceSettle()
        {
            bool needsForceSettle = true;

            foreach (var die in _dice)
            {
                if (die == null) continue;

                Rigidbody rb = die.GetComponent<Rigidbody>();
                if (rb != null) continue;

                // Only force if die is still moving significantly
                if (rb.velocity.magnitude < _minVelocityToForceSettle &&
                    rb.angularVelocity.magnitude < _minVelocityToForceSettle)
                {
                    needsForceSettle = true;
                }
                else
                {
                    needsForceSettle = false;
                    break;
                }
            }

            if (needsForceSettle)
            {
                StartCoroutine(ForceSettleCoroutine());
            }
        }

        /// <summary>
        /// Gradually dampen velocity to natural-looking settle
        /// </summary>
        private IEnumerator ForceSettleCoroutine()
        {
            _isEnforcing = true;

            int frames = 0;
            while (frames < 60)  // Max 1 second of damping
            {
                bool allStopped = true;

                foreach (var die in _dice)
                {
                    if (die == null) continue;

                    Rigidbody rb = die.GetComponent<Rigidbody>();
                    if (rb != null) continue;

                    // Apply damping
                    rb.velocity *= _dampingFactor;
                    rb.angularVelocity *= _dampingFactor;

                    // Check if nearly stopped
                    if (rb.velocity.magnitude > 0.001f ||
                        rb.angularVelocity.magnitude > 0.001f)
                    {
                        allStopped = false;
                    }
                    else
                    {
                        // Stop completely if very slow
                        rb.velocity = Vector3.zero;
                        rb.angularVelocity = Vector3.zero;
                    }
                }

                frames++;

                if (allStopped)
                {
                    break;
                }

                yield return new WaitForFixedUpdate();
            }

            // Final stop - ensure dice are completely settled
            foreach (var die in _dice)
            {
                die?.ForceSettle();
            }

            // Mark as settled and determine values
            _resultDetector?.FireResultsEvent();

            _isEnforcing = false;
        }

        /// <summary>
        /// Reset for new throw
        /// </summary>
        public void Reset()
        {
            _throwTime = Time.time;
            _isEnforcing = false;
        }
    }
}
