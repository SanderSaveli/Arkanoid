using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class BoosterMnager : MonoBehaviour, IBoostrManager
    {
        [SerializeField] private Transform boosterParent;
        [SerializeField] private List<Booster> boosters = new List<Booster>();

        private DiContainer container;

        [Inject]
        public void Construct(DiContainer diContainer)
        {
            container = diContainer;
        }

        public void CreateNewRandomBooster(Vector3 position)
        {
            Booster booster = boosters[Random.Range(0, boosters.Count)];

            container.InstantiatePrefabForComponent<Booster>(booster,position, Quaternion.identity, boosterParent);
        }
    }
}
