using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class ExplosionBehaviour : NormalBallBehaviour
    {
        private float explosionRadius;
        private IFXManager fxManager;

        public ExplosionBehaviour(float explosionRadius, IFXManager fXManager)
        {
            this.explosionRadius = explosionRadius;
            fxManager = fXManager;
        }

        public override void HandleCollisionWithBrick(Brick brick, Collision2D collision)
        {
            base.HandleCollisionWithBrick(brick, collision);
            MakeExplosion();
        }

        private void MakeExplosion()
        {
            fxManager.PlayFXByType(FXType.Explosion, Ball.transform.position);

            Collider2D[] collider2D = Physics2D.OverlapCircleAll(Ball.transform.position, explosionRadius);

            foreach (Collider2D collider in collider2D)
            {
                if (collider.gameObject.TryGetComponent(out Brick brick))
                {
                    brick.Hit();
                }
            }
        }

        public override void OnEnter(Ball ball)
        {
            base.OnEnter(ball);
            ball.GetComponent<SpriteRenderer>().color = Color.red;
        }
    }
}
