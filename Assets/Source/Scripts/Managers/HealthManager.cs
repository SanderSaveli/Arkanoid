using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class HealthManager : MonoBehaviour, IHealthManager
    {
        public int Health { get; private set; }

        [SerializeField] private int startHealth = 3;

        private SignalBus signalBus;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            this.signalBus = signalBus;
        }

        private void Awake()
        {
            Health = startHealth;
        }

        public void TakeDamage()
        {
            Health--;
            signalBus.Fire(new SignalHealthChanged(Health, -1));
            if (Health <= 0)
            {
                signalBus.Fire(new SignalGameEnd(false));
            }
        }

        public void AddHealth(int health)
        {
            Health += health;
            signalBus.Fire(new SignalHealthChanged(Health, health));
        }
    }
}
