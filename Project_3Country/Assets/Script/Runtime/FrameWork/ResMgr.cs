using System;
using UnityEditor.AddressableAssets.Build.Layout;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Script.Runtime.FrameWork
{
    public class ResMgr
    {
        public void LoadAssetAsync(string path, Action<GameObject> callback)
        {
            Addressables.LoadAssetAsync<GameObject>(path);
        }
    }
}