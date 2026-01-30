using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

namespace FrameBattle.Battle
{
    public class BattleStart : MonoBehaviour
    {
        private float _frame;
        
        private float _deltaTime;
        private float _compareTime;
        private int _curFrame;
        private int _maxFrame;
        
        private List<BattleAction> _runningActions;
        private ActorMgr _actorMgr;
        private List<Vector3> attackPosList;
        private List<Vector3> defendPosList;
        
        private TMP_Text _frameText;
        
        // private 
        void Start()
        {
            _frame = 30f;
            _deltaTime = 0f;
            _compareTime = 1.0f / _frame;
            _curFrame = 0;
            _maxFrame = 300;
            // 运行事件
            _runningActions = new List<BattleAction>();
            attackPosList = new List<Vector3>()
            {
                new Vector3(16, 0, 88),
                new Vector3(15, 0, 96),
                new Vector3(15, 0, 105)
                
            };
            defendPosList = new List<Vector3>()
            {
                new Vector3(-4, 0, 89),
                new Vector3(-3, 0, 100),
                new Vector3(-3, 0, 109)
            };
            _frameText = GameObject.Find("Canvas/text_frame").GetComponent<TMP_Text>();
            if (_frameText)
            {
                _frameText.text = "Frame: 0";
            }
            // 应该是个单例存在
            _actorMgr = new ActorMgr(transform);
            PrepareBattle();
        }

        private void PrepareBattle()
        {
            _actorMgr.CreateActorByTeam(3, attackPosList);
            _actorMgr.CreateActorByTeam(3, defendPosList);
        }

        public void ResetGame()
        {
            _deltaTime = 0f;
            _curFrame = 0;
        }

        void Update()
        {
            if (checkBattleFinish())
            {
                // 执行战斗结束逻辑
                return;
            }

            var dt = Time.deltaTime;;
            _deltaTime += dt; // 增量时间

            if (_deltaTime >= _compareTime)
            {
                _deltaTime -= _compareTime;
                _curFrame++;
                // Debug.Log("[lzj.battle] curFrame: " + _curFrame+", frameCount:"+ Time.frameCount);
                /*
                 * TOOD.lzj
                 * 1. 随机种子引入
                 * 2. 传递给 FrameEvent && Actor & Buff & ...
                 * 3. 逐帧演绎事件
                 */

                _actorMgr.StepFrame(_curFrame);
                Tick(dt);
                
                if (_frameText)
                {
                    _frameText.text = $"Frame: {_curFrame}";
                }
            }
        }

        private void Tick(float dt)
        {
            foreach (var action in _runningActions)
            {
                action.updateTick(this, dt);
            }
        }

        private bool checkBattleFinish()
        {
            if (_curFrame >= _maxFrame)
            {
                return true;
            }

            return false;
        }

        private void OnDestroy()
        {
            _actorMgr?.OnDestroy();
        }
    }
}