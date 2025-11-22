using System;

namespace MiniIT.ARKANOID
{
    public interface IPoolableObject<T>
    {
        public Action<T> OnBackToPool { get; set; }
        public void OnActive();
    }
}
