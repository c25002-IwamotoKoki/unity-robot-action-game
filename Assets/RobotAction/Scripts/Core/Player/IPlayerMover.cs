using UnityEngine;

namespace RobotAction.Core.Player
{
    public interface IPlayerMover
    {
        public void OnFixedUpdate(float fixedDeltaTime);
        public void SetBoostState(bool isBoosting);
        public void SetHoverState(bool isHovering);
        public void SetMoveDirection(Vector3 moveDirection);
        public void BoostImpulse();
    }
}
