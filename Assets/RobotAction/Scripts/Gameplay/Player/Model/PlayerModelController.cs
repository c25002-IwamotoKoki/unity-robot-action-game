using UnityEngine;

namespace RobotAction.Gameplay.Player.Model
{
    public class PlayerModelController
    {
        private readonly PlayerModelControllerData _data;
        private readonly Transform _rightWingJoint;
        private readonly Transform _leftWingJoint;
        private readonly Quaternion _rightWingJointInitRot;
        private readonly Quaternion _leftWingJointInitRot;

        private float _currentPitch;

        public PlayerModelController(PlayerModelControllerData data,Transform rightWingJoint,Transform leftWingJoint)
        {
            _data = data;
            _rightWingJoint = rightWingJoint;
            _leftWingJoint = leftWingJoint;
            _rightWingJointInitRot = _rightWingJoint.localRotation;
            _leftWingJointInitRot = _leftWingJoint.localRotation;
        }

        public void LateTick(float moveDrirectionZ,float deltaTime)
        {
            //deltaTime0‚ÌŽž‚Í‰½‚à‚µ‚È‚¢
            if (deltaTime <= 0f) return;

            //³–Ê‚Éi‚ñ‚Å‚¢‚éŽž‰ñ“]‚³‚¹‚é
            if (moveDrirectionZ > 0f)
            {
                UpdateWingJointPitch(deltaTime);
            }
            else
            {
                ResetTowardsWingRotate(deltaTime);
            }

            ApplyWingRotate();

        }

        private void UpdateWingJointPitch(float deltaTime)
        {
            _currentPitch = Mathf.MoveTowards(_currentPitch,_data.WingPitchAmount,_data.WingPitchSpeed * deltaTime);
        }

        private void ResetTowardsWingRotate(float deltaTime)
        {
            _currentPitch = Mathf.MoveTowards(_currentPitch,0f,_data.WingResetSpeed* deltaTime);
        }

        private void ApplyWingRotate()
        {
            Quaternion targetRot = Quaternion.Euler(_currentPitch, 0f, 0f);

            _rightWingJoint.localRotation = _rightWingJointInitRot * targetRot;
            _leftWingJoint.localRotation = _leftWingJointInitRot * targetRot;
        }
    }
}
