
using System.Numerics;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;
using Quaternion = UnityEngine.Quaternion;
using Vector3 = UnityEngine.Vector3;

namespace FrameBattle.Battle
{
    public class Actor
    {
        private GameObject _loadedPrefab;
        public void Init(Transform  parent, int index, Vector3 heroPos)
        {
            var idx = (index % 2) + 1; 
            var handle = Addressables.LoadAssetAsync<GameObject>($"Hero{idx}");
            var tempGo = handle.WaitForCompletion();
            if (tempGo != null)
            {
                // Random.insideUnitSphere * 50
                _loadedPrefab = Object.Instantiate(tempGo, heroPos, Quaternion.identity);
                _loadedPrefab.name = $"Actor_{index}";
            }
        }

        public void StepFrame(int currentFrame)
        {
            // if (_loadedPrefab)
            // {
            //     _loadedPrefab.transform.localPosition = _dirOrigin * (currentFrame * 0.1f);
            // }
        }

        public void OnDestroy()
        {
            if (_loadedPrefab)
            {
                Object.Destroy(_loadedPrefab);
                _loadedPrefab =  null;
            }
        }
    }
}