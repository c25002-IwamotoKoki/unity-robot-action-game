using UnityEngine;

namespace RobotAction.Gameplay.Player.Camera
{
    public class PlayerCameraFollowController
    {
        private const float InputDeadZone = 0.001f;
        private const float RollStopZone = 0.01f;

        private readonly Transform _followPoint;
        private readonly PlayerCameraFollowData _data;
        private readonly Quaternion _defaultFollowLocalRotation;

        private float _currentRoll;
        private float _currentPitch;
        private bool _isDefaultState = true;

        public PlayerCameraFollowController(Transform followPoint,PlayerCameraFollowData data)
        {
            _followPoint = followPoint;
            _data = data;

            _defaultFollowLocalRotation = _followPoint.localRotation;
        }

        public void LateTick(float deltaTime,Vector2 moveDirection,float lookPitch)
        {
            if (deltaTime <= 0f) return;

            UpdateRoll(moveDirection.x,deltaTime);
            UpdatePitch(lookPitch,deltaTime);
            
            ApplyRotate();
        }

        private void UpdateRoll(float moveDirectionX, float deltaTime)
        {
            if (Mathf.Abs(moveDirectionX) <= InputDeadZone)
            {
                ResetFollow(deltaTime);
                return;
            }

            float rotateAmount = _data.RotateAmount;
            float targetRoll = Mathf.Clamp(-moveDirectionX * rotateAmount, -rotateAmount, rotateAmount);

            _currentRoll = Mathf.Lerp(_currentRoll,targetRoll,_data.RotateSpeed * deltaTime);

            _isDefaultState = false;
        }
        private void UpdatePitch(float lookPitch,float deltaTime)
        {
            //こっちは自動
            if(Mathf.Abs(lookPitch) <= InputDeadZone) return;

            float rotateAmount = _data.RotateAmount;
            float targetRoll = Mathf.Clamp(-lookPitch * rotateAmount, _data.MinLookPitch, _data.MaxLookPitch);

            _currentPitch = Mathf.Lerp(_currentPitch, targetRoll, _data.RotateSpeed * deltaTime);

            _isDefaultState = false;
        }

        public void ResetFollow(float deltaTime)
        {
            if (_isDefaultState || deltaTime <= 0f) return;

            //現段階でPitchは自動リセットする設計ではないためRollのみリセット
            _currentRoll = Mathf.Lerp(_currentRoll,0f,_data.RotateSpeed * deltaTime);

            if (Mathf.Abs(_currentRoll) < RollStopZone)
            {
                _currentRoll = 0;
                _followPoint.localRotation = _defaultFollowLocalRotation;
                _isDefaultState = true;
                return;
            }
        }

        private void ApplyRotate()
        {
            Quaternion targetRotation = Quaternion.Euler(_currentPitch,0f,_currentRoll);
            _followPoint.localRotation = _defaultFollowLocalRotation * targetRotation;
        }
    }
}
