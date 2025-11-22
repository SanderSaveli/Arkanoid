using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    [RequireComponent(typeof(Brick))]
    public class BrickDestroyFX : MonoBehaviour
    {
        [SerializeField] private Brick brick;
        [SerializeField] private FXType fx;
        private IFXManager fxManager;

        [Inject]
        public void Construct(IFXManager fXManager)
        {
            this.fxManager = fXManager;
        }

        private void OnEnable()
        {
            brick.OnDestroy += PlayFX;
        }

        private void OnDisable()
        {
            brick.OnDestroy -= PlayFX;
        }

        private void PlayFX(Brick brick)
        {
            fxManager.PlayFXByType(fx, brick.transform.position);
        }
    }
}
