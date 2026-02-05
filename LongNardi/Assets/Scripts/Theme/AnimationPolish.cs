using UnityEngine;

namespace LongNardi.Theme
{
    /// <summary>
    /// Animation polish and juice effects
    /// Task W6-004: Implement Animation Polish
    /// </summary>
    public class AnimationPolish : MonoBehaviour
    {
        [Header("Button Animations")]
        [SerializeField] private float _buttonPressScale = 0.95f;
        [SerializeField] private float _buttonAnimDuration = 0.1f;

        [Header("Checker Animations")]
        [SerializeField] private float _checkerBounceDuration = 0.3f;
        [SerializeField] private float _checkerBounceHeight = 0.1f;
        [SerializeField] private AnimationCurve _bounceCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

        [Header("Score Animations")]
        [SerializeField] private float _scoreIncrementDuration = 0.5f;
        [SerializeField] private AnimationCurve _scoreEaseCurve;

        [Header("ELO Animations")]
        [SerializeField] private float _eloRevealDuration = 2f;
        [SerializeField] private Color _eloGainColor = Color.green;
        [SerializeField] private Color _eloLossColor = Color.red;

        /// <summary>
        /// Animate button press
        /// </summary>
        public void AnimateButtonPress(Transform button)
        {
            if (button == null) return;

            LeanTween.cancel(button.gameObject);
            
            // Scale down
            LeanTween.scale(button.gameObject, Vector3.one * _buttonPressScale, _buttonAnimDuration)
                .setEase(LeanTweenType.easeOutQuad)
                .setOnComplete(() =>
                {
                    // Scale back up
                    LeanTween.scale(button.gameObject, Vector3.one, _buttonAnimDuration)
                        .setEase(LeanTweenType.easeInQuad);
                });
        }

        /// <summary>
        /// Animate checker placement bounce
        /// </summary>
        public void AnimateCheckerPlacement(Transform checker, Vector3 targetPosition)
        {
            if (checker == null) return;

            LeanTween.cancel(checker.gameObject);

            // Move to position with bounce
            LeanTween.move(checker.gameObject, targetPosition, _checkerBounceDuration)
                .setEase(_bounceCurve)
                .setOnComplete(() =>
                {
                    // Small bounce effect
                    Vector3 bouncePos = targetPosition + Vector3.up * _checkerBounceHeight;
                    LeanTween.move(checker.gameObject, bouncePos, 0.1f)
                        .setEase(LeanTweenType.easeOutQuad)
                        .setOnComplete(() =>
                        {
                            LeanTween.move(checker.gameObject, targetPosition, 0.1f)
                                .setEase(LeanTweenType.easeInQuad);
                        });
                });
        }

        /// <summary>
        /// Animate score increment with easing
        /// </summary>
        public void AnimateScoreIncrement(UnityEngine.UI.Text scoreText, int fromValue, int toValue)
        {
            if (scoreText == null) return;

            LeanTween.value(scoreText.gameObject, fromValue, toValue, _scoreIncrementDuration)
                .setEase(_scoreEaseCurve)
                .setOnUpdate((float val) =>
                {
                    scoreText.text = Mathf.RoundToInt(val).ToString();
                });
        }

        /// <summary>
        /// Animate ELO reveal with color and scale
        /// </summary>
        public void AnimateELOReveal(UnityEngine.UI.Text eloText, int fromElo, int toElo)
        {
            if (eloText == null) return;

            bool isGain = toElo > fromElo;
            Color targetColor = isGain ? _eloGainColor : _eloLossColor;

            // Animate value
            LeanTween.value(eloText.gameObject, fromElo, toElo, _eloRevealDuration)
                .setEase(LeanTweenType.easeOutQuad)
                .setOnUpdate((float val) =>
                {
                    int change = Mathf.RoundToInt(val) - fromElo;
                    eloText.text = $"{(change >= 0 ? "+" : "")}{change}";
                });

            // Animate color
            Color originalColor = eloText.color;
            LeanTween.value(eloText.gameObject, 0f, 1f, _eloRevealDuration * 0.5f)
                .setOnUpdate((float val) =>
                {
                    eloText.color = Color.Lerp(originalColor, targetColor, val);
                });

            // Pulse scale
            LeanTween.scale(eloText.gameObject, Vector3.one * 1.2f, 0.3f)
                .setEase(LeanTweenType.easeOutQuad)
                .setDelay(0.5f)
                .setOnComplete(() =>
                {
                    LeanTween.scale(eloText.gameObject, Vector3.one, 0.3f)
                        .setEase(LeanTweenType.easeInQuad);
                });
        }

        /// <summary>
        /// Confetti effect for victory
        /// </summary>
        public void PlayVictoryConfetti(Transform spawnPoint)
        {
            // Simple particle effect
            GameObject confetti = new GameObject("Confetti");
            confetti.transform.position = spawnPoint.position;

            ParticleSystem particles = confetti.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.startLifetime = 2f;
            main.startSpeed = 5f;
            main.startSize = 0.1f;
            main.maxParticles = 100;

            var emission = particles.emission;
            emission.rateOverTime = 50;

            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 25f;

            particles.Play();

            Destroy(confetti, 3f);
        }

        /// <summary>
        /// Shake animation for invalid move
        /// </summary>
        public void ShakeInvalidMove(Transform target)
        {
            if (target == null) return;

            Vector3 originalPos = target.localPosition;
            LeanTween.moveLocalX(target.gameObject, originalPos.x + 0.1f, 0.05f)
                .setEase(LeanTweenType.easeShake)
                .setLoopPingPong(3)
                .setOnComplete(() =>
                {
                    target.localPosition = originalPos;
                });
        }

        /// <summary>
        /// Fade in animation
        /// </summary>
        public void FadeIn(CanvasGroup canvasGroup, float duration = 0.3f)
        {
            if (canvasGroup == null) return;

            canvasGroup.alpha = 0f;
            LeanTween.alphaCanvas(canvasGroup, 1f, duration)
                .setEase(LeanTweenType.easeInQuad);
        }

        /// <summary>
        /// Fade out animation
        /// </summary>
        public void FadeOut(CanvasGroup canvasGroup, float duration = 0.3f, System.Action onComplete = null)
        {
            if (canvasGroup == null) return;

            LeanTween.alphaCanvas(canvasGroup, 0f, duration)
                .setEase(LeanTweenType.easeOutQuad)
                .setOnComplete(() => onComplete?.Invoke());
        }

        /// <summary>
        /// Slide in from side
        /// </summary>
        public void SlideIn(RectTransform rect, Vector2 fromOffset, float duration = 0.5f)
        {
            if (rect == null) return;

            Vector2 targetPos = rect.anchoredPosition;
            rect.anchoredPosition = targetPos + fromOffset;

            LeanTween.value(rect.gameObject, fromOffset, Vector2.zero, duration)
                .setEase(LeanTweenType.easeOutBack)
                .setOnUpdate((Vector2 val) =>
                {
                    rect.anchoredPosition = targetPos + val;
                });
        }

        /// <summary>
        /// Slide out to side
        /// </summary>
        public void SlideOut(RectTransform rect, Vector2 toOffset, float duration = 0.5f, System.Action onComplete = null)
        {
            if (rect == null) return;

            Vector2 startPos = rect.anchoredPosition;

            LeanTween.value(rect.gameObject, Vector2.zero, toOffset, duration)
                .setEase(LeanTweenType.easeInBack)
                .setOnUpdate((Vector2 val) =>
                {
                    rect.anchoredPosition = startPos + val;
                })
                .setOnComplete(() => onComplete?.Invoke());
        }

        /// <summary>
        /// Pulse animation for attention
        /// </summary>
        public void PulseAttention(Transform target, float scale = 1.1f, float duration = 0.5f)
        {
            if (target == null) return;

            LeanTween.scale(target.gameObject, Vector3.one * scale, duration * 0.5f)
                .setEase(LeanTweenType.easeOutQuad)
                .setLoopPingPong(1);
        }
    }

    /// <summary>
    /// Animation trigger component for UI elements
    /// </summary>
    public class UIAnimationTrigger : MonoBehaviour
    {
        [SerializeField] private AnimationPolish _animator;

        private void Start()
        {
            if (_animator == null)
            {
                _animator = FindObjectOfType<AnimationPolish>();
            }
        }

        /// <summary>
        /// Called by button onClick event
        /// </summary>
        public void OnButtonPressed()
        {
            _animator?.AnimateButtonPress(transform);
        }

        /// <summary>
        /// Called on UI panel show
        /// </summary>
        public void OnPanelShow()
        {
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                _animator?.FadeIn(canvasGroup);
            }
        }

        /// <summary>
        /// Called on UI panel hide
        /// </summary>
        public void OnPanelHide()
        {
            CanvasGroup canvasGroup = GetComponent<CanvasGroup>();
            if (canvasGroup != null)
            {
                _animator?.FadeOut(canvasGroup, 0.3f, () =>
                {
                    gameObject.SetActive(false);
                });
            }
        }
    }
}
