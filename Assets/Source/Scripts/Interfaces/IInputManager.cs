using System;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public interface IInputManager
    {
        public Action<Vector2> OnPointerDrag { get; set; }
        public Action OnPointerUp { get; set; }
    }
}
