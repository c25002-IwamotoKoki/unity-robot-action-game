using UnityEngine;

namespace RobotAction.Gameplay.Player.Camera
{
    [CreateAssetMenu(fileName = "PlayerCameraFollowData", menuName = "Player/CameraFollowData")]
    public class PlayerCameraFollowData : ScriptableObject
    {
        [Header("結構影響が強いため慎重に調整")]
        [SerializeField,Range(0f,10f)] private float _rotateAmount;
        [SerializeField] private float _rotateSpeed;
        [Header("デフォルトのx角度を考慮して設定してください")]
        [SerializeField] private float _minLookPitch;
        [SerializeField] private float _maxLookPitch;

        public float RotateAmount => _rotateAmount;
        public float RotateSpeed => _rotateSpeed;
        public float MinLookPitch => _minLookPitch;
        public float MaxLookPitch => _maxLookPitch;
    }
}
