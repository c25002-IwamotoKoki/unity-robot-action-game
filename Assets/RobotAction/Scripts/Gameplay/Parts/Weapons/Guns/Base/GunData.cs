using UnityEngine;

namespace RobotAction.Gameplay.Parts.Weapons.Guns
{
    public abstract class GunData : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField,Min(1)] private int _maxUseCount = 1;
        [SerializeField] private AudioClip _shotSE;
        [SerializeField] private float _minMuzzleAngle;
        [SerializeField] private float _maxMuzzleAngle;
        [SerializeField] private float _fireRate;

        public string Name => _name;
        public int MaxAmmo => _maxUseCount;
        public string ShotSEId => _shotSE.name;
        public float MinMuzzleAngle => _minMuzzleAngle;
        public float MaxMuzzleAngle => _maxMuzzleAngle;
        public float FireRate => _fireRate;
    }
}
