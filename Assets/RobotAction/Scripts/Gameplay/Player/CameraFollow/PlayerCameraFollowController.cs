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
        private bool _isDefaultState = true;

        public PlayerCameraFollowController(Transform followPoint,PlayerCameraFollowData data)
        {
            _followPoint = followPoint;
            _data = data;

            _defaultFollowLocalRotation = _followPoint.localRotation;
        }

        public void LateTick(float deltaTime,Vector2 moveDirection)
        {
            if (deltaTime <= 0f) return;

            UpdateRoll(moveDirection.x,deltaTime);
            ApplyRotate();
        }

        private void UpdateRoll(float moveDirectionX, float deltaTime)
        {
            if (Mathf.Abs(moveDirectionX) <= InputDeadZone)
            {
                ResetRoll(deltaTime);
                return;
            }

            float rotateAmount = _data.RotateAmount;
            float targetRoll = Mathf.Clamp(-moveDirectionX * rotateAmount, -rotateAmount, rotateAmount);

            _currentRoll = Mathf.Lerp(_currentRoll,targetRoll,_data.RotateSpeed * deltaTime);

            _isDefaultState = false;
        }

        private void ResetRoll(float deltaTime)
        {
            if (_isDefaultState || deltaTime <= 0f) return;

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
            Quaternion targetRotation = Quaternion.Euler(0f,0f,_currentRoll);
            _followPoint.localRotation = _defaultFollowLocalRotation * targetRotation;
        }
    }
}
