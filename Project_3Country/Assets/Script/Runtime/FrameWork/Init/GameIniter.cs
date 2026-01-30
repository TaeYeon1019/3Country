using FrameBattle.Battle;
using UnityEngine;
using ZFrameWork.Core;

namespace ZFrameWork.Init
{
    public class GameIniter : MonoSingleton<GameIniter>
    {
        public void DoInit()
        {
            Application.targetFrameRate = 30;
            Battle battleCls = new Battle();
            battleCls.OnStart();
            Debug.Log("GameIniter doing init-----------"+Application.targetFrameRate);
        }
    }
}