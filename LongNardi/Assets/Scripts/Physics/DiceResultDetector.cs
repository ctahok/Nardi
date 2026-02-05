using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace LongNardi.Physics
{
    /// <summary>
    /// Detects which face is up when dice are settled
    /// Task W3-003: Implement Dice Result Detection
    /// </summary>
    public class DiceResultDetector : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Die[] _dice = new Die[2];
        [SerializeField] private Transform _upDetector;

        [Header("Settings")]
        [SerializeField] private float _velocityThreshold = 0.05f;
        [SerializeField] private float _angularVelocityThreshold = 0.1f;
        [SerializeField] private float _stabilityCheckDelay = 0.2f;

        [Header("Events")]
        public UnityEvent<int[]> OnDiceResultsDetermined = new();

        private bool[] _wasSettled = new bool[2];
        private bool _checkingStability = false;

        private void Update()
        {
            if (_checkingStability) return;

            bool allSettled = true;

            for (int i = 0; i < _dice.Length; i++)
            {
                if (_dice[i] == null)
                {
                    allSettled = false;
                    break;
                }

                bool isMoving = IsDieMoving(_dice[i]);

                if (isMoving)
                {
                    allSettled = false;
                    _wasSettled[i] = false;
                }
                else if (!_wasSettled[i])
                {
                    // Die just stopped moving - verify stability
                    StartCoroutine(CheckStability(i));
                    _checkingStability = true;
                    allSettled = false;
                }
            }

            if (allSettled && _wasSettled[0] && _wasSettled[1])
            {
                FireResultsEvent();
            }
        }

        /// <summary>
        /// Check if a die is still moving
        /// </summary>
        private bool IsDieMoving(Die die)
        {
            Rigidbody rb = die.GetComponent<Rigidbody>();
            if (rb == null) return false;

            // Check linear velocity
            bool movingLinear = rb.velocity.magnitude > _velocityThreshold;

            // Check angular velocity
            bool movingAngular = rb.angularVelocity.magnitude > _angularVelocityThreshold;

            return movingLinear || movingAngular;
        }

        /// <summary>
        /// Verify die has truly settled (stable for short period)
        /// </summary>
        private IEnumerator CheckStability(int dieIndex)
        {
            Die die = _dice[dieIndex];
            Rigidbody rb = die.GetComponent<Rigidbody>();

            float startTime = Time.time;
            bool stable = true;

            while (Time.time - startTime < _stabilityCheckDelay)
            {
                if (IsDieMoving(die))
                {
                    stable = false;
                    break;
                }
                yield return new WaitForSeconds(0.05f);
            }

            if (stable)
            {
                _wasSettled[dieIndex] = true;
                die.DetermineUpwardFace();
            }

            _checkingStability = false;
        }

        /// <summary>
        /// Fire event with determined dice values
        /// </summary>
        private void FireResultsEvent()
        {
            if (!AreAllResultsReady()) return;

            int[] results = new int[_dice.Length];
            for (int i = 0; i < _dice.Length; i++)
            {
                if (_dice[i] != null)
                {
                    results[i] = _dice[i].Value;
                }
                else
                {
                    results[i] = 1;  // Default
                }
            }

            OnDiceResultsDetermined?.Invoke(results);
        }

        /// <summary>
        /// Check if both dice have determined their values
        /// </summary>
        private bool AreAllResultsReady()
        {
            foreach (var settled in _wasSettled)
            {
                if (!settled) return false;
            }
            return true;
        }

        /// <summary>
        /// Manual check for dice values (for testing/debugging)
        /// </summary>
        public int[] GetCurrentValues()
        {
            int[] values = new int[_dice.Length];
            for (int i = 0; i < _dice.Length; i++)
            {
                values[i] = _dice[i]?.Value ?? 1;
            }
            return values;
        }

        /// <summary>
        /// Reset detector for new turn
        /// </summary>
        public void Reset()
        {
            _wasSettled = new bool[2];
            _checkingStability = false;
        }
    }
}
