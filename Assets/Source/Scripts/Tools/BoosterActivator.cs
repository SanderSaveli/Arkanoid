using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class BoosterActivator : MonoBehaviour
    {
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.TryGetComponent(out Booster booster))
            {
                booster.UseBooster();
                Destroy(booster.gameObject);
            }
        }
    }
}
