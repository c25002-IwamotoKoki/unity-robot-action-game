using UnityEngine;

namespace RobotAction.Gameplay.Enemy.Scriptables
{
    [CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/EnemyData")]
    public class EnemyData : ScriptableObject
    {
        [SerializeField] private string _name;
        [SerializeField] private float _maxHealth;
        [SerializeField] private float _baseAttackPower;
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _rotateSpeed;
        [SerializeField] private float _periodicTickInterval;
        [SerializeField] private Vector3 _healthBarOffset;

        public string Name => _name;
        public float MaxHealth => _maxHealth;
        public float BaseAttackPower => _baseAttackPower;
        public float MoveSpeed => _moveSpeed;
        public float RotateSpeed => _rotateSpeed;
        public float PeriodicTickInterval => _periodicTickInterval;
        public Vector3 HealthBarOffset => _healthBarOffset;
    }
}
