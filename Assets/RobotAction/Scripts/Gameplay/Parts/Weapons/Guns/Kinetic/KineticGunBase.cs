using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons.Guns
{
    public abstract class KineticGunBase : GunBase
    {
        [SerializeField] private KineticGunData _data;
        [SerializeField] private Transform _muzzleTransform;
        [SerializeField] private GameObject _bulletPrefab;
        [SerializeField] private ParticleSystem _shotParticle;

        public override int MaxUseCount => _data.MaxAmmo;
        protected override float FireRate => _data.FireRate;

        private KineticBulletManager _bulletManager;

        protected override void OnAwake()
        {
            _bulletManager = new KineticBulletManager(_data, _bulletPrefab, _muzzleTransform, AttackTargetLayer);

            RemainingUseCount = _data.MaxAmmo;
            InvokeOnWeaponStatusChangedEvent();

            if (_shotParticle == null)
            {
                Debug.LogWarning("[KineticGunBase]: ShotParticle‚ª–¢İ’è‚Å‚·");
                return;
            }
        }

        protected override void Update()
        {
            base.Update();
            _bulletManager.Tick(Time.deltaTime);
        }

        public override void SetTarget(Vector3 position)
        {
            _muzzleTransform.LookAt(position, transform.parent.up);
            ClampMuzzleRotation();
        }

        public override void ResetTarget()
        {
            _muzzleTransform.rotation = transform.rotation;
        }

        public override void Fire()
        {
            if (_isFired || !CanFire) return;

            _bulletManager.Fire(Time.deltaTime);

            _isFired = true;
            RemainingUseCount--;
            InvokeOnWeaponStatusChangedEvent();
            PlayShotSE(_data.ShotSEId);

            if (_shotParticle == null) return;

            _shotParticle.Clear();
            _shotParticle.Stop();
            _shotParticle.Play();
        }

        public override void Equip(Transform owner)
        {
            AttackRange = CalculateAttackRange();
            base.Equip(owner);
        }

        public float CalculateAttackRange()
        {
            //…•½“ŠË‚Ì”ò‹——£ = ‰‘¬ * sqrt(2 * ‚‚³ / d—Í‰Á‘¬“x)
            float gravity = Mathf.Abs(Physics.gravity.y);
            float bulletFlightTime = Mathf.Sqrt(2 * _muzzleTransform.position.y / gravity) * _data.BulletLifeTime;
            return _data.BulletSpeed * bulletFlightTime;
        }

        public override void SetAttackTargetLayer(LayerMask targetLayer)
        {
            base.SetAttackTargetLayer(targetLayer);
            _bulletManager.SetAttackTargetLayer(targetLayer);
        }

        private void ClampMuzzleRotation()
        {
            Vector3 angle = _muzzleTransform.localEulerAngles;
            float minAngle = _data.MinMuzzleAngle;
            float maxAngle = _data.MaxMuzzleAngle;

            angle.x = NormalizeAngle(angle.x);
            angle.y = NormalizeAngle(angle.y);
            angle.z = NormalizeAngle(angle.z);

            angle.x = Mathf.Clamp(angle.x,minAngle,maxAngle);
            angle.y = Mathf.Clamp(angle.y, minAngle, maxAngle);
            angle.z = Mathf.Clamp(angle.z, minAngle, maxAngle);

            _muzzleTransform.localEulerAngles = angle;
        }

        private float NormalizeAngle(float angle)
        {
            if (angle > 180f) angle -= 360f;
            return angle;
        }
    }
}
