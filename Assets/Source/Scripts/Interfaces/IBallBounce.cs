using UnityEngine;

namespace MiniIT.ARKANOID
{
    public interface IBallBounce
    {
        public Vector2 GetBounceDirection(Collision2D collision, Transform obj, Vector2 currentDirection);
    }
}
