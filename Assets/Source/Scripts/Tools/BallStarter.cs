using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class BallStarter : MonoBehaviour
    {
        [SerializeField] private Transform followTransform;
        private IInputManager inputManager;
        private Ball ball;


        [Inject]
        public void Construct(IInputManager inputManager)
        {
            this.inputManager = inputManager;
        }

        private void Update()
        {
            if (ball != null)
            {
                ball.transform.position = followTransform.position;
            }
        }

        private void OnEnable()
        {
            inputManager.OnPointerUp += PushBall;
        }

        private void OnDisable()
        {
            inputManager.OnPointerUp -= PushBall;
        }

        public void PrepareBall(Ball ball)
        {
            this.ball = ball;
        }

        private void PushBall()
        {
            Debug.Log("PushBall");
            if (ball == null)
            {
                return;
            }

            ball.SetDirection(Vector2.up);
            ball = null;
        }
    }
}
