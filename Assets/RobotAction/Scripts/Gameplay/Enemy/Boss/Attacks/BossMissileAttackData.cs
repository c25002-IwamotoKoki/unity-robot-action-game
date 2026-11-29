using RobotAction.Gameplay.Parts.Weapons.Missiles;
using UnityEngine;

namespace RobotAction.Gameplay.Enemy.Boss.Attacks
{
    [CreateAssetMenu(fileName = "BossMissileAttackData", menuName = "Scriptable Objects/BossMissileAttackData")]
    public class BossMissileAttackData : ScriptableObject
    {
        [SerializeField] private MissileLauncherData _launcherData;
        [SerializeField] private float _staggerInterval;
        [SerializeField] private int _bulletCountPerAttack;
        [SerializeField] private LayerMask _attackTargetLayer;

        public MissileLauncherData LauncherData => _launcherData;
        public float StaggerInterval => _staggerInterval;
        public int BulletCountPerAttack => _bulletCountPerAttack;
        public LayerMask AttackTargetLayer => _attackTargetLayer;
    }
}
