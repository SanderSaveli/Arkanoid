using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class ScoreManager : MonoBehaviour, IScoreManager
    {
        public int Score { get; private set; }

        private SignalBus _signalBus;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            _signalBus = signalBus;
        }

        public void AddScore(int score)
        {
            Score += score;
            _signalBus.Fire(new SignalScoreChanged(Score, score));
        }
    }
}
