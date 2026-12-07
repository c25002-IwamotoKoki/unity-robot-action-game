using RobotAction.Core.Sensor;
using RobotAction.Gameplay.Enemy;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RobotAction.Gameplay.Sensors
{
    public class AutoLockSensor : IAutoLockSensorStatus
    {
        public Vector3 CurrentLockOnPosition => 
            _targetBuffer.HasTarget 
            ? _targetBuffer.CurrentTarget.position
            : Vector3.zero;

        public Vector3 TargetHealthBarOffset => 
            _targetBuffer.HasTarget
            ? _targetBuffer.CurrentTargetable.HealthBarOffset
            : Vector3.zero;

        public float TargetNormalizedHealth
        {
            get
            {
                //fillAmountで使える値を返すためのゲッター
                var target = _targetBuffer.CurrentTargetable;
                if (target == null || target.MaxHealth <= 0f) return 0f;
                return Mathf.Clamp01(target.CurrentHealth / target.MaxHealth);
            }
        }

        public bool HasLockOnTarget => _targetBuffer.CurrentTarget != null;
        public bool IsActive { get; private set; }

        private readonly Transform _owner;
        private readonly AutoLockSensorData _data;
        private readonly TargetBuffer _targetBuffer;
        private readonly Collider[] _detectedColliders;
        private readonly List<ITargetable> _detectedTargets;

        private float _searchCoolTimer;

        public AutoLockSensor(Transform owner, AutoLockSensorData data, TargetBuffer buffer)
        {
            _owner = owner;
            _data = data;
            _targetBuffer = buffer;
            _detectedColliders = new Collider[_data.MaxSearch];
            _detectedTargets = new List<ITargetable>(_data.MaxSearch);
        }

        public void Tick(float deltaTime, Vector3 searchOrigin)
        {
            if (!IsActive) return;

            _searchCoolTimer += deltaTime;

            if (_searchCoolTimer >= _data.SearchCoolTime)
            {
                _searchCoolTimer = 0;
                ExecuteSearch(searchOrigin);
            }

            Transform currentTarget = _targetBuffer.CurrentTarget;

            //現在のターゲットがいないもしくは範囲外のターゲットを検知したままになっているなら
            //最も近い敵を自動でロックオンする
            if (currentTarget == null || !_targetBuffer.Contains(currentTarget))
            {
                if(_targetBuffer.HasTarget)
                {
                    _targetBuffer.SetCurrentTargetByIndex(0);
                }
                else
                {
                    _targetBuffer.ClearCurrentTarget();
                    //念のため0除算防止でMaxに1fを代入
                }
            }
        }

        public void SetState(bool isActive)
        {
            IsActive = isActive;
        }

        private void ExecuteSearch(Vector3 searchOrigin)
        {
            _detectedTargets.Clear();

            searchOrigin += _owner.forward * _data.SearchOffset;

            int searchCount = Physics.OverlapSphereNonAlloc(
                searchOrigin,
                _data.SearchRange,
                _detectedColliders,
                _data.SearchLayer
            );

            for (int i = 0; i < searchCount; i++)
            {
                Vector3 targetPosition = _detectedColliders[i].transform.position;

                //Targetとの間に壁があったら検知しないための処理
                if (Physics.Linecast(_owner.position, targetPosition, _data.ObstacleLayer))
                {
                    continue;
                }

                if (_detectedColliders[i].TryGetComponent(out ITargetable Target))
                {
                    _detectedTargets.Add(Target);
                }
            }

            SortDetectedTargetsByProximity();

            _targetBuffer?.UpdateTargets(_detectedTargets);
        }

        private void SortDetectedTargetsByProximity()
        {
            for (int i = 0; i < _detectedTargets.Count - 1; i++)
            {
                for (int j = i + 1; j < _detectedTargets.Count; j++)
                {
                    float sqrDistanceI = (_detectedTargets[i].TargetTransform.position - _owner.position).sqrMagnitude;
                    float sqrDistanceJ = (_detectedTargets[j].TargetTransform.position - _owner.position).sqrMagnitude;

                    //後ろ側の敵jが前側の敵iよりも近い位置にいるならスワップ
                    if (sqrDistanceJ < sqrDistanceI)
                    {
                        var temp = _detectedTargets[i];
                        _detectedTargets[i] = _detectedTargets[j];
                        _detectedTargets[j] = temp;
                    }
                }
            }
        }
    }
}
