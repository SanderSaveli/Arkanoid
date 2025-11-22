using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class OutgameArea : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out Ball ball))
            {
                ball.Destroy();
            }
        }
    }
}
