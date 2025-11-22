using System.Linq;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class MoreBallBooster : Booster
    {
        [SerializeField] private int spawnBall = 3;
        private IBallsManager ballsManager;

        [Inject]
        public void Construct(IBallsManager ballsManager)
        {
            this.ballsManager = ballsManager;
        }

        public override void UseBooster()
        {
            Transform spawnPosition = ballsManager.BallsInGame.First().transform;
            float deltaAngle = 360f / spawnBall;

            for (int i = 0; i < spawnBall; i++)
            {
                Ball newBall = ballsManager.CreateNewBall();
                newBall.transform.position = spawnPosition.position;
                Vector2 direction = GetVectorByAngle(deltaAngle * i);
                newBall.SetDirection(direction);
            }
        }

        private Vector2 GetVectorByAngle(float angle)
        {
            float startAndle = -90; // Angle 0 is Up direction
            Vector2 vec = Vector2.zero;
            vec.x = Mathf.Cos(angle + startAndle);
            vec.y = Mathf.Sin(angle + startAndle);
            return vec;
        }
    }
}
