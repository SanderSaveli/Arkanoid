using UnityEngine;

namespace MiniIT.ARKANOID
{
    public interface IBallBehaviour
    {
        public void HandleCollisionWithBrick(Brick brick, Collision2D collision);
        public void OnEnter(Ball ball);
        public void OnExit();
    }
}
