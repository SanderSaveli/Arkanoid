using System;
using System.Collections.Generic;
using UnityEngine;

namespace MiniIT.ARKANOID
{
    public class FXManager : MonoBehaviour, IFXManager
    {
        [Serializable]
        private class FX
        {
            public FXType Type;
            public PoolableFX FXPrefab;
        }

        [SerializeField] private List<FX> fxList;
        [SerializeField] private Transform parent;

        private Dictionary<FXType, ObjectPool<PoolableFX>> fxDictionary;

        private void Start()
        {
            fxDictionary = new Dictionary<FXType, ObjectPool<PoolableFX>> ();
            foreach (FX fx in fxList)
            {
                fxDictionary.Add(fx.Type, new ObjectPool<PoolableFX>(fx.FXPrefab, parent, false, 5, 5));
            }
        }

        public void PlayFXByType(FXType type, Vector3 position)
        {
            PoolableFX fx = fxDictionary[type].Get();
            fx.transform.position = position;
        }
    }
}
