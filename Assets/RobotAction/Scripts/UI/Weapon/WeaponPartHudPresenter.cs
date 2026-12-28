using RobotAction.Core.RobotAssembly;
using RobotAction.Gameplay.Parts.Weapons;
using UnityEngine;

namespace RobotAction.UI.Weapon
{
    public sealed class WeaponPartHudPresenter : MonoBehaviour
    {
        [SerializeField] private PartSelector _selector;
        [SerializeField] private WeaponPartHudView _hubView;

        private RobotPartSlot _currentSlot;

        private void OnEnable()
        {
            _selector.OnSelected += HandleSelected;
            _selector.OnSlotChanged += HandleToggleSlot;
            _selector.OnSubmitted += HandleSubmitted;
            _selector.OnCanceled += HandleCanceled;
        }

        private void OnDisable()
        {
            _selector.OnSelected -= HandleSelected;
            _selector.OnSlotChanged -= HandleToggleSlot;
            _selector.OnSubmitted -= HandleSubmitted;
            _selector.OnCanceled -= HandleCanceled;
        }

        private void HandleSelected(IWeaponPartData data)
        {
            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    _hubView.SetRightWeapon(data.Sprite, data.Name);
                    return;

                case RobotPartSlot.LeftWeapon:
                    _hubView.SetLeftWeapon(data.Sprite, data.Name);
                    return;
            }
        }

        private void HandleToggleSlot(RobotPartSlot slot)
        {
            _currentSlot = slot;

            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    _hubView.SetRightWeaponHighlight();
                    return;

                case RobotPartSlot.LeftWeapon:
                    _hubView.SetLeftWeaponHighlight();
                    return;
            }
        }

        private void HandleSubmitted()
        {
            switch (_currentSlot)
            {
                case RobotPartSlot.RightWeapon:
                    _hubView.SetRightSubmitted();
                    return;

                case RobotPartSlot.LeftWeapon:
                    _hubView.SetLeftSubmitted();
                    return;
            }
        }

        //TODO: PartHudPresenter, 共通化後に Mover 等のキャンセル表示も対応する
        //(RobotBuildEntryPoint 側の ID リセット用にイベントへ RobotPartSlot を追加したため、UI 側も先行してシグネチャを合わせている)
        private void HandleCanceled(RobotPartSlot slot)
        {
            switch (slot)
            {
                case RobotPartSlot.RightWeapon:
                    _hubView.SetRightUnsubmitted();
                    return;

                case RobotPartSlot.LeftWeapon:
                    _hubView.SetLeftUnsubmitted();
                    return;
            }
        }
    }
}
