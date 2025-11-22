using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class ScoreBooster : Booster
    {
        [SerializeField] private int addScore = 1000;
        private IScoreManager scoreManager;

        [Inject]
        public void Construct(IScoreManager scoreManager)
        {
            this.scoreManager = scoreManager;
        }

        public override void UseBooster()
        {
            scoreManager.AddScore(addScore);
        }
    }
}
