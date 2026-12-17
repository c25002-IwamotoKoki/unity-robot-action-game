using System;
using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons.Guns
{
    public abstract class GunBase : WeaponPartBase
    {
        [SerializeField] protected Transform _muzzlePoint;

        public override float AttackAngleCos => _attackAngleCos;
        protected override Transform AttackPoint => _muzzlePoint;
        protected abstract GunData BaseData { get; }
        protected float FireRate => BaseData.FireRate;
        protected bool CanFire => RemainingUseCount > 0;
        protected bool _isFired;

        private float _fireRateTimer;
        private float _attackAngleCos;

        protected override void Awake()
        {
            base.Awake();

            //¶‰E‘ÎÌˆÈŠO‚É‚·‚é—\’è‚Í‚È‚¢‚½‚ßMinMax‚Ì‚Ç‚¿‚ç‚©‚ğ—p‚¢‚ÄCos‚É•ÏŠ·‚·‚é
            float attackAngle = Mathf.Abs(BaseData.MaxMuzzleAngle);
            _attackAngleCos = Mathf.Cos(attackAngle * Mathf.Deg2Rad);
        }

        protected virtual void Update()
        {
            if (_isFired)
            {
                _fireRateTimer += Time.deltaTime;

                if (_fireRateTimer >= FireRate)
                {
                    _isFired = false;
                    _fireRateTimer = 0;
                }
            }
        }

        public override void Attack() => Fire();

        public abstract void Fire();

        public override void SetTarget(Vector3 position)
        {
            _muzzlePoint.LookAt(position, transform.parent.up);
            ClampMuzzleRotation();
        }

        public override void ResetTarget()
        {
            _muzzlePoint.rotation = transform.rotation;
        }

        private void ClampMuzzleRotation()
        {
            Vector3 angle = _muzzlePoint.localEulerAngles;
            float minAngle = BaseData.MinMuzzleAngle;
            float maxAngle = BaseData.MaxMuzzleAngle;

            angle.x = NormalizeAngle(angle.x);
            angle.y = NormalizeAngle(angle.y);
            angle.z = NormalizeAngle(angle.z);

            angle.x = Mathf.Clamp(angle.x, minAngle, maxAngle);
            angle.y = Mathf.Clamp(angle.y, minAngle, maxAngle);
            angle.z = Mathf.Clamp(angle.z, minAngle, maxAngle);

            _muzzlePoint.localEulerAngles = angle;
        }
        private float NormalizeAngle(float angle)
        {
            if (angle > 180f) angle -= 360f;
            return angle;
        }
    }
}
