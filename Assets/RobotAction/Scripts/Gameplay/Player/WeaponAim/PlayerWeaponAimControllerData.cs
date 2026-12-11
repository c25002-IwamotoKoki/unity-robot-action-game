using UnityEngine;

namespace RobotAction.Gameplay.Player.WeaponAim
{
    [CreateAssetMenu(fileName = "PlayerWeaponAimController", menuName = "Player/WeaponAimControllerData")]
    public class PlayerWeaponAimControllerData : ScriptableObject
    {
        [SerializeField] private float _mouseSensitivity;
        [SerializeField] private float _gamepadSensitivity;
        [Header("Pitchはマイナスが上方向になるため_max,_minの値を設定する際は注意")]
        [SerializeField] private float _maxPitchAngle;
        [SerializeField] private float _minPitchAngle;

        public float MouseSensitivity => _mouseSensitivity;
        public float GamepadSensitivity => _gamepadSensitivity;
        public float MaxPitchAngle => _maxPitchAngle;
        public float MinPitchAngle => _minPitchAngle;
    }
}
