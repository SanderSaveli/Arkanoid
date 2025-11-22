using TMPro;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class HealthView : MonoBehaviour
    {
        [Header("Components")]
        [SerializeField] private TMP_Text _text;

        private IHealthManager healthManager;
        private SignalBus signalBus;

        [Inject]
        public void Construct(IHealthManager scoreManager, SignalBus signalBus)
        {
            this.signalBus = signalBus;
            healthManager = scoreManager;
        }

        private void OnEnable()
        {
            signalBus.Subscribe<SignalHealthChanged>(HandleChangeHealth);
        }

        private void Start()
        {
            _text.text = healthManager.Health.ToString();
        }

        private void OnDisable()
        {
            signalBus.Unsubscribe<SignalHealthChanged>(HandleChangeHealth);
        }

        private void HandleChangeHealth(SignalHealthChanged ctx)
        {
            UpdateText(ctx.CurrentHealth);
        }

        private void UpdateText(int health)
        {
            _text.text = health.ToString();
        }
    }
}
