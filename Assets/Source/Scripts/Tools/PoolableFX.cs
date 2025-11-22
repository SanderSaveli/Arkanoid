using Cysharp.Threading.Tasks;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class PoolableFX : MonoBehaviour, IPoolableObject<PoolableFX>
    {
        [SerializeField] private ParticleSystem particles;

        public Action<PoolableFX> OnBackToPool { get; set; }

        public async void OnActive()
        {
            particles.Play();
            await UniTask.WaitWhile(() =>
        particles != null && particles.IsAlive(true));
            OnBackToPool?.Invoke(this);
        }

        private void OnDestroy()
        {
            
        }
    }
}
