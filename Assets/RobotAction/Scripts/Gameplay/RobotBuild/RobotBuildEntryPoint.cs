using RobotAction.Core.RobotAssembly;
using RobotAction.Core.Scene;
using RobotAction.Gameplay.Parts.Weapons;
using RobotAction.Gameplay.Scene;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace RobotAction.Gameplay.RobotBuild
{
    public class RobotBuildEntryPoint : MonoBehaviour
    {
        [SerializeField] private PartSelector _partSelector;
        [SerializeField] private InputActionReference _readyAction;

        private string _currentRightWeaponId;
        private string _currentLeftWeaponId;
        private string _currentMoverPartId;

        private void OnEnable()
        {
            EnableAction(_readyAction, HandleReady);

            _partSelector.OnSubmittedId += HandlePartSubmittedId;
            _partSelector.OnCanceled += HandlePartCanceled;
        }

        private void OnDisable()
        {
            DisableAction(_readyAction, HandleReady);

            _partSelector.OnSubmittedId -= HandlePartSubmittedId;
            _partSelector.OnCanceled -= HandlePartCanceled;
        }

        private void HandlePartSubmittedId(string id, RobotPartSlot slot)
        {
            switch (slot)
            {
                case RobotPartSlot.RightWeapon:
                    _currentRightWeaponId = id;
                    break;

                case RobotPartSlot.LeftWeapon:
                    _currentLeftWeaponId = id;
                    break;

                case RobotPartSlot.Mover:
                    _currentMoverPartId = id;
                    break;
            }
        }

        private void HandlePartCanceled(RobotPartSlot slot)
        {
            switch (slot)
            {
                case RobotPartSlot.RightWeapon:
                    _currentRightWeaponId = null;
                    break;

                case RobotPartSlot.LeftWeapon:
                    _currentLeftWeaponId = null;
                    break;

                case RobotPartSlot.Mover:
                    _currentMoverPartId = null;
                    break;
            }
        }

        private void HandleReady(InputAction.CallbackContext context)
        {
            if (IsAllSubmitted())
            {
                AllPartSelected();
            }
        }

        private bool IsAllSubmitted()
        {
            return !string.IsNullOrEmpty(_currentRightWeaponId) &&
                   !string.IsNullOrEmpty(_currentLeftWeaponId) &&
                   !string.IsNullOrEmpty(_currentMoverPartId);
        }

        private void AllPartSelected()
        {
            var info = new RobotAssemblyInfo(_currentRightWeaponId, _currentLeftWeaponId, _currentMoverPartId);

            CrossSceneRobotSession.CurrentAssemblyInfo = info;
            SceneManager.LoadScene(SceneNames.Battle);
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
