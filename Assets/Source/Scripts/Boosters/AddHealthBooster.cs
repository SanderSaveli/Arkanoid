using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class AddHealthBooster : Booster
    {
        [SerializeField] private int addHealth = 1;
        private IHealthManager healthManager;

        [Inject]
        public void Construct(IHealthManager healthManager)
        {
            this.healthManager = healthManager;
        }

        public override void UseBooster()
        {
            healthManager.AddHealth(1);
        }
    }
}
