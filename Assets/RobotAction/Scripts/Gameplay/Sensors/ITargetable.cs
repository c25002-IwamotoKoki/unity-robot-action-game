using UnityEngine;

namespace RobotAction.Gameplay.Sensors
{
    public interface ITargetable
    {
        public Transform TargetTransform { get; }

        public Vector3 HealthBarOffset { get; }

        public float MaxHealth { get; }
        public float CurrentHealth { get; }
    }
}
