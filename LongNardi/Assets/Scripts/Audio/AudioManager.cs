using UnityEngine;
using System.Collections.Generic;

namespace LongNardi.Audio
{
    /// <summary>
    /// Audio manager for Long Nardi
    /// Task W6-003: Implement Audio System
    /// SKILL-004: AzerbaijaniTheme
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Audio Sources")]
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _ambientSource;

        [Header("Dice Sounds")]
        [SerializeField] private AudioClip[] _diceClatterSounds;  // 5 variations
        [SerializeField] private AudioClip _diceFeltThud;
        [SerializeField] private float _diceVolume = 0.7f;

        [Header("Checker Sounds")]
        [SerializeField] private AudioClip[] _checkerClickSounds;  // 3 variations
        [SerializeField] private AudioClip _checkerStackSound;
        [SerializeField] private float _checkerVolume = 0.5f;

        [Header("Game Event Sounds")]
        [SerializeField] private AudioClip _moveSound;
        [SerializeField] private AudioClip _invalidMoveSound;
        [SerializeField] private AudioClip _turnEndSound;

        [Header("Victory/Defeat Music")]
        [SerializeField] private AudioClip _victoryTar;  // Tar (string instrument) flourish
        [SerializeField] private AudioClip _defeatNey;   // Ney (flute) melancholy
        [SerializeField] private float _musicVolume = 0.6f;

        [Header("Ambient")]
        [SerializeField] private AudioClip _teahouseAmbient;  // Optional background
        [SerializeField] private float _ambientVolume = 0.3f;

        // Audio pools for performance
        private List<AudioSource> _sfxPool = new List<AudioSource>();
        private const int POOL_SIZE = 5;

        // Settings
        private bool _sfxEnabled = true;
        private bool _musicEnabled = true;
        private bool _ambientEnabled = true;

        private static AudioManager _instance;
        public static AudioManager Instance => _instance;

        private void Awake()
        {
            // Singleton pattern
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);

            InitializeAudioSources();
            LoadSettings();
        }

        private void InitializeAudioSources()
        {
            // Create audio sources if not assigned
            if (_sfxSource == null)
            {
                _sfxSource = gameObject.AddComponent<AudioSource>();
                _sfxSource.playOnAwake = false;
            }

            if (_musicSource == null)
            {
                _musicSource = gameObject.AddComponent<AudioSource>();
                _musicSource.playOnAwake = false;
                _musicSource.loop = false;
            }

            if (_ambientSource == null)
            {
                _ambientSource = gameObject.AddComponent<AudioSource>();
                _ambientSource.playOnAwake = false;
                _ambientSource.loop = true;
            }

            // Create SFX pool for overlapping sounds
            for (int i = 0; i < POOL_SIZE; i++)
            {
                AudioSource source = gameObject.AddComponent<AudioSource>();
                source.playOnAwake = false;
                _sfxPool.Add(source);
            }
        }

        private void LoadSettings()
        {
            _sfxEnabled = PlayerPrefs.GetInt("SFXEnabled", 1) == 1;
            _musicEnabled = PlayerPrefs.GetInt("MusicEnabled", 1) == 1;
            _ambientEnabled = PlayerPrefs.GetInt("AmbientEnabled", 1) == 1;

            ApplySettings();
        }

        private void ApplySettings()
        {
            _sfxSource.mute = !_sfxEnabled;
            _musicSource.mute = !_musicEnabled;
            _ambientSource.mute = !_ambientEnabled;

            foreach (var source in _sfxPool)
            {
                source.mute = !_sfxEnabled;
            }
        }

        #region Dice Sounds

        /// <summary>
        /// Play dice throw sound (wood clatter + felt thud)
        /// </summary>
        public void PlayDiceThrow()
        {
            if (!_sfxEnabled || _diceClatterSounds.Length == 0) return;

            // Random clatter variation
            int randomIndex = Random.Range(0, _diceClatterSounds.Length);
            AudioClip clatter = _diceClatterSounds[randomIndex];

            PlaySFX(clatter, _diceVolume);

            // Felt thud after delay
            if (_diceFeltThud != null)
            {
                Invoke(nameof(PlayDiceFeltThud), 0.3f);
            }
        }

        private void PlayDiceFeltThud()
        {
            PlaySFX(_diceFeltThud, _diceVolume * 0.7f);
        }

        #endregion

        #region Checker Sounds

        /// <summary>
        /// Play checker move sound (varies by distance)
        /// </summary>
        public void PlayCheckerMove(int distance)
        {
            if (!_sfxEnabled || _checkerClickSounds.Length == 0) return;

            // Pitch varies slightly by distance
            float pitch = 1.0f + (distance * 0.02f);
            pitch = Mathf.Clamp(pitch, 0.9f, 1.3f);

            int randomIndex = Random.Range(0, _checkerClickSounds.Length);
            AudioClip click = _checkerClickSounds[randomIndex];

            PlaySFX(click, _checkerVolume, pitch);
        }

        /// <summary>
        /// Play checker stack sound (stone-on-stone)
        /// </summary>
        public void PlayCheckerStack()
        {
            if (!_sfxEnabled || _checkerStackSound == null) return;

            PlaySFX(_checkerStackSound, _checkerVolume * 0.8f);
        }

        #endregion

        #region Game Event Sounds

        /// <summary>
        /// Play move confirmed sound
        /// </summary>
        public void PlayMoveConfirmed()
        {
            if (!_sfxEnabled || _moveSound == null) return;
            PlaySFX(_moveSound, 0.5f);
        }

        /// <summary>
        /// Play invalid move sound
        /// </summary>
        public void PlayInvalidMove()
        {
            if (!_sfxEnabled || _invalidMoveSound == null) return;
            PlaySFX(_invalidMoveSound, 0.6f);
        }

        /// <summary>
        /// Play turn end sound
        /// </summary>
        public void PlayTurnEnd()
        {
            if (!_sfxEnabled || _turnEndSound == null) return;
            PlaySFX(_turnEndSound, 0.4f);
        }

        #endregion

        #region Victory/Defeat Music

        /// <summary>
        /// Play victory music (Tar flourish - 3 seconds)
        /// </summary>
        public void PlayVictoryMusic()
        {
            if (!_musicEnabled || _victoryTar == null) return;

            _musicSource.clip = _victoryTar;
            _musicSource.volume = _musicVolume;
            _musicSource.Play();
        }

        /// <summary>
        /// Play defeat music (Ney melancholy)
        /// </summary>
        public void PlayDefeatMusic()
        {
            if (!_musicEnabled || _defeatNey == null) return;

            _musicSource.clip = _defeatNey;
            _musicSource.volume = _musicVolume * 0.8f;
            _musicSource.Play();
        }

        #endregion

        #region Ambient

        /// <summary>
        /// Start ambient teahouse sounds
        /// </summary>
        public void StartAmbient()
        {
            if (!_ambientEnabled || _teahouseAmbient == null) return;

            _ambientSource.clip = _teahouseAmbient;
            _ambientSource.volume = _ambientVolume;
            _ambientSource.loop = true;
            _ambientSource.Play();
        }

        /// <summary>
        /// Stop ambient sounds
        /// </summary>
        public void StopAmbient()
        {
            _ambientSource.Stop();
        }

        #endregion

        #region Core Audio Playback

        /// <summary>
        /// Play SFX with optional pitch variation
        /// </summary>
        private void PlaySFX(AudioClip clip, float volume, float pitch = 1.0f)
        {
            if (clip == null) return;

            // Get available audio source from pool
            AudioSource source = GetAvailableSource();
            if (source == null) return;

            source.clip = clip;
            source.volume = volume;
            source.pitch = pitch;
            source.Play();
        }

        /// <summary>
        /// Get available audio source from pool
        /// </summary>
        private AudioSource GetAvailableSource()
        {
            foreach (var source in _sfxPool)
            {
                if (!source.isPlaying)
                {
                    return source;
                }
            }

            // All sources busy, use first one
            return _sfxPool[0];
        }

        #endregion

        #region Settings

        /// <summary>
        /// Toggle SFX
        /// </summary>
        public void SetSFXEnabled(bool enabled)
        {
            _sfxEnabled = enabled;
            PlayerPrefs.SetInt("SFXEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplySettings();
        }

        /// <summary>
        /// Toggle music
        /// </summary>
        public void SetMusicEnabled(bool enabled)
        {
            _musicEnabled = enabled;
            PlayerPrefs.SetInt("MusicEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplySettings();
        }

        /// <summary>
        /// Toggle ambient
        /// </summary>
        public void SetAmbientEnabled(bool enabled)
        {
            _ambientEnabled = enabled;
            PlayerPrefs.SetInt("AmbientEnabled", enabled ? 1 : 0);
            PlayerPrefs.Save();
            ApplySettings();

            if (enabled && _teahouseAmbient != null)
            {
                StartAmbient();
            }
            else
            {
                StopAmbient();
            }
        }

        /// <summary>
        /// Get SFX enabled status
        /// </summary>
        public bool IsSFXEnabled => _sfxEnabled;

        /// <summary>
        /// Get music enabled status
        /// </summary>
        public bool IsMusicEnabled => _musicEnabled;

        /// <summary>
        /// Get ambient enabled status
        /// </summary>
        public bool IsAmbientEnabled => _ambientEnabled;

        #endregion
    }

    /// <summary>
    /// Audio event triggers for game objects
    /// </summary>
    public class AudioTrigger : MonoBehaviour
    {
        public enum TriggerType
        {
            DiceThrow,
            CheckerMove,
            CheckerStack,
            MoveConfirmed,
            InvalidMove,
            TurnEnd
        }

        [SerializeField] private TriggerType _triggerType;
        [SerializeField] private int _moveDistance = 1;

        /// <summary>
        /// Trigger the audio event
        /// </summary>
        public void Trigger()
        {
            if (AudioManager.Instance == null) return;

            switch (_triggerType)
            {
                case TriggerType.DiceThrow:
                    AudioManager.Instance.PlayDiceThrow();
                    break;
                case TriggerType.CheckerMove:
                    AudioManager.Instance.PlayCheckerMove(_moveDistance);
                    break;
                case TriggerType.CheckerStack:
                    AudioManager.Instance.PlayCheckerStack();
                    break;
                case TriggerType.MoveConfirmed:
                    AudioManager.Instance.PlayMoveConfirmed();
                    break;
                case TriggerType.InvalidMove:
                    AudioManager.Instance.PlayInvalidMove();
                    break;
                case TriggerType.TurnEnd:
                    AudioManager.Instance.PlayTurnEnd();
                    break;
            }
        }

        /// <summary>
        /// Set move distance for checker sounds
        /// </summary>
        public void SetMoveDistance(int distance)
        {
            _moveDistance = distance;
        }
    }
}
