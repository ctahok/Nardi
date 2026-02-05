using UnityEngine;

namespace LongNardi.Performance
{
    /// <summary>
    /// Power save mode for battery efficiency
    /// Task W6-006: Implement Power Save Mode
    /// </summary>
    public class PowerSaveMode : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private int _normalTargetFrameRate = 60;
        [SerializeField] private int _powerSaveFrameRate = 30;
        [SerializeField] private int _normalPhysicsSubsteps = 2;
        [SerializeField] private int _powerSavePhysicsSubsteps = 1;

        [Header("Quality Settings")]
        [SerializeField] private bool _reduceParticlesInPowerSave = true;
        [SerializeField] private bool _reduceShadowsInPowerSave = true;
        [SerializeField] private bool _reduceTextureQualityInPowerSave = false;

        private bool _powerSaveModeEnabled = false;
        private int _originalShadowDistance;
        private ShadowQuality _originalShadowQuality;
        private int _originalTextureQuality;
        private int _originalParticleRaycastBudget;

        private void Start()
        {
            // Store original quality settings
            _originalShadowDistance = QualitySettings.shadowDistance;
            _originalShadowQuality = QualitySettings.shadows;
            _originalTextureQuality = QualitySettings.masterTextureLimit;
            _originalParticleRaycastBudget = QualitySettings.particleRaycastBudget;

            // Load saved preference
            bool enabled = PlayerPrefs.GetInt("PowerSaveEnabled", 0) == 1;
            SetPowerSaveMode(enabled);

            // Detect low battery and enable automatically
            StartCoroutine(MonitorBattery());
        }

        /// <summary>
        /// Enable or disable power save mode
        /// </summary>
        public void SetPowerSaveMode(bool enabled)
        {
            _powerSaveModeEnabled = enabled;
            PlayerPrefs.SetInt("PowerSaveEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();

            if (enabled)
            {
                EnablePowerSave();
            }
            else
            {
                DisablePowerSave();
            }

            Debug.Log($"Power Save Mode: {(enabled ? "Enabled" : "Disabled")}");
        }

        /// <summary>
        /// Enable power save optimizations
        /// </summary>
        private void EnablePowerSave()
        {
            // Reduce frame rate to 30 FPS
            Application.targetFrameRate = _powerSaveFrameRate;
            QualitySettings.vSyncCount = 0;  // Disable VSync for precise FPS control

            // Reduce physics simulation quality
            Time.fixedDeltaTime = 1f / _powerSaveFrameRate;
            Physics.defaultSolverIterations = _powerSavePhysicsSubsteps;

            // Reduce shadow quality
            if (_reduceShadowsInPowerSave)
            {
                QualitySettings.shadowDistance = _originalShadowDistance * 0.5f;
                QualitySettings.shadows = ShadowQuality.HardOnly;
            }

            // Reduce particles
            if (_reduceParticlesInPowerSave)
            {
                QualitySettings.particleRaycastBudget = _originalParticleRaycastBudget / 2;
                DisableNonEssentialParticles();
            }

            // Reduce texture quality (optional)
            if (_reduceTextureQualityInPowerSave)
            {
                QualitySettings.masterTextureLimit = 1;  // Half resolution
            }

            // Disable bloom/post-processing
            DisablePostProcessing();
        }

        /// <summary>
        /// Disable power save and restore normal quality
        /// </summary>
        private void DisablePowerSave()
        {
            // Restore frame rate to 60 FPS
            Application.targetFrameRate = _normalTargetFrameRate;
            QualitySettings.vSyncCount = 1;  // Enable VSync

            // Restore physics
            Time.fixedDeltaTime = 1f / 50f;  // Standard physics timestep
            Physics.defaultSolverIterations = _normalPhysicsSubsteps;

            // Restore shadows
            QualitySettings.shadowDistance = _originalShadowDistance;
            QualitySettings.shadows = _originalShadowQuality;

            // Restore particles
            QualitySettings.particleRaycastBudget = _originalParticleRaycastBudget;
            EnableNonEssentialParticles();

            // Restore texture quality
            QualitySettings.masterTextureLimit = _originalTextureQuality;

            // Enable post-processing
            EnablePostProcessing();
        }

        /// <summary>
        /// Disable non-essential particle effects
        /// </summary>
        private void DisableNonEssentialParticles()
        {
            ParticleSystem[] particles = FindObjectsOfType<ParticleSystem>();
            
            foreach (var ps in particles)
            {
                // Only disable decorative particles (not gameplay-critical ones)
                if (ps.gameObject.CompareTag("Decorative"))
                {
                    ps.Stop();
                    ps.gameObject.SetActive(false);
                }
            }
        }

        /// <summary>
        /// Enable non-essential particle effects
        /// </summary>
        private void EnableNonEssentialParticles()
        {
            ParticleSystem[] particles = FindObjectsOfType<ParticleSystem>(true);
            
            foreach (var ps in particles)
            {
                if (ps.gameObject.CompareTag("Decorative"))
                {
                    ps.gameObject.SetActive(true);
                    ps.Play();
                }
            }
        }

        /// <summary>
        /// Disable post-processing effects
        /// </summary>
        private void DisablePostProcessing()
        {
            // Find and disable post-processing volumes
            var volumes = FindObjectsOfType<UnityEngine.Rendering.Volume>();
            foreach (var volume in volumes)
            {
                volume.enabled = false;
            }
        }

        /// <summary>
        /// Enable post-processing effects
        /// </summary>
        private void EnablePostProcessing()
        {
            var volumes = FindObjectsOfType<UnityEngine.Rendering.Volume>(true);
            foreach (var volume in volumes)
            {
                volume.enabled = true;
            }
        }

        /// <summary>
        /// Monitor battery level and auto-enable power save
        /// </summary>
        private System.Collections.IEnumerator MonitorBattery()
        {
            while (true)
            {
                yield return new WaitForSeconds(30f);  // Check every 30 seconds

                float batteryLevel = SystemInfo.batteryLevel;
                
                // Auto-enable power save at 20% battery
                if (batteryLevel > 0 && batteryLevel < 0.2f && !_powerSaveModeEnabled)
                {
                    Debug.Log($"Low battery detected ({batteryLevel * 100}%), enabling power save mode");
                    SetPowerSaveMode(true);
                }
            }
        }

        /// <summary>
        /// Get current FPS
        /// </summary>
        public int GetCurrentFPS()
        {
            return (int)(1f / Time.deltaTime);
        }

        /// <summary>
        /// Check if power save is enabled
        /// </summary>
        public bool IsEnabled => _powerSaveModeEnabled;

        /// <summary>
        /// Get target frame rate
        /// </summary>
        public int GetTargetFrameRate()
        {
            return _powerSaveModeEnabled ? _powerSaveFrameRate : _normalTargetFrameRate;
        }

        /// <summary>
        /// Display FPS counter (debug)
        /// </summary>
        private void OnGUI()
        {
            if (Debug.isDebugBuild)
            {
                int fps = GetCurrentFPS();
                string mode = _powerSaveModeEnabled ? "Power Save" : "Normal";
                GUI.Label(new Rect(10, 10, 200, 30), $"FPS: {fps} ({mode})");
            }
        }
    }

    /// <summary>
    /// Performance monitor for battery usage tracking
    /// </summary>
    public class PerformanceMonitor : MonoBehaviour
    {
        [Header("Monitoring Settings")]
        [SerializeField] private float _monitorInterval = 5f;
        [SerializeField] private bool _logPerformanceMetrics = true;

        private float _lastMonitorTime;
        private int _frameCount;
        private float _deltaTimeSum;

        private void Update()
        {
            _frameCount++;
            _deltaTimeSum += Time.deltaTime;

            if (Time.time - _lastMonitorTime >= _monitorInterval)
            {
                RecordPerformanceMetrics();
                _lastMonitorTime = Time.time;
            }
        }

        /// <summary>
        /// Record performance metrics
        /// </summary>
        private void RecordPerformanceMetrics()
        {
            float avgFPS = _frameCount / _deltaTimeSum;
            float batteryLevel = SystemInfo.batteryLevel;
            int memoryUsageMB = (int)(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576);

            if (_logPerformanceMetrics)
            {
                Debug.Log($"[Performance] FPS: {avgFPS:F1}, Battery: {batteryLevel * 100:F0}%, Memory: {memoryUsageMB}MB");
            }

            // Check against PRD targets
            if (avgFPS < 30)
            {
                Debug.LogWarning($"Performance below 30 FPS: {avgFPS:F1}");
            }

            if (memoryUsageMB > 512)
            {
                Debug.LogWarning($"Memory usage exceeds 512MB: {memoryUsageMB}MB");
            }

            // Reset counters
            _frameCount = 0;
            _deltaTimeSum = 0f;
        }

        /// <summary>
        /// Get average FPS over last interval
        /// </summary>
        public float GetAverageFPS()
        {
            return _frameCount > 0 ? _frameCount / _deltaTimeSum : 0f;
        }

        /// <summary>
        /// Get current memory usage in MB
        /// </summary>
        public int GetMemoryUsageMB()
        {
            return (int)(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576);
        }

        /// <summary>
        /// Get battery level (0-1)
        /// </summary>
        public float GetBatteryLevel()
        {
            return SystemInfo.batteryLevel;
        }
    }
}
