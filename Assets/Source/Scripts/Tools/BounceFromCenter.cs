using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class BounceFromCenter : MonoBehaviour, IBallBounce
    {
        public Vector2 GetBounceDirection(Collision2D collision, Transform obj, Vector2 currentDirection)
        {
            Transform block = transform;

            Vector2 direction =
                (obj.position - block.position).normalized;

            return direction;
        }
    }
}
