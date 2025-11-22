using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class BallSpawner : MonoBehaviour
    {
        [SerializeField] private Ball ballPrefab;
        [SerializeField] private Transform ballsParent;
        private InjectionObjectPool<Ball> ballPool;
        private DiContainer container;

        [Inject]
        public void Construct(DiContainer container)
        {
            this.container = container;
        }

        private void Awake()
        {
            ballPool = new InjectionObjectPool<Ball>(container, ballPrefab, ballsParent);
        }

        public Ball SpawnBall()
        {
            return ballPool.Get();
        }
    }
}
