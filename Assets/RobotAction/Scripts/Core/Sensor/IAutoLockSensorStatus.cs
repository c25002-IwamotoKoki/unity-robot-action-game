using System;
using UnityEngine;

namespace RobotAction.Core.Sensor
{
    public interface IAutoLockSensorStatus
    {
        public Vector3 CurrentLockOnPosition { get; }
        public Vector3 TargetHealthBarOffset { get; }
        public float TargetNormalizedHealth { get; }
        public bool HasLockOnTarget { get; }
        public bool IsActive { get; }
    }
}
