using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private BallManager ballManager;
        [SerializeField] private ScoreManager scoreManager;
        [SerializeField] private HealthManager healthManager;
        [SerializeField] private BoosterMnager boosterManager;
        [SerializeField] private FXManager fxmanager;
        [SerializeField] private LevelManager levelManager;
        [SerializeField] private InputManager inputManager;

        public override void InstallBindings()
        {
            SignalBusInstaller.Install(Container);
            Container.Bind<IBallsManager>().FromInstance(ballManager).AsSingle().NonLazy();
            Container.Bind<IScoreManager>().FromInstance(scoreManager).AsSingle().NonLazy();
            Container.Bind<IHealthManager>().FromInstance(healthManager).AsSingle().NonLazy();
            Container.Bind<IBoostrManager>().FromInstance(boosterManager).AsSingle().NonLazy();
            Container.Bind<IFXManager>().FromInstance(fxmanager).AsSingle().NonLazy();
            Container.Bind<ILevelManager>().FromInstance(levelManager).AsSingle().NonLazy();
            Container.Bind<IInputManager>().FromInstance(inputManager).AsSingle().NonLazy();

            Container.DeclareSignal<SignalScoreChanged>();
            Container.DeclareSignal<SignalHealthChanged>();
            Container.DeclareSignal<SignalGameEnd>();
        }
    }
}
