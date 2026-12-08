using RobotAction.Gameplay.Combat;
using RobotAction.Gameplay.Enemy.Scriptables;
using RobotAction.Gameplay.Parts.Weapons;
using RobotAction.Gameplay.Parts.Weapons.Scriptables;
using RobotAction.Gameplay.Player;
using UnityEngine;

namespace RobotAction.Gameplay.Enemy
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(Collider))]
    public class DefaultEnemy : EnemyBase
    {
        [SerializeField] private DefaultEnemyData _data;
        [SerializeField] private WeaponPartHandler _rightWeaponHandler;
        [SerializeField] private WeaponPartHandler _leftWeaponHandler;
        [SerializeField] private WeaponPartCatalog _weaponPartCatalog;

        protected override EnemyBaseData BaseData => _data;

        private Rigidbody _rigidbody;
        private Collider[] _hitColliders;
        private float _rushRateTimer;
        private bool _canRush;
        private bool _isWeaponAttack = true;
        private bool _isForceDetectedPlayer;

        protected override void Awake()
        {
            _hitColliders = new Collider[_data.MaxRashHitCount];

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

                if (_rushRateTimer >= _data.RushRate)
                {
                    _rushRateTimer = 0;
                    _canRush = true;
                }
            }

            base.Update();
        }

        public override void GetDamage(float damage)
        {
            base.GetDamage(damage);

            if (CurrentHealth <= 0) return;

            if (_isForceDetectedPlayer) return;
            _isForceDetectedPlayer = TryForceDetectPlayer();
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
            _rigidbody.AddForce(direction * _data.RushAttackSpeed, ForceMode.Impulse);

            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                _data.RushAttackRange,
                _hitColliders,
                _data.AttackTargetLayer
            );

            for(int i = 0; i < hitCount; i++)
            {
                if (_hitColliders[i].TryGetComponent(out IDamageable damageable))
                {
                    damageable.GetDamage(BaseData.BaseAttackPower);
                }
            }

            _canRush = false;
        }

        protected override void Died()
        {
            _rightWeaponHandler.Unequip();
            _leftWeaponHandler.Unequip();

            //武器を落としRushAttackに切り替えるため_rushAttackRangeを代入
            _blackboard.AttackRange = _data.RushAttackRange;
            _isWeaponAttack = false;

            base.Died();
        }

        /// <summary>
        /// ダメージを食らった際に何もせず攻撃を食らい続ける動作を防止するための強制発見処理
        /// </summary>
        private bool TryForceDetectPlayer()
        {
            //強制発見であるため半径調整のための変数は不要と判断し直接値を埋め込む
            int hitCount = Physics.OverlapSphereNonAlloc(
                transform.position,
                radius:1000f,
                _hitColliders,
                _data.AttackTargetLayer
            );

            if (hitCount <= 0) return false;

            for(int i = 0; i < hitCount; i++)
            {
                if (_hitColliders[i].TryGetComponent(out PlayerController player))
                {
                    _blackboard.Target = player.transform;
                    return true;
                }
            }

            return false;
        }
    }
}
