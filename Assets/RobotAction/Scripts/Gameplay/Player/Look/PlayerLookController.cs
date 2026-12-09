using UnityEngine;

namespace RobotAction.Gameplay.Player.Look
{
    public class PlayerLookController
    {
        private readonly Transform _owner;
        private readonly PlayerLookData _data;

        public PlayerLookController(PlayerLookData data, Transform owner)
        {
            _data = data;
            _owner = owner;

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void UpdateYawRotation(float rawInputX,float deltaTime,bool isMouseLook)
        {
            if (deltaTime <= 0 || Mathf.Abs(rawInputX) <= _data.LookDeadZone) return;

            if (isMouseLook)
            {
                Vector3 angle = _owner.localEulerAngles;
                angle.y += rawInputX * _data.MouseLookSensitivity;

                _owner.localEulerAngles = angle;
            }
            else
            {
                Vector3 angle = _owner.localEulerAngles;
                angle.y += rawInputX * _data.GamePadLookSensitivity * deltaTime;

                _owner.localEulerAngles = angle;
            }
        }
    }
}
