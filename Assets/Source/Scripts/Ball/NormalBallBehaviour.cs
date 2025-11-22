using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class NormalBallBehaviour : MonoBehaviour, IBallBehaviour
    {
        protected Ball Ball;

        public virtual void HandleCollisionWithBrick(Brick brick, Collision2D collision)
        {
            brick.Hit();
            ReflectDirection(collision);
        }

        public virtual void OnEnter(Ball ball)
        {
            Ball = ball;
            ball.GetComponent<SpriteRenderer>().color = Color.white;
        }

        public virtual void OnUpdate()
        {

        }

        public virtual void OnExit()
        {

        }

        protected virtual void ReflectDirection(Collision2D collision)
        {
            Vector2 normal = collision.contacts[0].normal;
            Ball.Direction = Vector2.Reflect(Ball.Direction, normal).normalized;
        }
    }
}
