using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons.Guns
{
    [CreateAssetMenu(fileName = "KineticGunData", menuName = "Weapon/Gun/KineticGunData")]
    public class KineticGunData : GunData
    {
        [SerializeField] private float _fireRate;
        [SerializeField] private float _bulletLifeTime;
        [SerializeField] private float _bulletSpeed;
        [SerializeField] private float _bulletBaseAttackPower;
        [SerializeField] private float _bulletHitRadius = 0.5f;
        [SerializeField, Min(1)] private int _maxHitCount = 1;
        [SerializeField] private float _minMuzzleAngle;
        [SerializeField] private float _maxMuzzleAngle;
        [SerializeField] private LayerMask _obstacleLayer;

        public float FireRate => _fireRate;
        public float BulletLifeTime => _bulletLifeTime;
        public float BulletSpeed => _bulletSpeed;
        public float BulletBaseAttackPower => _bulletBaseAttackPower;
        public float BulletHitRadius => _bulletHitRadius;
        public int MaxHitCount => _maxHitCount;
        public float MinMuzzleAngle => _minMuzzleAngle;
        public float MaxMuzzleAngle => _maxMuzzleAngle;
        public LayerMask ObstacleLayer => _obstacleLayer;
    }
}
