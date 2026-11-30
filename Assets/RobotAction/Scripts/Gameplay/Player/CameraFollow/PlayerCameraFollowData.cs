using UnityEngine;

namespace RobotAction.Gameplay.Player.Camera
{
    [CreateAssetMenu(fileName = "PlayerCameraFollowData", menuName = "Player/PlayerCameraFollowData")]
    public class PlayerCameraFollowData : ScriptableObject
    {
        [Header("Œ‹\‰e‹¿‚ª‹­‚¢‚½‚ßTd‚É’²®")]
        [SerializeField,Range(0f,10f)] private float _rotateAmount;
        [SerializeField] private float _rotateSpeed;

        public float RotateAmount => _rotateAmount;
        public float RotateSpeed => _rotateSpeed;
    }
}
