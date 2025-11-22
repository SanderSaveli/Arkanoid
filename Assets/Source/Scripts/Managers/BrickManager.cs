using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class BrickManager : MonoBehaviour
    {
        [SerializeField] private Transform brickParent;
        private List<Brick> bricks;

        private SignalBus signalBus;
        private DiContainer container;
        private ILevelManager levelManager;

        [Inject]
        public void Construct(DiContainer diContainer, SignalBus signalBus, ILevelManager levelManager)
        {
            this.signalBus = signalBus;
            this.levelManager = levelManager;
            container = diContainer;
        }

        private void Start()
        {
            container.InstantiatePrefab(levelManager.LevelStructure, brickParent);
            bricks = brickParent.GetComponentsInChildren<Brick>().ToList();
            foreach (Brick brick in bricks)
            {
                brick.OnDestroy += BrickDeleted;
            }
        }

        private void BrickDeleted(Brick brick)
        {
            bricks.Remove(brick);
            brick.OnDestroy -= BrickDeleted;

            if (bricks.Count == 0)
            {
                signalBus.Fire(new SignalGameEnd(true));
            }
        }
    }
}
