using UnityEngine;

namespace RobotAction.Gameplay.Player.Camera
{
    public class PlayerCameraFollowController
    {
        private readonly Transform _followPoint;
        private readonly Transform _player;
        private readonly PlayerCameraFollowData _data;
        private readonly Quaternion _defaultFollowLocalRotation;

        private Vector2 _currentMoveDirection;
        private float _currentRoll;
        private bool _isDefaultState = true;

        public PlayerCameraFollowController(Transform followPoint,Transform player,PlayerCameraFollowData data)
        {
            _followPoint = followPoint;
            _player = player;
            _data = data;

            _defaultFollowLocalRotation = _followPoint.localRotation;
        }

        public void LateTick(float deltaTime,Vector2 moveDirection)
        {
            if (deltaTime <= 0f) return;

            _currentMoveDirection = moveDirection;

            if (_currentMoveDirection == Vector2.zero)
            {
                ResetFollow(deltaTime);
                return;
            }

            TiltByMoveDirection(_currentMoveDirection.x,deltaTime);
        }

        private void TiltByMoveDirection(float moveDirectionX, float deltaTime)
        {
            if (moveDirectionX == 0f) return;

            float rotateAmount = _data.RotateAmount;
            float targetRoll = Mathf.Clamp(-moveDirectionX * rotateAmount, -rotateAmount, rotateAmount);

            _currentRoll = Mathf.Lerp(_currentRoll,targetRoll,_data.RotateSpeed * deltaTime);

            Quaternion tiltRotation = Quaternion.Euler(0f,0f,_currentRoll);
            _followPoint.localRotation = _defaultFollowLocalRotation * tiltRotation;

            _isDefaultState = false;
        }

        public void ResetFollow(float deltaTime)
        {
            if (_isDefaultState || deltaTime <= 0f) return;

            _currentRoll = Mathf.Lerp(_currentRoll,0f,_data.RotateSpeed * deltaTime);

            if (Mathf.Abs(_currentRoll) < 0.01f)
            {
                _currentRoll = 0;
                _followPoint.localRotation = _defaultFollowLocalRotation;
                _isDefaultState = true;
                return;
            }

            Quaternion toDefault = Quaternion.Euler(0f,0f,_currentRoll);
            _followPoint.localRotation = _defaultFollowLocalRotation * toDefault;
        }
    }
}
