using Doozy.Runtime.UIManager.Containers;
using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class GameEndHandler : MonoBehaviour
    {
        [SerializeField] private UIView winView;
        [SerializeField] private UIView loseView;

        private SignalBus signalBus;

        [Inject]
        public void Construct(SignalBus signalBus)
        {
            this.signalBus = signalBus;
        }

        private void Start()
        {
            Time.timeScale = 1;
        }

        private void OnEnable()
        {
            signalBus.Subscribe<SignalGameEnd>(HandleGameEnd);
        }

        private void OnDisable()
        {
            signalBus.Unsubscribe<SignalGameEnd>(HandleGameEnd);
        }

        private void HandleGameEnd(SignalGameEnd ctx)
        {
            Time.timeScale = 0;
            if (ctx.IsWin)
            {
                winView.Show();
            }
            else
            {
                loseView.Show();
            }
        }
    }
}
