using UnityEngine;
using Zenject;

namespace MiniIT.ARKANOID
{
    public class PlatformController : MonoBehaviour
    {
        [SerializeField] private float platformYPosition = -2;

        private IInputManager inputManager;

        [Inject]
        public void Construct(IInputManager inputManager)
        {
            this.inputManager = inputManager;
        }

        private void Start()
        {
            HandleInput(Vector2.zero);
        }

        private void OnEnable()
        {
            inputManager.OnPointerDrag += HandleInput;
        }

        private void OnDisable()
        {
            inputManager.OnPointerDrag -= HandleInput;
        }

        private void HandleInput(Vector2 pos)
        {
            transform.position = new Vector2(pos.x, platformYPosition);
        }
    }
}
