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
        [SerializeField] private WeaponPartSelector _weaponPartSelector;
        [SerializeField] private InputActionReference _readyAction;

        private string _currentRightWeaponId;
        private string _currentLeftWeaponId;

        private void OnEnable()
        {
            EnableAction(_readyAction,HandleReady);

            _weaponPartSelector.OnSubmittedId += HandleWeaponSelected;
        }

        private void OnDisable()
        {
            DisableAction(_readyAction,HandleReady);

            _weaponPartSelector.OnSubmittedId -= HandleWeaponSelected;
        }

        private void HandleWeaponSelected(string id,WeaponPartSlot slot)
        {
            if(slot == WeaponPartSlot.Right)
            {
                _currentRightWeaponId = id;
            }
            else
            {
                _currentLeftWeaponId = id;
            }
        }

        private void HandleReady(InputAction.CallbackContext context)
        {
            if(IsAllSubmitted())
            {
                AllPartSelected();
            }
        }

        private bool IsAllSubmitted()
        {
            return !string.IsNullOrEmpty(_currentRightWeaponId) && 
                   !string.IsNullOrEmpty(_currentLeftWeaponId);
        }

        private void AllPartSelected()
        {
            var info = new RobotAssemblyInfo(_currentRightWeaponId,_currentLeftWeaponId);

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
