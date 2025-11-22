using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class ChangeBallBehaviourStatus : Booster
    {
        [SerializeField] private BallBehaviourType type;

        private IBallsManager ballsManager;

        [Inject]
        public void Construct(IBallsManager ballsManager)
        {
            this.ballsManager = ballsManager;
        }

        public override void UseBooster()
        {
            ballsManager.ChangeBallBehaviour(type);
        }
    }
}
