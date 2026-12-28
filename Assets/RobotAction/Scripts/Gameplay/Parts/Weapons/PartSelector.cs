using RobotAction.Core.RobotAssembly;
using RobotAction.Gameplay.Parts.Mover;
using RobotAction.Gameplay.Parts.Weapons.Scriptables;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace RobotAction.Gameplay.Parts.Weapons
{
    public class PartSelector : MonoBehaviour
    {
        private struct SlotState
        {
            public RobotPartSlot Value { get; }
            public IRobotPartCatalog Catalog { get; }
            public int CurrentSelectIndex;
            public bool IsSubmitted;

            public SlotState(RobotPartSlot value, IRobotPartCatalog catalog, int currentSelectIndex = 0, bool isSubmitted = false)
            {
                Value = value;
                Catalog = catalog;
                CurrentSelectIndex = currentSelectIndex;
                IsSubmitted = isSubmitted;
            }
        }

        public event Action<IWeaponPartData> OnSelected;
        public event Action<RobotPartSlot> OnSlotChanged;
        public event Action OnSubmitted;
        public event Action<RobotPartSlot> OnCanceled;
        public event Action<string, RobotPartSlot> OnSubmittedId;

        [SerializeField] private WeaponPartCatalog _weaponCatalog;
        [SerializeField] private MoverPartCatalog _moverCatalog;
        [SerializeField] private InputActionReference _toggleSlotAction;
        [SerializeField] private InputActionReference _submitWeaponAction;
        [SerializeField] private InputActionReference _switchNextAction;
        [SerializeField] private InputActionReference _switchPreviousAction;
        [SerializeField] private InputActionReference _cancelAction;

        private SlotState[] _slots;
        private int _currentSlotIndex;

        public void Awake()
        {
            _weaponCatalog.SetupDictionary();
            _moverCatalog.SetupDictionary();

            _slots = new[]
            {
                new SlotState(RobotPartSlot.RightWeapon,_weaponCatalog),
                new SlotState(RobotPartSlot.LeftWeapon,_weaponCatalog),
                new SlotState(RobotPartSlot.Mover,_moverCatalog)
            };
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
            DisableAction(_cancelAction, HandleCancel);
        }

        private void HandleSubmit(InputAction.CallbackContext context)
        {
            SubmitCurrentSlot();
        }

        private void SubmitCurrentSlot()
        {
            string id;

            switch (_slots[_currentSlotIndex].Value)
            {
                case RobotPartSlot.RightWeapon:
                    id = _weaponCatalog.GetIdByIndex(_slots[_currentSlotIndex].CurrentSelectIndex);
                    _slots[_currentSlotIndex].IsSubmitted = true;
                    break;

                case RobotPartSlot.LeftWeapon:
                    id = _weaponCatalog.GetIdByIndex(_slots[_currentSlotIndex].CurrentSelectIndex);
                    _slots[_currentSlotIndex].IsSubmitted = true;
                    break;

                case RobotPartSlot.Mover:
                    id = _moverCatalog.GetIdByIndex(_slots[_currentSlotIndex].CurrentSelectIndex);
                    break;

                default:
                    throw new ArgumentOutOfRangeException($"{_slots[_currentSlotIndex].Value}ì‡Ç…ñ¢íËã`ÇÃílÇ™ì¸ÇËÇ‹ÇµÇΩ");

            }

            OnSubmittedId?.Invoke(id, _slots[_currentSlotIndex].Value);
            OnSubmitted?.Invoke();
        }

        private void HandleCancel(InputAction.CallbackContext context)
        {
            CancelCurrentSlot();
        }

        private void CancelCurrentSlot()
        {
            if (!_slots[_currentSlotIndex].IsSubmitted)
            {
                return;
            }

            _slots[_currentSlotIndex].IsSubmitted = false;

            OnCanceled?.Invoke(_slots[_currentSlotIndex].Value);
        }

        private void HandleToggle(InputAction.CallbackContext context)
        {
            ToggleSlot();
        }

        private void ToggleSlot()
        {
            //èzä¬éÆÇ≈ëIëÅBåªíiäKÇ≈ÇÕToggleÇ»ÇΩÇﬂ+1å≈íË
            _currentSlotIndex = (_currentSlotIndex + 1) % _slots.Length;

            OnSlotChanged?.Invoke(_slots[_currentSlotIndex].Value);
        }

        private void SelectCurrentSlotNext()
        {
            if (_slots[_currentSlotIndex].IsSubmitted)
            {
                return;
            }


            int catalogIndex = _slots[_currentSlotIndex].CurrentSelectIndex + 1;
            int count = _slots[_currentSlotIndex].Catalog.Count();
            catalogIndex %= count;
            _slots[_currentSlotIndex].CurrentSelectIndex = catalogIndex;


            //ïœçXÇPresenterÇ‹Ç≈îgãyÇ≥ÇπÇ»Ç¢ÇΩÇﬂÇÃàÍéûìIÇ»ê›åvs
            switch (_slots[_currentSlotIndex].Value)
            {
                case RobotPartSlot.RightWeapon:
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_slots[_currentSlotIndex].CurrentSelectIndex));
                    break;

                case RobotPartSlot.LeftWeapon:
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_slots[_currentSlotIndex].CurrentSelectIndex));
                    break;
            }
        }

        private void SelectCurrentSlotPrevious()
        {
            if (_slots[_currentSlotIndex].IsSubmitted)
            {
                return;
            }

            int catalogIndex = _slots[_currentSlotIndex].CurrentSelectIndex - 1;
            int count = _slots[_currentSlotIndex].Catalog.Count();
            catalogIndex = (catalogIndex + count) % count;
            _slots[_currentSlotIndex].CurrentSelectIndex = catalogIndex;

            //ïœçXÇPresenterÇ‹Ç≈îgãyÇ≥ÇπÇ»Ç¢ÇΩÇﬂÇÃàÍéûìIÇ»ê›åv
            switch (_slots[_currentSlotIndex].Value)
            {
                case RobotPartSlot.RightWeapon:
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_slots[_currentSlotIndex].CurrentSelectIndex));
                    break;

                case RobotPartSlot.LeftWeapon:
                    OnSelected?.Invoke(_weaponCatalog.GetByIndex(_slots[_currentSlotIndex].CurrentSelectIndex));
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
