using UnityEngine;

namespace RobotAction.Gameplay.Enemy.Scriptables
{
    [CreateAssetMenu(fileName = "DefaultEnemyData", menuName = "Enemy/DefaultData")]
    public class DefaultEnemyData : EnemyBaseData
    {
        [SerializeField] private float _rushAttackSpeed;
        [SerializeField] private float _rushAttackRange;
        [SerializeField] private int _maxRushHitCount;
        [SerializeField] private float _rushRate;
        [SerializeField] private LayerMask _attackTargetLayer;

        public float RushAttackSpeed => _rushAttackSpeed;
        public float RushAttackRange => _rushAttackRange;
        public int MaxRashHitCount => _maxRushHitCount;
        public float RushRate => _rushRate;
        public LayerMask AttackTargetLayer => _attackTargetLayer;
    }
}
