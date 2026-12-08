using RobotAction.Gameplay.Combat;
using RobotAction.Gameplay.Player;
using UnityEngine;
using System;
using RobotAction.Gameplay.Enemy.Scriptables;
using RobotAction.Gameplay.Sensors;

namespace RobotAction.Gameplay.Enemy
{
    public abstract class EnemyBase : MonoBehaviour, IDamageable,ITargetable
    {
        public event Action<EnemyBase> OnDied;

        public Transform TargetTransform => _thisTransform;
        public Vector3 HealthBarOffset => BaseData.HealthBarOffset;
        public float MaxHealth => BaseData.MaxHealth;
        public float CurrentHealth { get; private set; }

        protected abstract EnemyBaseData BaseData { get; }

        [SerializeField] private EnemySearchData _searchData;

        protected Blackboard _blackboard;

        private EnemyManager _ownerManager;
        private Transform _thisTransform;
        private StateMachine _stateMachine;
        private PatrolState _patrolState;
        private AttackState _attackState;
        private ChaseState _chaseState;
        private Collider[] _detectedColliders;
        private bool _isDead;

        public PatrolState PatrolState => _patrolState;
        public AttackState AttackState => _attackState;
        public ChaseState ChaseState => _chaseState;

        protected virtual void Awake()
        {
            CurrentHealth = BaseData.MaxHealth;
            _thisTransform = transform;

            _detectedColliders = new Collider[_searchData.MaxSearchCount];

            _blackboard = new Blackboard
            {
                PeriodicTickInterval = BaseData.PeriodicTickInterval,
            };

            _stateMachine = new StateMachine(this, _blackboard);
            _patrolState = new PatrolState(_stateMachine, this, _blackboard);
            _attackState = new AttackState(_stateMachine,this,_blackboard);
            _chaseState = new ChaseState(_stateMachine,this,_blackboard);

            _stateMachine.Initialize(_patrolState);
        }

        protected virtual void Update()
        {
            _stateMachine.Tick();
            _stateMachine.PeriodicTick(Time.deltaTime);
        }

        public virtual void GetDamage(float damage)
        {
            CurrentHealth -= damage;

            if(CurrentHealth <= 0 && !_isDead)
            {
                Died();
            }
        }

        protected virtual void Died()
        {
            if (_isDead) return;

            OnDied?.Invoke(this);
            _isDead = true;
            if (_ownerManager != null) _ownerManager.OnEnemyDied();
            gameObject.SetActive(false);
        }

        public void SearchNearlyTarget()
        {
            Vector3 sarchPosition = transform.position + _searchData.SearchPositionOffset;

            int detectedCount = Physics.OverlapSphereNonAlloc(sarchPosition,
                                                              _searchData.SearchRange,
                                                              _detectedColliders,
                                                              _searchData.SearchLayer);

            for (int i = 0; i < detectedCount; i++)
            {
                _detectedColliders[i].TryGetComponent(out PlayerController player);
                _blackboard.Target = player.transform;
            }
        }

        public abstract void Attack();

        public void RotateTowards(Vector3 direction)
        {
            if(direction == Vector3.zero)
            {
                return;
            }

            Quaternion lookRotate = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation,
                                                  lookRotate,
                                                  BaseData.RotateSpeed * Time.deltaTime);
        }

        public void Move(Vector3 direction)
        {
            transform.position += direction * BaseData.MoveSpeed * Time.deltaTime;
        }

        public void SetOwnerManager(EnemyManager ownerManager)
        {
            _ownerManager = ownerManager;
        }
    }
}
