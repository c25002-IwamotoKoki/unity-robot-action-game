using RobotAction.Gameplay.Combat;
using RobotAction.Gameplay.Parts;
using RobotAction.Gameplay.Parts.Weapons;
using RobotAction.Gameplay.Parts.Weapons.Scriptables;
using UnityEngine;

namespace RobotAction.Gameplay.Enemy
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class DefaultEnemy : EnemyBase
    {
        [SerializeField] private WeaponPartHandler _rightWeaponHandler;
        [SerializeField] private WeaponPartHandler _leftWeaponHandler;
        [SerializeField] private WeaponPartCatalog _weaponPartCatalog;
        [SerializeField] private float _rushAttackSpeed;
        [SerializeField] private float _rushAttackRange;
        [SerializeField] private int _maxRushHitCount;
        [SerializeField] private float _rushRate;
        [SerializeField] private LayerMask _rushHitLayer;

        private Rigidbody _rigidbody;
        private Collider[] _hitColliders;
        private float _rushRateTimer;
        private bool _canRush;
        private bool _isWeaponAttack = true;

        protected override void Awake()
        {
            _hitColliders = new Collider[_maxRushHitCount];

            TryGetComponent(out _rigidbody);
            base.Awake();
        }

        private void Start()
        {
            EquipRandomCatalogWeapon(_rightWeaponHandler);
            EquipRandomCatalogWeapon(_leftWeaponHandler);

            float rightAttackRange = _rightWeaponHandler.AttackRange;
            float leftAttackRange = _leftWeaponHandler.AttackRange;

            //どちらの武器でも攻撃できる状況をつくるため攻撃範囲が小さいほうをセットする
            if(rightAttackRange <= leftAttackRange)
            {
                _blackboard.AttackRange = rightAttackRange;
            }
            else
            {
                _blackboard.AttackRange = leftAttackRange;
            }
        }

        protected override void Update()
        {
            if (!_canRush)
            {
                _rushRateTimer += Time.deltaTime;

                if (_rushRateTimer >= _rushRate)
                {
                    _rushRateTimer = 0;
                    _canRush = true;
                }
            }

            base.Update();
        }

        /// <summary>
        /// カタログ内のランダムな武器を生成して装備します
        /// </summary>
        private void EquipRandomCatalogWeapon(WeaponPartHandler handler)
        {
            int randomIndex = Random.Range(0, _weaponPartCatalog.Count());
            WeaponPartData data = _weaponPartCatalog.GetByIndex(randomIndex);

            WeaponPartBase weapon = Instantiate(data.PartPrefab);
            handler.Equip(weapon);
        }


        public override void Attack()
        {
            //Targetがいるかどうかは呼ぶ側が確認しているためここではnullチェックを行わない
            if (_isWeaponAttack)
            {
                _rightWeaponHandler.SetTarget(_blackboard.Target.position);
                _leftWeaponHandler.SetTarget(_blackboard.Target.position);

                _rightWeaponHandler.SetTarget(_blackboard.Target);
                _leftWeaponHandler.SetTarget(_blackboard.Target);

                _rightWeaponHandler.Attack();
                _leftWeaponHandler.Attack();

                if(_rightWeaponHandler.RemainingUseCount <= 0 && _leftWeaponHandler.RemainingUseCount <= 0)
                {
                    _rightWeaponHandler.Unequip();
                    _leftWeaponHandler.Unequip();
                    _isWeaponAttack = false;
                }
            }
            else
            {
                RushAttack();
            }
        }

        private void RushAttack()
        {
            if (!_canRush) return;

            Vector3 direction = (_blackboard.Target.position - transform.position).normalized;
            _rigidbody.AddForce(direction * _rushAttackSpeed, ForceMode.Impulse);

            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                _rushAttackRange,
                _hitColliders,
                _rushHitLayer
            );

            for(int i = 0; i < hitCount; i++)
            {
                if (_hitColliders[i].TryGetComponent(out IDamageable damageable))
                {
                    damageable.GetDamage(_data.BaseAttackPower);
                }
            }

            _canRush = false;
        }

        protected override void Died()
        {
            _rightWeaponHandler.Unequip();
            _leftWeaponHandler.Unequip();

            //武器を落としRushAttackに切り替えるため_rushAttackRangeを代入
            _blackboard.AttackRange = _rushAttackRange;
            _isWeaponAttack = false;

            base.Died();
        }
    }
}
