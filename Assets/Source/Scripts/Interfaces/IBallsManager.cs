using System.Collections.Generic;

namespace MiniIT.ARKANOID
{
    public interface IBallsManager
    {
        public IReadOnlyList<Ball> BallsInGame { get; }
        public Ball CreateNewBall();
        public void ChangeBallBehaviour(BallBehaviourType ballBehaviour);
    }
}
