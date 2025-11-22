using System;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class InputManager : MonoBehaviour, IInputManager
    {
        public Action<Vector2> OnPointerDrag { get; set; }
        public Action OnPointerUp { get; set; }

        [Tooltip("Area to detect press inside")]
        [SerializeField] SpriteRenderer inputArea;

        private Bounds areaBounds;
        private bool isDrag = false;
        private Vector2 previousCoursorPosition;

        void Start()
        {
            areaBounds = inputArea.bounds;
        }

        void Update()
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            HandleMouse();
#endif

#if UNITY_ANDROID || UNITY_IOS
        HandleTouch();
#endif
        }

        private void HandleMouse()
        {
            if (!Input.GetMouseButton(0))
            {
                EndDrag();
                return;
            }
            isDrag = true;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 world2D = new Vector2(worldPos.x, worldPos.y);
            previousCoursorPosition = world2D;

            if (areaBounds.Contains(world2D))
            {
                OnPointerDrag?.Invoke(world2D);
            }
        }

        private void HandleTouch()
        {
            if (Input.touchCount == 0)
            {
                EndDrag();
                return;
            }
            isDrag = true;
            Touch t = Input.GetTouch(0);
            if (t.phase == TouchPhase.Began ||
                t.phase == TouchPhase.Moved ||
                t.phase == TouchPhase.Stationary)
            {
                Vector3 worldPos = Camera.main.ScreenToWorldPoint(t.position);
                Vector2 world2D = new Vector2(worldPos.x, worldPos.y);
                previousCoursorPosition = world2D;

                if (areaBounds.Contains(world2D))
                {
                    OnPointerDrag?.Invoke(world2D);
                }
            }
        }

        private void EndDrag()
        {
            if (!isDrag)
            {
                return;
            }

            if (areaBounds.Contains(previousCoursorPosition))
            {
                isDrag = false;
                OnPointerUp?.Invoke();
            }
        }
    }
}
