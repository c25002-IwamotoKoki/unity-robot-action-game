using UnityEngine;

namespace RobotAction.Gameplay.Enemy.Boss.Attacks
{
    [CreateAssetMenu(fileName = "BossPickupGunAttackData", menuName = "Boss/PickupGunAttackData")]
    public class BossPickupGunAttackData : ScriptableObject
    {
        [Header("e‚ª“®“I‚É•Ï‚í‚é‚½‚ßƒCƒ“ƒXƒyƒNƒ^[ã‚Å‚ ‚ç‚©‚¶‚ßUŒ‚”ÍˆÍ‚ğİ’è")]
        [SerializeField] private float _attackRange;
        [SerializeField] private float _pickupRange;
        [Header("“Áê‚È‹““®‚ğ‚³‚¹‚é—\’è‚ª‚È‚¢")]
        [SerializeField, Min(1)] private int _maxSearchCount = 1;
        [SerializeField] private LayerMask _searchLayer;
        [SerializeField] private LayerMask _attackTargetLayer;

        public float AttackRange => _attackRange;
        public float PickupRange => _pickupRange;
        public int MaxSearchCount => _maxSearchCount;
        public LayerMask SearchLayer => _searchLayer;
        public LayerMask AttackTargetLayer => _attackTargetLayer;
    }
}
