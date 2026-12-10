using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons.Guns
{
    [CreateAssetMenu(fileName = "GunData", menuName = "Weapon/Gun/EnergyGunData")]
    public class EnergyGunData : GunData
    {
        [SerializeField] private float _fireRate;
        [SerializeField] private float _damage;
        [SerializeField] private float _maxRange;
        [SerializeField] private float _beamExtendSpeed;
        [SerializeField,Min(1)] private float _beamWidth = 1;
        [SerializeField,Min(1)] private int _maxHitCount;
        [SerializeField] private float _minMuzzleAngle;
        [SerializeField] private float _maxMuzzleAngle;
        [SerializeField] private LayerMask _obstacleLayer;

        public float FireRate => _fireRate;
        public float Damage => _damage;
        public float MaxRange => _maxRange;
        public float BeamExtendSpeed => _beamExtendSpeed;
        public float BeamWidth => _beamWidth;
        public int MaxHitCount => _maxHitCount;
        public float MinMuzzleAngle => _minMuzzleAngle;
        public float MaxMuzzleAngle => _maxMuzzleAngle;
        public LayerMask ObstacleLayer => _obstacleLayer;
    }
}
