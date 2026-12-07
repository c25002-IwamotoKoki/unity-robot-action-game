using UnityEngine;
using System.Collections.Generic;

namespace RobotAction.Gameplay.Sensors
{
    public class TargetBuffer
    {
        public Transform CurrentTarget { get; private set; }
        public ITargetable CurrentTargetable { get; private set; }


        private readonly List<ITargetable> _detectedTarget;
        private readonly HashSet<Transform> _targetSet;

        public int Count => _detectedTarget.Count;

        public bool HasTarget => _detectedTarget.Count > 0;

        public TargetBuffer(int capacity)
        {
            _detectedTarget = new(capacity);
            _targetSet = new(capacity);
        }

        public void UpdateTargets(IReadOnlyList<ITargetable> targets)
        {
            _detectedTarget.Clear();
            _targetSet.Clear();

            for(int i = 0; i < targets.Count; i++)
            {
                _detectedTarget.Add(targets[i]);
                _targetSet.Add(targets[i].TargetTransform);
            }       
        }

        public Transform GetByIndex(int index)
        {
            return _detectedTarget[index].TargetTransform;
        }

        public void SetCurrentTargetByIndex(int index)
        {
            CurrentTargetable = _detectedTarget[index];
            CurrentTarget = CurrentTargetable.TargetTransform;
        }

        public void ClearCurrentTarget()
        {
            CurrentTarget = null;
            CurrentTargetable = null;
        }

        public bool Contains(Transform target)
        {
            return _targetSet.Contains(target);
        }
    }
}
