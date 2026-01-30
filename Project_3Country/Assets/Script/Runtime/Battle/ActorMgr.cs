using System.Collections.Generic;
using UnityEngine;

namespace FrameBattle.Battle
{
    public class ActorMgr : FrameBase
    {
        private Transform _parent;
        private List<Actor> _actors;
        public ActorMgr(Transform trans)
        {
            _parent = trans;
            _actors = new List<Actor>(3);
        }

        public void CreateActorByTeam(int count, List<Vector3> heroPosList)
        {
            for (int i = 0; i < count; i++)
            {
                var actorCls = new Actor();
                actorCls.Init(_parent, i, heroPosList[i]);
                _actors.Add(actorCls);
            }
        }
        
        public void StepFrame(int currentFrame)
        {
            if (_actors.Count <= 0)
                return;
                
            foreach (var actor in _actors)
            {
                actor.StepFrame(currentFrame);
            }
        }

        public void OnDestroy()
        {
            if (_actors.Count > 0)
            {
                foreach (var actor in _actors)
                {
                    actor.OnDestroy();
                }
            }
        }
    }
}