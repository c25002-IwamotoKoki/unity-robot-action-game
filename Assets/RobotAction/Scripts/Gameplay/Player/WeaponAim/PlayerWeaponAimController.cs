using UnityEngine;

namespace RobotAction.Gameplay.Player.WeaponAim
{
    public class PlayerWeaponAimController
    {
        private const float InputDeadZone = 0.2f;

        private readonly PlayerWeaponAimControllerData _data;
        private readonly Transform _ownerRoot;//向ける角度をモデルに左右されないために用います。
        private readonly Transform _rightHandBone;
        private readonly Transform _leftHandBone;
        //_ownerRootから見た手の初期回転を保持する
        private readonly Quaternion _defaultRightRelativeRot;
        private readonly Quaternion _defaultLeftRelativeRot;

        private float _currentPitch;

        /// <summary>
        /// ownerRootは向ける角度をモデルの角度に左右されないために用います
        /// </summary>
        /// <param name="data"></param>
        /// <param name="ownerRoot"></param>
        /// <param name="rightHandBone"></param>
        /// <param name="leftHandBone"></param>
        public PlayerWeaponAimController(
            PlayerWeaponAimControllerData data,
            Transform ownerRoot,
            Transform rightHandBone,
            Transform leftHandBone
        )
        {
            _data = data;
            _ownerRoot = ownerRoot;
            _rightHandBone = rightHandBone;
            _leftHandBone = leftHandBone;

            Quaternion inverseRot = Quaternion.Inverse(_ownerRoot.rotation);
            _defaultRightRelativeRot = inverseRot * _rightHandBone.rotation;
            _defaultLeftRelativeRot = inverseRot * _leftHandBone.rotation;
        }

        /// <summary>
        /// Pitchのみ回転させるためLookInputYを引数に取ります
        /// </summary>
        /// <param name="lookInputY"></param>
        /// <param name="deltaTime"></param>
        /// <param name="isMouseLook"></param>
        public void LateTick(float lookInputY, float deltaTime, bool isMouseLook)
        {
            if (deltaTime <= 0) return;

            UpdateAngles(lookInputY, deltaTime, isMouseLook);
            ApplyRotation();
        }

        private void UpdateAngles(float lookInputY, float deltaTime, bool isMouseLook)
        {
            float sensitivity = isMouseLook ? _data.MouseSensitivity : _data.GamepadSensitivity * deltaTime;
            float minAngle = _data.MinPitchAngle;
            float maxAngle = _data.MaxPitchAngle;

            if (Mathf.Abs(lookInputY) > InputDeadZone)
            {
                //Pitchは入力と逆に回転が正しい
                _currentPitch -= lookInputY * sensitivity;
                _currentPitch = Mathf.Clamp(_currentPitch, minAngle, maxAngle);
            }
        }

        private void ApplyRotation()
        {
            Quaternion aimLocal = Quaternion.Euler(_currentPitch,0f,0f);

            // 機体の向き × エイム回転 × 初期相対姿勢 で毎フレーム上書き（累積しない
            _rightHandBone.rotation = _ownerRoot.rotation * aimLocal * _defaultRightRelativeRot;
            _leftHandBone.rotation = _ownerRoot.rotation * aimLocal * _defaultLeftRelativeRot;
        }
    }
}
