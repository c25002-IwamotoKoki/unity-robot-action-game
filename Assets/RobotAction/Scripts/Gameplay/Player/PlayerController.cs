using RobotAction.Core;
using RobotAction.Gameplay.Combat;
using RobotAction.Gameplay.Energy;
using RobotAction.Gameplay.Parts.Weapons;
using RobotAction.Gameplay.Player.Mover;
using RobotAction.Gameplay.Player.Look;
using RobotAction.Gameplay.Sensors;
using System;
using UnityEngine;
using RobotAction.Gameplay.Player.Camera;
using RobotAction.Gameplay.Player.WeaponAim;
using RobotAction.Gameplay.Player.Model;
using RobotAction.Core.Player;

namespace RobotAction.Gameplay.Player
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerController : MonoBehaviour, IDamageable, IPlayerStatus
    {
        public event Action OnDied;
        public event Action OnHealthChanged;
        public event Action OnEnergyChanged
        {
            add => _energyCore.OnEnergyChanged += value;
            remove => _energyCore.OnEnergyChanged -= value;
        }

        [SerializeField] private PlayerMoverData _playerMoverData;
        [SerializeField] private EnergyCoreData _energyCoreData;
        [SerializeField] private AutoLockSensorData _autoLockSensorData;
        [SerializeField] private PlayerLookData _lookData;
        [SerializeField] private WeaponPartHandler _rightWeaponHandler;
        [SerializeField] private WeaponPartHandler _leftWeaponHandler;
        [SerializeField] private PlayerCameraFollowData _cameraFollowControllerData;
        [SerializeField] private PlayerWeaponAimControllerData _weaponAimControllerData;
        [SerializeField] private Transform _cameraFollowPoint;
        [SerializeField] private Transform _rightHandBone;
        [SerializeField] private Transform _leftHandBone;
        [SerializeField] private PlayerModelControllerData _modelControllerData;
        [SerializeField] private Transform _rightWingJoint;
        [SerializeField] private Transform _leftWingJoint;
        [SerializeField] private Transform _modelRoot;
        [SerializeField] private float _maxHealth;

        public float MaxHealth => _maxHealth;
        public float CurrentHealth { get; private set; }
        public float MaxEnergy => _energyCore.MaxEnergy;
        public float CurrentEnergy => _energyCore.CurrentEnergy;
        public WeaponPartHandler RightWeaponPartsHandler => _rightWeaponHandler;
        public WeaponPartHandler LeftWeaponPartsHandler => _leftWeaponHandler;
        public AutoLockSensor AutoLockSensor => _autoLockSensor;

        private PlayerInputReader _inputReader;
        private TargetBuffer _targetBuffer;
        private IPlayerMover _mover;
        private EnergyCore _energyCore;
        private AutoLockSensor _autoLockSensor;
        private PlayerLookController _lookController;
        private PlayerCameraFollowController _cameraFollowController;
        private PlayerWeaponAimController _weaponAimController;
        private PlayerModelController _modelController;
        private int _selectTargetNum;
        private bool _isRightAttacking;
        private bool _isLeftAttacking;
        private bool _isLockOn;

        private void Awake()
        {
            _inputReader = new PlayerInputReader();

            CurrentHealth = _maxHealth;

            _energyCore = new EnergyCore(_energyCoreData);

            TryGetComponent(out Rigidbody rigidbody);
            _mover = new PlayerMover(owner: transform, _playerMoverData, rigidbody, _energyCore);

            _targetBuffer = new TargetBuffer(_autoLockSensorData.MaxSearch);
            _autoLockSensor = new(transform, _autoLockSensorData, _targetBuffer);

            _lookController = new PlayerLookController(_lookData,owner:transform);

            _cameraFollowController = new PlayerCameraFollowController(_cameraFollowPoint,_cameraFollowControllerData);

            _weaponAimController = new PlayerWeaponAimController(
                _weaponAimControllerData,
                ownerRoot:transform.root,
                _rightHandBone,
                _leftHandBone
            );

            _modelController = new(_modelControllerData,_rightWingJoint,_leftWingJoint,_modelRoot);
        }

        private void OnEnable()
        {
            _inputReader.OnBoost += HandleBoost;
            _inputReader.OnHover += HandleHover;

            _inputReader.OnRightAttack += HandleRightAttack;
            _inputReader.OnLeftAttack += HandleLeftAttack;

            _inputReader.OnRightEquip += HandleRightEquip;
            _inputReader.OnRightUnequip += HandleRightUnequip;
            _inputReader.OnLeftEquip += HandleLeftEquip;
            _inputReader.OnLeftUnequip += HandleLeftUnequip;

            _inputReader.OnLockOn += HandleLockOn;

            _inputReader.OnSwitchFartherTarget += HandleSwitchRightTarget;
            _inputReader.OnSwitchCloserTarget += HandleSwitchLeftTarget;
        }

        private void FixedUpdate()
        {
            _mover?.OnFixedUpdate(Time.fixedDeltaTime);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;

            _autoLockSensor?.Tick(deltaTime, transform.position);
            _energyCore?.Tick(deltaTime);

            Vector2 rawInput = _inputReader.MoveDirection;
            Vector3 moveDirection = transform.forward * rawInput.y + transform.right * rawInput.x;

            _mover.SetMoveDirection(moveDirection);

            if (_isRightAttacking)
            {
                if (_targetBuffer.HasTarget && _isLockOn)
                {
                    var target = _targetBuffer.CurrentTarget;
                    _rightWeaponHandler.SetTarget(target.position);
                    _rightWeaponHandler.SetTarget(target);
                }

                _rightWeaponHandler.Attack();
            }

            if (_isLeftAttacking)
            {
                if (_targetBuffer.HasTarget && _isLockOn)
                {
                    var target = _targetBuffer.CurrentTarget;
                    _leftWeaponHandler.SetTarget(target.position);
                    _leftWeaponHandler.SetTarget(target);
                }

                _leftWeaponHandler.Attack();
            }          
        }

        private void LateUpdate()
        {
            Vector2 rawInput = _inputReader.MoveDirection;
            Vector2 lookInput = _inputReader.LookValue;
            float deltaTime = Time.deltaTime;
            bool isMouseLook = _inputReader.IsMouseLook;

            //プレイヤー基準の移動方向で傾けたいためrawInputをそのまま渡す
            _cameraFollowController.LateTick(deltaTime,rawInput,lookPitch:lookInput.y);

            _lookController.UpdateYawRotation(lookInput.x,deltaTime,isMouseLook);

            _weaponAimController.LateTick(lookInput.y,deltaTime,isMouseLook);

            //vectro2.yは正面、後ろに進んでいるとみなす
            _modelController.LateTick(moveDrirectionZ:rawInput.y,lookInput.y,deltaTime,isMouseLook);
        }

        private void OnDisable()
        {
            _inputReader.OnBoost -= HandleBoost;
            _inputReader.OnHover -= HandleHover;

            _inputReader.OnRightAttack -= HandleRightAttack;
            _inputReader.OnLeftAttack -= HandleLeftAttack;

            _inputReader.OnRightEquip -= HandleRightEquip;
            _inputReader.OnRightUnequip -= HandleRightUnequip;
            _inputReader.OnLeftEquip -= HandleLeftEquip;
            _inputReader.OnLeftUnequip -= HandleLeftUnequip;

            _inputReader.OnLockOn -= HandleLockOn;

            _inputReader.OnSwitchFartherTarget -= HandleSwitchRightTarget;
            _inputReader.OnSwitchCloserTarget -= HandleSwitchLeftTarget;
        }

        private void OnDestroy()
        {
            _inputReader.Dispose();
        }

        public void GetDamage(float damage)
        {
            CurrentHealth -= damage;

            OnHealthChanged?.Invoke();

            if(CurrentHealth <= 0)
            {
                OnDied?.Invoke();
            }
        }

        private void HandleBoost(bool isBoosting)
        {
            if (isBoosting)
            {
                _mover.BoostImpulse();
            }

            _mover.SetBoostState(isBoosting);
        }

        private void HandleRightAttack(bool isAttacking)
        {
            _isRightAttacking = isAttacking;
        }

        private void HandleLeftAttack(bool isAttacking)
        {
            _isLeftAttacking = isAttacking;
        }

        private void HandleHover(bool isHovering)
        {
            _mover.SetHoverState(isHovering);
        }

        private void HandleRightEquip()
        {
            _rightWeaponHandler.TryPickUpProximityWeapon();
        }

        private void HandleRightUnequip()
        {
            _rightWeaponHandler.Unequip();
        }

        private void HandleLeftEquip()
        {
            _leftWeaponHandler.TryPickUpProximityWeapon();
        }

        private void HandleLeftUnequip()
        {
            _leftWeaponHandler.Unequip();
        }

        private void HandleLockOn()
        {
            _isLockOn = !_isLockOn;
            _autoLockSensor.SetState(_isLockOn);

            if(!_isLockOn)
            {
                //現状プレイヤーの操作に上下を向く処理がないためLockOnが解除された場合x,z軸の角度を0に戻す
                transform.rotation = Quaternion.Euler(0,transform.localEulerAngles.y,0);
                _rightWeaponHandler.ResetTarget();
                _leftWeaponHandler.ResetTarget();
            }
        }

        private void HandleSwitchRightTarget()
        {
            if (_isLockOn && _targetBuffer.HasTarget)
            {
                _selectTargetNum++;
                _selectTargetNum = Mathf.Clamp(
                    _selectTargetNum,
                    0,
                    _targetBuffer.Count - 1
                );

                _targetBuffer.SetCurrentTargetByIndex(_selectTargetNum);
            }
        }

        private void HandleSwitchLeftTarget()
        {
            if (_isLockOn && _targetBuffer.HasTarget)
            {
                _selectTargetNum--;
                _selectTargetNum = Mathf.Clamp(
                    _selectTargetNum,
                    0,
                    _targetBuffer.Count - 1
                );

                _targetBuffer.SetCurrentTargetByIndex(_selectTargetNum);
            }
        }
    }
}
