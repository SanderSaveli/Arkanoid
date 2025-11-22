using System;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class Ball : MonoBehaviour, IPoolableObject<Ball>
    {
        public Rigidbody2D Rigidbody { get => rigidBody; set => rigidBody = value; }
        public float Speed { get => speed; set => speed = value; }
        public Action<Ball> OnBackToPool { get; set; }
        public Action<Ball> OnDestroyed { get; set; }
        public Vector2 Direction { get; set; }

        [SerializeField] private Rigidbody2D rigidBody;
        [SerializeField] private float speed;
        private IBallBehaviour ballBehaviour;

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(collision.gameObject.TryGetComponent(out Brick brick))
            {
                ballBehaviour.HandleCollisionWithBrick(brick, collision);
            }
            else
            {
                if (collision.gameObject.TryGetComponent(out IBallBounce bounceLogic))
                {
                    Direction = bounceLogic.GetBounceDirection(collision, transform, Direction);
                }
                else
                {
                    Vector2 normal = collision.contacts[0].normal;
                    Direction = Vector2.Reflect(Direction, normal).normalized;
                }
            }
            Rigidbody.velocity = Direction * speed;
        }

        public void SetDirection(Vector2 newDirection)
        {
            Direction = newDirection.normalized;
            Rigidbody.velocity = Direction * speed;
        }

        public void Destroy()
        {
            OnDestroyed?.Invoke(this);
            OnBackToPool?.Invoke(this);
        }

        public void OnActive()
        {
            Direction = Vector2.zero;
            Rigidbody.velocity = Vector2.zero;
        }

        public void ChangeBehaviour(IBallBehaviour ballBehaviour)
        {
            this.ballBehaviour?.OnExit();
            this.ballBehaviour = ballBehaviour;
            ballBehaviour.OnEnter(this);
        }
    }
}
