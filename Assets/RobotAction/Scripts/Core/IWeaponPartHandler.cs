using System;
using UnityEngine;

namespace RobotAction.Core
{
    public interface IWeaponPartHandler
    {
        public int MaxUseCount { get; }
        public int RemainingUseCount { get; }
        public float AttackRange { get; }
        public float AttackAngleCos { get; }
        public Vector3 AttackPointPosition { get; }
        public Vector3 AttackPointForward { get; }

        public event Action OnWeaponStatusChanged;

        public event Action OnUnequipWeapon;
    }
}
