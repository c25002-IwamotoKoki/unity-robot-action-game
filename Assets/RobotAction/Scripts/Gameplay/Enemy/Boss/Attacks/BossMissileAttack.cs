using Cysharp.Threading.Tasks;
using RobotAction.Gameplay.ObjectPool;
using RobotAction.Gameplay.Parts.Weapons.Missiles;
using System;
using System.Threading;
using UnityEngine;

namespace RobotAction.Gameplay.Enemy.Boss.Attacks
{
    public class BossMissileAttack : BossAttackBase
    {
        //ミサイルは曲がり、有効射程距離が理論値より下がるためAttackRange指定の際にこの変数を使う
        private const float EffectiveAttackRangeRatio = 0.8f;

        private readonly CancellationTokenSource _cancelTokenSource = new();

        [SerializeField] private BossMissileAttackData _data;
        [SerializeField] private Transform[] _launchPoints;

        private StackPool<MissileBullet> _bulletPool;
        private float _attackRange;
        private int _attackGeneration;
        private bool _isAttacked;

        public override float AttackRange => _attackRange;

        private void Awake()
        {
            var launcherData = _data.LauncherData;

            float straightTime = launcherData.BulletToHomingDelay;
            float homingTime = launcherData.BulletLifeTime - launcherData.BulletToHomingDelay;
            float straightMoveDistance = straightTime * launcherData.BulletFlightSpeed;
            float homingMoveDistance = homingTime * launcherData.BulletOnHomingSpeed;
            //ホーミング前後の移動距離を足してAttackRangeを算出
            //カーブを考慮して理論値より小さめにAttackRangeを設定
            _attackRange = (straightMoveDistance + homingMoveDistance) * EffectiveAttackRangeRatio;

            _bulletPool = new StackPool<MissileBullet>(
                launcherData.BulletPrefab,
                _data.BulletCountPerAttack,
                autoSetActive: false,
                (item,pool) => item.Initialize(pool,launcherData)
            );
        }

        private void OnDestroy()
        {
           _cancelTokenSource.Cancel();
           _cancelTokenSource.Dispose();
        }

        public override void Execute()
        {
            if (_isAttacked) return;

            LaunchSalvoAsync(_attackGeneration).Forget();

            _isAttacked = true;
        }

        private async UniTaskVoid LaunchSalvoAsync(int generation)
        {
            var cancelToken = _cancelTokenSource.Token;

            for(int i = 0; i < _data.BulletCountPerAttack; i++)
            {
                LaunchOnPointByIndex(i);

                await UniTask.Delay(TimeSpan.FromSeconds(_data.StaggerInterval),cancellationToken: cancelToken);
                if (generation != _attackGeneration || !isActiveAndEnabled)
                {
                    AttackEnd();
                    return;
                }
            }

            AttackEnd();
        }

        private void LaunchOnPointByIndex(int index)
        {
            if (!_bulletPool.CanRent) return;

            int loopIndex = (index + _launchPoints.Length) % _launchPoints.Length;

            var bullet = _bulletPool.Rent();

            var point = _launchPoints[loopIndex];
            bullet.SetAttackTargetLayer(_data.AttackTargetLayer);
            bullet.transform.SetPositionAndRotation(point.position,point.rotation);
            bullet.Fire(_player);
        }

        private void AttackEnd()
        {
            _isAttacked = false;
            _attackGeneration++;
        }
    }
}
