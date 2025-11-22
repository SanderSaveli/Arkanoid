using DG.Tweening;
using TMPro;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class ScoreView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private TMP_Text text;

        [Header("Params")]
        [SerializeField] private float scaleFactor = 1.2f;
        [SerializeField] private float aimationDuration = 0.5f;

        private IScoreManager scoreManager;
        private SignalBus signalBus;
        private Sequence sequence;

        [Inject]
        public void Construct(IScoreManager scoreManager, SignalBus signalBus)
        {
            this.signalBus = signalBus;
            this.scoreManager = scoreManager;
        }

        private void OnEnable()
        {
            text.text = scoreManager.Score.ToString();
            signalBus.Subscribe<SignalScoreChanged>(HandleAddScore);
        }

        private void OnDisable()
        {
            signalBus.Unsubscribe<SignalScoreChanged>(HandleAddScore);
        }

        private void HandleAddScore(SignalScoreChanged ctx)
        {
            UpdateText(ctx.CurrentScore);
        }

        private void UpdateText(int score)
        {
            text.text = score.ToString();
            sequence?.Kill();

            sequence = DOTween.Sequence(text);
            sequence
                .Append(transform.DOScale(scaleFactor, aimationDuration).SetEase(Ease.OutCirc))
                .Append(transform.DOScale(1, aimationDuration)).SetEase(Ease.InSine)
                .OnKill(() => sequence = null);

        }

        private void OnDestroy()
        {
            sequence?.Kill();
        }
    }
}
