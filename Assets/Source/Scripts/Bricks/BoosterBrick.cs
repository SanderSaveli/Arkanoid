using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    [RequireComponent(typeof(Brick))]
    public class BoosterBrick : MonoBehaviour
    {
        [SerializeField] private Brick brick;
        private IBoostrManager boostrManager;

        [Inject]
        public void Construct(IBoostrManager boostrManager)
        {
            this.boostrManager = boostrManager;
        }

        private void OnEnable()
        {
            brick.OnDestroy += SpawnBoost;
        }

        private void OnDisable()
        {
            brick.OnDestroy -= SpawnBoost;
        }

        private void SpawnBoost(Brick brick)
        {
            boostrManager.CreateNewRandomBooster(brick.transform.position);
        }
    }
}
