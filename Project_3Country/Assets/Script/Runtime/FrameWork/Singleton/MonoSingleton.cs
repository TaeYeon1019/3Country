using UnityEngine;
using UObject = UnityEngine.Object;

namespace ZFrameWork.Core
{
    [AutoSingleton(true)]
    public class MonoSingleton<T> : MonoBehaviour where T : Component
    {
        #region [Fields]

        private static T _instance;
        private static bool _destroyed;

        public static T Instance
        {
            get { return GetInstance(); }
        }

        #endregion

        #region [Business]

        protected virtual void Awake()
        {
            if (_instance != null && _instance.gameObject != this.gameObject)
            {
                if (Application.isPlaying)
                {
                    UObject.Destroy(this.gameObject);
                }
                else
                {
                    UObject.DestroyImmediate(this.gameObject);
                }

                Debug.LogWarningFormat("[MonoSingleton] <{0}>_instance doesn't match. ", typeof(T));
            }
            else if (_instance == null)
            {
                _instance = this.GetComponent<T>();
            }

            UObject.DontDestroyOnLoad(this.gameObject);
            this.Init();
        }

        protected virtual void OnDestroy()
        {
            if (_instance != null && _instance.gameObject == this.gameObject)
            {
                _instance = default(T);
            }
        }

        protected virtual void Init()
        {
        }

        public virtual void UnInit()
        {
        }

        #endregion

        #region [API]

        public static T GetInstance()
        {
            if (_instance == null && !_destroyed)
            {
                var tempNameofTemplate = typeof(T);
                _instance = (T)UObject.FindObjectOfType(tempNameofTemplate);
                if (_instance == null)
                {
                    var customAttributes = tempNameofTemplate.GetCustomAttributes(typeof(AutoSingletonAttribute), true);
                    if (customAttributes.Length > 0 && !((AutoSingletonAttribute)customAttributes[0]).AutoCreateAble)
                    {
                        return default;
                    }

                    var tempGObj = new GameObject(tempNameofTemplate.Name);
                    _instance = tempGObj.AddComponent<T>();
                }
            }

            return _instance;
        }

        public static void DestroyInstance()
        {
            if (_instance != null)
            {
                UObject.Destroy(_instance.gameObject);
            }

            _destroyed = true;
            _instance = null;
        }

        public static void ClearDestroy()
        {
            DestroyInstance();
            _destroyed = false;
        }

        public static bool HasInstance()
        {
            return _instance != null;
        }

        #endregion
    }
}