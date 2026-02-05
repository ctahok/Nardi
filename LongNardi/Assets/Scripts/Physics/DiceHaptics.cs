using UnityEngine;

namespace LongNardi.Physics
{
    /// <summary>
    /// Provides haptic feedback for dice events
    /// Task W3-005: Implement Haptic Feedback
    /// </summary>
    public class DiceHaptics : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float _bounceIntensity = 0.1f;
        [SerializeField] private float _settleIntensity = 0.3f;
        [SerializeField] private float _doublesIntensity = 0.5f;
        [SerializeField] private float _minBounceVelocity = 0.5f;

        private void Awake()
        {
            // Subscribe to die collision events
            Die[] dice = FindObjectsOfType<Die>();
            foreach (var die in dice)
            {
                // In production, would use events
                die.GetComponent<Die>()?.OnDiceBounce();
            }
        }

        /// <summary>
        /// Triggered when die bounces on board
        /// </summary>
        public void OnBounce(float impactVelocity)
        {
            if (impactVelocity < _minBounceVelocity) return;

            // Light vibration on bounce
            HapticFeedback(_bounceIntensity);
        }

        /// <summary>
        /// Triggered when dice settle
        /// </summary>
        public void OnSettled(bool isDoubles)
        {
            if (isDoubles)
            {
                // Long, distinct vibration for doubles
                HapticPulse(_doublesIntensity, 0.2f);
            }
            else
            {
                // Medium vibration for regular settle
                HapticFeedback(_settleIntensity);
            }
        }

        /// <summary>
        /// Triggered on doubles detection
        /// </summary>
        public void OnDoubles()
        {
            // Two quick pulses for doubles
            HapticPulse(_doublesIntensity, 0.1f);
            yield return new WaitForSeconds(0.15f);
            HapticPulse(_doublesIntensity, 0.1f);
        }

        /// <summary>
        /// Platform-agnostic haptic feedback
        /// </summary>
        private void HapticFeedback(float intensity)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidHaptics.Vibrate((long)(intensity * 100));
#elif UNITY_IOS && !UNITY_EDITOR
            iOSHaptics.NotificationFeedbackGenerator notificationGenerator =
                new iOSHaptics.NotificationFeedbackGenerator();

            iOSHaptics.NotificationFeedbackFeedbackType feedbackType = intensity switch
            {
                <= 0.15f => iOSHaptics.NotificationFeedbackFeedbackType.Impact_Light,
                <= 0.3f => iOSHaptics.NotificationFeedbackFeedbackType.Impact_Medium,
                _ => iOSHaptics.NotificationFeedbackFeedbackType.Impact_Heavy
            };

            notificationGenerator.Prepare();
            notificationGenerator.NotificationOccurred(feedbackType, iOSHaptics.NotificationFeedbackTiming.Now);
#endif
        }

        /// <summary>
        /// Pulsed haptic with duration
        /// </summary>
        private void HapticPulse(float intensity, float duration)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            AndroidHaptics.Vibrate((long)(intensity * 100), (long)(duration * 1000));
#elif UNITY_IOS && !UNITY_EDITOR
            iOSHaptics.ImpactFeedbackGenerator impactGenerator =
                new iOSHaptics.ImpactFeedbackGenerator(intensity);

            impactGenerator.Prepare();
            impactGenerator.ImpactOccurred(iosHaptics.ImpactFeedbackStyle.Medium);
#endif
        }

        /// <summary>
        /// Check if haptics are enabled
        /// </summary>
        public static bool HapticsEnabled()
        {
            // Check settings
            return PlayerPrefs.GetInt("HapticsEnabled", 1) == 1;
        }

        /// <summary>
        /// Set haptics enabled/disabled
        /// </summary>
        public static void SetHapticsEnabled(bool enabled)
        {
            PlayerPrefs.SetInt("HapticsEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
        }
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    /// <summary>
    /// Android haptics wrapper
    /// </summary>
    public static class AndroidHaptics
    {
        public static void Vibrate(long milliseconds)
        {
            if (!DiceHaptics.HapticsEnabled()) return;

            if (Handheld.Vibrator != null)
            {
                Handheld.Vibrator.Vibrate(milliseconds);
            }
        }
    }
#endif

#if UNITY_IOS && !UNITY_EDITOR
    /// <summary>
    /// iOS haptics wrapper
    /// </summary>
    public static class iOSHaptics
    {
        /// <summary>
        /// Notification feedback generator
        /// </summary>
        public class NotificationFeedbackGenerator
        {
            public NotificationFeedbackGenerator()
            {
                // Constructor - in production would call iOS API
            }

            public void Prepare() { }

            public void NotificationOccurred(NotificationFeedbackFeedbackType type, NotificationFeedbackTiming timing)
            {
                // Call iOS UINotificationFeedbackGenerator
                UnityEngine.iOS.Device.GenerateHapticNotification(type);
            }
        }

        public enum NotificationFeedbackFeedbackType
        {
            Impact_Light,
            Impact_Medium,
            Impact_Heavy
        }

        public enum NotificationFeedbackTiming
        {
            Now
        }

        /// <summary>
        /// Impact feedback generator
        /// </summary>
        public class ImpactFeedbackGenerator
        {
            private float _intensity;

            public ImpactFeedbackGenerator(float intensity)
            {
                _intensity = intensity;
            }

            public void Prepare() { }

            public void ImpactOccurred(ImpactFeedbackStyle style)
            {
                // Call iOS UINotificationFeedbackGenerator
                UnityEngine.iOS.Device.GenerateHapticFeedback(style);
            }
        }

        public enum ImpactFeedbackStyle
        {
            Light,
            Medium,
            Heavy
        }
    }

    public static class Device
    {
        public static void GenerateHapticNotification(object type)
        {
            // iOS notification feedback API call
            Handheld.Vibrate();
        }

        public static void GenerateHapticFeedback(object style)
        {
            // iOS impact feedback API call
            Handheld.Vibrate();
        }
    }
#endif
}
