using System.Collections;
using System.Collections.Generic;
using ZFrameWork.Init;
using UnityEngine;

public class GameLaunch : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
#if UNITY_EDITOR
        GameIniter.Instance.DoInit();
#endif
    }
}
