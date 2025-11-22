using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class BallManager : MonoBehaviour, IBallsManager
    {
        public IReadOnlyList<Ball> BallsInGame => ballList;
        [SerializeField] private BallSpawner ballSpawner;
        [SerializeField] private BallStarter ballStarter;

        private List<Ball> ballList;
        private IHealthManager healthManager;
        private BallBehaviourType currentBehaviour = BallBehaviourType.Normal;
        private IFXManager fxManager;

        [Inject]
        public void Construct(IHealthManager healthManager, IFXManager fXManager)
        {
            this.healthManager = healthManager;
            this.fxManager = fXManager;
        }

        private void Start()
        {
            ballList = new List<Ball>();
            CreateBallAtPlatform();
        }

        public Ball CreateNewBall()
        {
            Ball ball = ballSpawner.SpawnBall();
            InitBall(ball);
            return ball;
        }

        private void OnBallDestroyed(Ball ball)
        {
            ball.OnDestroyed -= OnBallDestroyed;
            ballList.Remove(ball);

            if (ballList.Count == 0)
            {
                CreateBallAtPlatform();
                healthManager.TakeDamage();
            }
        }

        private void CreateBallAtPlatform()
        {
            Ball startBall = ballSpawner.SpawnBall();
            InitBall(startBall);
            ballStarter.PrepareBall(startBall);
        }

        private void InitBall(Ball ball)
        {
            ball.ChangeBehaviour(CreateBehaviourOfType(currentBehaviour));
            ball.OnDestroyed += OnBallDestroyed;
            ballList.Add(ball);
        }

        public void ChangeBallBehaviour(BallBehaviourType ballBehaviour)
        {
            currentBehaviour = ballBehaviour;
            foreach (var ball in ballList)
            {
                ball.ChangeBehaviour(CreateBehaviourOfType(ballBehaviour));
            }
        }

        private IBallBehaviour CreateBehaviourOfType(BallBehaviourType ballBehaviour)
        {
            switch (ballBehaviour) 
            { 
                case BallBehaviourType.Normal:
                    return new NormalBallBehaviour();
                case BallBehaviourType.Explosion:
                    return new ExplosionBehaviour(1, fxManager);
                default:
                    return new NormalBallBehaviour();
            }
        }
    }
}
