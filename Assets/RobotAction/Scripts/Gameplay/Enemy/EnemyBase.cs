using RobotAction.Gameplay.Combat;
using RobotAction.Gameplay.Player;
using RobotAction.Gameplay.ObjectPool;
using UnityEngine;
using UnityEngine.Pool;
using System;
using RobotAction.Gameplay.Enemy.Scriptables;
using RobotAction.Gameplay.Sensors;

namespace RobotAction.Gameplay.Enemy
{
    public abstract class EnemyBase : MonoBehaviour, IDamageable,IPoolable<EnemyBase>,ITargetable
    {
        public event Action<EnemyBase> OnDied;

        public Transform TargetTransform => _thisTransform;
        public Vector3 HealthBarOffset => _data.HealthBarOffset;
        public float MaxHealth => _data.MaxHealth;
        public float CurrentHealth { get; private set; }

        [SerializeField] protected EnemyData _data;

        [SerializeField] private EnemySearchData _searchData;

        protected Blackboard _blackboard;

        private Transform _thisTransform;
        private IObjectPool<EnemyBase> _ownerPool;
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
            CurrentHealth = _data.MaxHealth;
            _thisTransform = transform;

            _detectedColliders = new Collider[_searchData.MaxSearchCount];

            _blackboard = new Blackboard
            {
                PeriodicTickInterval = _data.PeriodicTickInterval,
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

        public void GetDamage(float damage)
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
            _ownerPool.Release(this);
            _isDead = true;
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

        public virtual void OnCreated(IObjectPool<EnemyBase> ownerPool)
        {
            _ownerPool = ownerPool;
        }

        public virtual void OnGet()
        {
            _isDead = false;
            CurrentHealth = _data.MaxHealth;
        }

        public virtual void OnReturn()
        {
            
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
                                                  _data.RotateSpeed * Time.deltaTime);
        }

        public void Move(Vector3 direction)
        {
            transform.position += direction * _data.MoveSpeed * Time.deltaTime;
        }
    }
}
