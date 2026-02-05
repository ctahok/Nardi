using System;
using UnityEngine;
using UnityEngine.Events;

namespace LongNardi.Physics
{
    /// <summary>
    /// Handles swipe-to-throw gesture for dice
    /// Task W3-002: Implement Dice Thrower
    /// </summary>
    public class DiceThrower : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private Die[] _dice = new Die[2];
        [SerializeField] private Transform _cupTransform;
        [SerializeField] private Camera _diceCamera;

        [Header("Throw Settings")]
        [SerializeField] private float _forceMultiplier = 1000f;
        [SerializeField] private float _torqueMultiplier = 500f;
        [SerializeField] private float _minSwipeSpeed = 500f;
        [SerializeField] private float _maxSwipeSpeed = 5000f;

        [Header("Events")]
        public UnityEvent<int[]> OnDiceThrown = new();
        public UnityEvent<int[]> OnDiceSettled = new();

        private bool _isDragging = false;
        private Vector2 _startDragPosition;
        private bool _canThrow = true;

        private void Start()
        {
            ResetDiceToCup();
        }

        private void Update()
        {
            if (!_canThrow) return;

            HandleInput();
        }

        private void HandleInput()
        {
            // Check for touch/mouse press
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                StartDrag();
            }

            // Check for touch/mouse release (throw)
            if (Input.GetMouseButtonUp(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Ended))
            {
                if (_isDragging)
                {
                    ThrowDice();
                }
            }
        }

        private void StartDrag()
        {
            _isDragging = true;
            _startDragPosition = GetInputPosition();
        }

        private Vector2 GetInputPosition()
        {
#if UNITY_ANDROID || UNITY_IOS
            if (Input.touchCount > 0)
                return Input.GetTouch(0).position;
            return Input.mousePosition;
#else
            return Input.mousePosition;
#endif
        }

        private void ThrowDice()
        {
            if (!_isDragging) return;

            Vector2 endPosition = GetInputPosition();
            Vector2 swipeVector = endPosition - _startDragPosition;

            // Calculate swipe speed
            float swipeSpeed = swipeVector.magnitude / Time.deltaTime;

            // Normalize speed
            float clampedSpeed = Mathf.Clamp(swipeSpeed, _minSwipeSpeed, _maxSwipeSpeed);
            float normalizedForce = clampedSpeed / _maxSwipeSpeed;

            // Calculate force vector (in world space)
            Vector3 throwForce = CalculateThrowForce(swipeVector, normalizedForce);

            // Calculate random torque for tumble
            Vector3 torque = CalculateTorque(normalizedForce);

            // Apply to both dice
            foreach (var die in _dice)
            {
                if (die != null)
                {
                    die.Throw(throwForce, torque);
                }
            }

            _isDragging = false;
            _canThrow = false;  // Prevent multiple throws per turn

            // Fire thrown event
            int[] diceValues = new int[2];  // Will be updated on settle
            OnDiceThrown?.Invoke(diceValues);

            // Start settlement monitoring
            StartCoroutine(MonitorSettlement());
        }

        private Vector3 CalculateThrowForce(Vector2 swipeVector, float normalizedForce)
        {
            // Convert screen swipe to world direction
            Vector3 worldDirection = _diceCamera.ScreenToWorldPoint(new Vector3(swipeVector.x, swipeVector.y, 10))
                                    - _diceCamera.ScreenToWorldPoint(new Vector3(0, 0, 10));

            worldDirection.y = 0;  // Keep on board surface
            worldDirection.Normalize();

            float force = normalizedForce * _forceMultiplier;

            return worldDirection * force;
        }

        private Vector3 CalculateTorque(float normalizedForce)
        {
            // Random rotation on all axes for realistic tumble
            float xRotation = UnityEngine.Random.Range(-1f, 1f) * _torqueMultiplier * normalizedForce;
            float yRotation = UnityEngine.Random.Range(-1f, 1f) * _torqueMultiplier * normalizedForce;
            float zRotation = UnityEngine.Random.Range(-1f, 1f) * _torqueMultiplier * normalizedForce;

            return new Vector3(xRotation, yRotation, zRotation);
        }

        private System.Collections.IEnumerator MonitorSettlement()
        {
            float startTime = Time.time;
            bool allSettled = false;

            while (!allSettled)
            {
                // Check timeout
                if (Time.time - startTime > GameConstants.DICE_SETTLE_TIMEOUT)
                {
                    ForceSettle();
                    yield break;
                }

                // Check if all dice are settled
                allSettled = true;
                foreach (var die in _dice)
                {
                    if (die == null || !die.IsSettled)
                    {
                        allSettled = false;
                        break;
                    }
                }

                if (!allSettled)
                {
                    yield return new WaitForSeconds(0.1f);
                }
            }

            // All dice settled - determine values
            int[] finalValues = new int[2];
            foreach (var die in _dice)
            {
                if (die != null)
                {
                    die.DetermineUpwardFace();
                }
            }
            finalValues[0] = _dice[0]?.Value ?? 1;
            finalValues[1] = _dice[1]?.Value ?? 1;

            OnDiceSettled?.Invoke(finalValues);
        }

        private void ForceSettle()
        {
            foreach (var die in _dice)
            {
                die?.ForceSettle();
                die?.DetermineUpwardFace();
            }
        }

        private void ResetDiceToCup()
        {
            Vector3 cupPosition = _cupTransform?.position ?? Vector3.zero;
            Quaternion cupRotation = _cupTransform?.rotation ?? Quaternion.identity;

            foreach (var die in _dice)
            {
                die?.ResetToCup(cupPosition, cupRotation);
            }

            _canThrow = true;
        }

        /// <summary>
        /// Call this to enable a new throw
        /// </summary>
        public void EnableThrow()
        {
            ResetDiceToCup();
        }

        /// <summary>
        /// Get dice results from server (for multiplayer)
        /// </summary>
        public void SetServerDiceResults(int[] results, int seed)
        {
            UnityEngine.Random.InitState(seed);

            for (int i = 0; i < Mathf.Min(results.Length, _dice.Length); i++)
            {
                if (_dice[i] != null)
                {
                    // Apply small random forces to reach correct result
                    ApplyDeterministicThrow(_dice[i], results[i], seed + i);
                }
            }

            StartCoroutine(MonitorSettlement());
        }

        private void ApplyDeterministicThrow(Die die, int targetValue, int seed)
        {
            UnityEngine.Random.InitState(seed);

            // Create throw force
            Vector3 force = Vector3.up * 10f + Vector3.forward * 5f;
            Vector3 torque = new Vector3(
                UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f),
                UnityEngine.Random.Range(-100f, 100f)
            );

            die.Throw(force, torque);

            // Note: In production, would need deterministic physics
            // or predefined animation sequences
        }
    }
}
