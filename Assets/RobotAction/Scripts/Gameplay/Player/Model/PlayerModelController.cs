using UnityEngine;

namespace RobotAction.Gameplay.Player.Model
{
    public class PlayerModelController
    {
        private readonly PlayerModelControllerData _data;
        private readonly Transform _rightWingJoint;
        private readonly Transform _leftWingJoint;
        private readonly Transform _rootModel;
        private readonly Quaternion _rightWingJointInitRot;
        private readonly Quaternion _leftWingJointInitRot;
        private readonly Quaternion _rootModelInitRot;

        private float _currentPitch;
        private float _currentRootPitch;

        public PlayerModelController(PlayerModelControllerData data, Transform rightWingJoint, Transform leftWingJoint, Transform modelRoot)
        {
            _data = data;
            _rightWingJoint = rightWingJoint;
            _leftWingJoint = leftWingJoint;
            _rootModel = modelRoot;
            _rightWingJointInitRot = _rightWingJoint.localRotation;
            _leftWingJointInitRot = _leftWingJoint.localRotation;
            _rootModelInitRot = _rootModel.localRotation;
        }

        public void LateTick(float moveDrirectionZ, float lookInputY, float deltaTime, bool isMouselook)
        {
            //deltaTime0ÇÃéûÇÕâΩÇ‡ÇµÇ»Ç¢
            if (deltaTime <= 0f) return;

            //ê≥ñ Ç…êiÇÒÇ≈Ç¢ÇÈéûâÒì]Ç≥ÇπÇÈ
            if (moveDrirectionZ > 0f)
            {
                UpdateWingJointPitch(deltaTime);
            }
            else
            {
                ResetTowardsWingRotate(deltaTime);
            }

            ApplyWingRotate();

            //â∫ÇÃäÓèÄÇ™ïœÇÌÇÈÇ±Ç∆ÇÕÇ»Ç¢ÇΩÇﬂê¢äEäÓèÄÇÃVector3Çégóp
            if (Physics.Raycast(
                _rootModel.position,
                Vector3.down,
                _data.RootGroundCheckDistance,
                _data.RootGroundCheckLayer)
            )
            {
                ResetRootPitch(deltaTime);
                return;
            }

            float pitchAmount = lookInputY * _data.GamePadSensitivity * deltaTime;
            //Ç‡ÇµÉ}ÉEÉXì¸óÕÇ»ÇÁílÇÃåvéZÇ™ïœÇÌÇÈÇΩÇﬂå¬ï Ç…îªíË
            if (isMouselook) pitchAmount = lookInputY * _data.MouseSensitivity;
            UpdateRootPitch(pitchAmount,deltaTime);
        }

        private void UpdateWingJointPitch(float deltaTime)
        {
            _currentPitch = Mathf.MoveTowards(_currentPitch, _data.WingPitchAmount, _data.WingPitchSpeed * deltaTime);
        }

        private void ResetTowardsWingRotate(float deltaTime)
        {
            _currentPitch = Mathf.MoveTowards(_currentPitch, 0f, _data.WingResetSpeed * deltaTime);
        }

        private void ApplyWingRotate()
        {
            Quaternion targetRot = Quaternion.Euler(_currentPitch, 0f, 0f);

            _rightWingJoint.localRotation = _rightWingJointInitRot * targetRot;
            _leftWingJoint.localRotation = _leftWingJointInitRot * targetRot;
        }

        private void UpdateRootPitch(float pitchAmount, float deltaTime)
        {
            //PitchÇÕ-Ç™è„âÒì]Ç»ÇÃÇ≈â¡éZÇ≈ÇÕÇ»Ç≠å∏è≠Ç≥ÇπÇÈ
            float targerRot = _currentRootPitch - pitchAmount;

            float minRot = _data.RootMinRot;
            float maxRot = _data.RootMaxRot;

            if (targerRot == maxRot || targerRot == minRot) return;

            _currentRootPitch = Mathf.MoveTowards(_currentRootPitch,targerRot,_data.RootPitchSpeed * deltaTime);

            _currentRootPitch = Mathf.Clamp(_currentRootPitch,minRot,maxRot);

            _rootModel.localRotation = _rootModelInitRot * Quaternion.Euler(_currentRootPitch, 0f, 0f);
        }

        private void ResetRootPitch(float deltaTime)
        {
            _currentRootPitch = Mathf.MoveTowards(_currentRootPitch,0f,_data.RootPitchResetSpeed * deltaTime);

            _rootModel.localRotation = _rootModelInitRot * Quaternion.Euler(_currentRootPitch,0f,0f);
        }
    }
}
