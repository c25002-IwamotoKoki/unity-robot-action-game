using RobotAction.Core.Scene;
using RobotAction.Gameplay.Player;
using RobotAction.UI.Player;
using RobotAction.UI.Game;
using RobotAction.UI.Sensor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using RobotAction.Gameplay.Battle;
using RobotAction.Gameplay.Enemy.Boss;
using RobotAction.Infrastructure;
using RobotAction.Gameplay.Enemy;

namespace RobotAction.Root.Battle
{
    public sealed class BattleEntryPoint : MonoBehaviour
    {
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerStatusHudView _playerStatusHudView;
        [SerializeField] private GameHudView _gameHudView;
        [SerializeField] private ReticleHudView _reticleHudView;
        [SerializeField] private BossController _bossController;
        [SerializeField] private InputActionReference _submitAction;
        [SerializeField] private AudioManager _audioManager;
        [SerializeField] private EnemyManager _enemyManager;
        [SerializeField] private int _requiredKillCount;
        [SerializeField] private int _frameRate = 60;

        private PlayerStatusHudPresenter _playerStatusHudPresenter;
        private BattleFlowController _batteFlowController;
        private bool _isPlayerDeathProcessed;
        private bool _isGameClearProcessed;

        private void Awake()
        {
            Application.targetFrameRate = _frameRate;
        }

        private void Start()
        {
            _playerStatusHudPresenter = new PlayerStatusHudPresenter(
                _playerStatusHudView,
                _player,
                _player.RightWeaponPartsHandler,
                _player.LeftWeaponPartsHandler
            );

            _player.RightWeaponPartsHandler.SetAudioService( _audioManager );
            _player.LeftWeaponPartsHandler.SetAudioService(_audioManager );

            _batteFlowController = new BattleFlowController(
                playerStatus: _player,
                _bossController,
                _requiredKillCount
            );

            _batteFlowController.OnEnemyDied += HandleDiedEnemy;
            _batteFlowController.OnPlayerDied += HandlePlayerDied;
            _batteFlowController.OnBossDied += GameClearProcess;

            _reticleHudView.Initialized(_player.AutoLockSensor,_player.RightWeaponPartsHandler,_player.LeftWeaponPartsHandler);
            _gameHudView.SetKiilCount(_requiredKillCount,_batteFlowController.CurrentDiedEnemyCount);

            _enemyManager.Initialize(_batteFlowController);
        }

        private void OnDisable()
        {
            if(_batteFlowController != null)
            {
                _batteFlowController.OnEnemyDied -= HandleDiedEnemy;
                _batteFlowController.OnPlayerDied -= HandlePlayerDied;
                _batteFlowController.OnBossDied -= GameClearProcess;
                _batteFlowController.Dispose();
            }

            _submitAction.action.started -= HandleRetryAction;
            _submitAction.action.started -= HandleToTitleAction;
            _submitAction.action.Disable();

            _playerStatusHudPresenter.Dispose();
        }

        private void HandleDiedEnemy()
        {
            _gameHudView.SetKiilCount(_requiredKillCount,_batteFlowController.CurrentDiedEnemyCount);
        }

        private void HandlePlayerDied()
        {
            //二重に呼ばれることによるEventの二重購読を防ぐため
            if (_isPlayerDeathProcessed || _isGameClearProcessed) return;

            _gameHudView.SetDefeatDisplay();

            _submitAction.action.Enable();
            _submitAction.action.started += HandleRetryAction;
            _isPlayerDeathProcessed = true;

            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void OnRetryButtonClicked()
        {
            ExecuteRetry();
        }

        private void HandleRetryAction(InputAction.CallbackContext context)
        {
            ExecuteRetry();
        }

        private void ExecuteRetry()
        {
            Time.timeScale = 1f;

            SceneManager.LoadScene(SceneNames.Battle);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private void GameClearProcess()
        {
            //二重に呼ばれることによるEventの二重購読を防ぐため
            if (_isGameClearProcessed || _isPlayerDeathProcessed) return;

            _submitAction.action.Enable();
            _submitAction.action.started += HandleToTitleAction;
            _isGameClearProcessed = true;

            _gameHudView.SetGameClearText();

            Time.timeScale = 0;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void OnToTitleButtonClicked()
        {
            ExecuteLoadTitle();
        }

        private void HandleToTitleAction(InputAction.CallbackContext context)
        {
            ExecuteLoadTitle();
        }

        private void ExecuteLoadTitle()
        {
            Time.timeScale = 1f;
            //タイトルシーンでもカーソルを使うため
            //Cursor.LockStateはNoneでCurSor.visibleはtrueのまま
            SceneManager.LoadScene(SceneNames.Title);
        }    
    }
}
