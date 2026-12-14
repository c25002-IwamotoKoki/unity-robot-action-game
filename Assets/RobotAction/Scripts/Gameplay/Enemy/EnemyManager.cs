using RobotAction.Gameplay.Battle;
using UnityEngine;

namespace RobotAction.Gameplay.Enemy
{
    public class EnemyManager : MonoBehaviour
    {
        [SerializeField] private EnemyBase[] _enemies;

        private BattleFlowController _battleFlowController;
        private bool _isInitialized;
        private bool _isAllEnemyDeactivated;

        private void Awake()
        {
            foreach(var enemy in _enemies)
            {
                enemy.SetOwnerManager(this);
            }
        }

        private void OnDisable()
        {
            _battleFlowController.OnEnemyTargetCleared -= HandleEnemyTargetCleared;
        }

        public void Initialize(BattleFlowController controller)
        {
            if (_isInitialized) return;

            _battleFlowController = controller;
            _battleFlowController.OnEnemyTargetCleared += HandleEnemyTargetCleared;

            _isInitialized = true;
        }

        public void OnEnemyDied()
        {
            _battleFlowController.OnEnemyDiedProcess();
        }

        private void HandleEnemyTargetCleared()
        {
            if (_isAllEnemyDeactivated) return;

            foreach(var enemy in _enemies)
            {
                var enemyGameObject = enemy.gameObject;
                if (enemyGameObject.activeSelf) enemyGameObject.SetActive(false);
            }

            _isAllEnemyDeactivated = true;
        }


#if UNITY_EDITOR
        [ContextMenu("子のオブジェクトからEnemyBaseを継承した敵を一斉取得")]
        private void CollectEnemiesInChildren()
        {
            _enemies = GetComponentsInChildren<EnemyBase>();
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
