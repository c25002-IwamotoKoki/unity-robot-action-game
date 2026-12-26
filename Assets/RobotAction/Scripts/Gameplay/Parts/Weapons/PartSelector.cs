using RobotAction.Core.RobotAssembly;
using RobotAction.Gameplay.Parts.Weapons.Scriptables;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RobotAction.Gameplay.Parts.Weapons
{
    public class PartSelector : MonoBehaviour
    {
        public event Action<IWeaponPartData> OnSelected;
        public event Action<RobotPartSlot> OnSlotChanged;
        public event Action OnSubmitted;
        public event Action OnCanceled;
        public event Action<string,RobotPartSlot> OnSubmittedId;

        [SerializeField] private WeaponPartCatalog _weaponCatalog;
        [SerializeField] private InputActionReference _toggleSlotAction;
        [SerializeField] private InputActionReference _submitWeaponAction;
        [SerializeField] private InputActionReference _switchNextAction;
        [SerializeField] private InputActionReference _switchPreviousAction;
        [SerializeField] private InputActionReference _cancelAction;

        private RobotPartSlot _currentSlot;
        private int _currentRightSelectIndex;
        private int _currentLeftSelectIndex;
        private bool _isRightSubmitted;
        private bool _isLeftSubmitted;

        public void Awake()
        {
            _weaponCatalog.SetupDictionary();
        }

        private void Start()
        {
            SelectCurrentSlotNext();
            ToggleSlot();
            SelectCurrentSlotNext();
            ToggleSlot();
        }

        private void OnEnable()
        {
            EnableAction(_submitWeaponAction, HandleSubmit);
            EnableAction(_toggleSlotAction, HandleToggle);
            EnableAction(_switchNextAction, HandleSwitchNext);
            EnableAction(_switchPreviousAction, HandleSwitchPrevious);
            EnableAction(_cancelAction, HandleCancel);
        }

        private void OnDisable()
        {
            DisableAction(_submitWeaponAction, HandleSubmit);
            DisableAction(_toggleSlotAction, HandleToggle);
            DisableAction(_switchNextAction, HandleSwitchNext);
            DisableAction(_switchPreviousAction, HandleSwitchPrevious);
            DisableAction(_cancelAction,HandleCancel);
        }

        private void HandleSubmit(InputAction.CallbackContext context)
        {
            SubmitCurrentSlot();
        }

        private void SubmitCurrentSlot()
        {
            string id;

            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    id = _weaponCatalog.GetIdByIndex(_currentRightSelectIndex);
                    _isRightSubmitted = true;
                    break;

                case RobotPartSlot.LeftWeapon:
                    id = _weaponCatalog.GetIdByIndex(_currentLeftSelectIndex);
                    _isLeftSubmitted = true;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(_currentSlot), _currentSlot, "ñ¢íËã`ÇÃílÇ™ì¸ÇËÇ‹ÇµÇΩ");

            }

            OnSubmittedId?.Invoke(id,_currentSlot);
            OnSubmitted?.Invoke();
        }

        private bool IsCurrentSlotSubmitted()
        {
            return _currentSlot switch
            {
                RobotPartSlot.RightWeapon => _isRightSubmitted,
                RobotPartSlot.LeftWeapon => _isLeftSubmitted,
                _ => throw new ArgumentOutOfRangeException(nameof(_currentSlot), _currentSlot, null),
            };
        }

        private void HandleCancel(InputAction.CallbackContext context)
        {
            CancelCurrentSlot();
        }

        private void CancelCurrentSlot()
        {
            if (!IsCurrentSlotSubmitted())
            {
                return;
            }

            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    _isRightSubmitted = false;
                    break;

                    case RobotPartSlot.LeftWeapon:
                    _isLeftSubmitted = false;
                    break;
            }

            OnCanceled?.Invoke();
        }

        private void HandleToggle(InputAction.CallbackContext context)
        {
            ToggleSlot();
        }

        private void ToggleSlot()
        {
            _currentSlot = (_currentSlot == RobotPartSlot.RightWeapon)
                 ? RobotPartSlot.LeftWeapon
                 : RobotPartSlot.RightWeapon;

            OnSlotChanged?.Invoke(_currentSlot);
        }

        private void SelectCurrentSlotNext()
        {
            if (IsCurrentSlotSubmitted())
            {
                return;
            }

            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    _currentRightSelectIndex++;
                    _currentRightSelectIndex %= _weaponCatalog.Count();
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_currentRightSelectIndex));
                    break;

                case RobotPartSlot.LeftWeapon:
                    _currentLeftSelectIndex++;
                    _currentLeftSelectIndex %= _weaponCatalog.Count();
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_currentLeftSelectIndex));
                    break;
            }
        }

        private void SelectCurrentSlotPrevious()
        {
            if (IsCurrentSlotSubmitted())
            {
                return;
            }

            //èzä¬éÆ
            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    _currentRightSelectIndex--;
                    _currentRightSelectIndex = (_currentRightSelectIndex + _weaponCatalog.Count()) % _weaponCatalog.Count();
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_currentRightSelectIndex));
                    break;

                case RobotPartSlot.LeftWeapon:
                    _currentLeftSelectIndex--;
                    _currentLeftSelectIndex = (_currentLeftSelectIndex + _weaponCatalog.Count()) % _weaponCatalog.Count();
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_currentLeftSelectIndex));
                    break;
            }
        }


        private void HandleSwitchNext(InputAction.CallbackContext context)
        {
            SelectCurrentSlotNext();
        }

        private void HandleSwitchPrevious(InputAction.CallbackContext context)
        {
            SelectCurrentSlotPrevious();
        }

        private void EnableAction(
            InputActionReference actionReference,
            Action<InputAction.CallbackContext> handler
        )
        {
            if (actionReference == null) return;
            actionReference.action.Enable();
            actionReference.action.performed += handler;
        }

        private void DisableAction(
            InputActionReference actionReference,
            Action<InputAction.CallbackContext> handler
        )
        {
            if (actionReference == null) return;
            actionReference.action.performed -= handler;
            actionReference.action.Disable();
        }
    }
}
