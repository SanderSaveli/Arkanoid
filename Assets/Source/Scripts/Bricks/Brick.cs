using System;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class Brick : MonoBehaviour
    {
        public int HP => hp;
        public Action<Brick> OnHit;
        public Action<Brick> OnDestroy;

        [SerializeField] private int hp = 1;
        [SerializeField] private int scoreForBrick = 100;
        private IScoreManager scoreManager;

        [Inject]
        public void Construct(IScoreManager scoreManager)
        {
            this.scoreManager = scoreManager;
        }


        public void Hit()
        {
            hp--;
            OnHit?.Invoke(this);
            Debug.Log(hp);
            if (hp <= 0)
            {
                Destroy();
            }
        }

        public void Destroy()
        {
            hp = 0;
            OnDestroy?.Invoke(this);
            scoreManager.AddScore(scoreForBrick);
            Destroy(gameObject);
        }
    }
}
