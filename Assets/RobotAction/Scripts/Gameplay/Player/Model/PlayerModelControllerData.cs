using UnityEngine;

namespace RobotAction.Gameplay.Player.Model
{
    [CreateAssetMenu(fileName = "PlayerModelControllerData", menuName = "Player/ModelControllerData")]
    public class PlayerModelControllerData : ScriptableObject
    {
        [Header("Wing")]
        [SerializeField] private float _wingPitchAmount;
        [SerializeField] private float _wingPitchSpeed;
        [SerializeField] private float _wingResetSpeed;

        [Space(10)]

        [Header("Root")]
        [SerializeField] private float _rootMaxRot;
        [SerializeField] private float _rootMinRot;
        [SerializeField] private float _rootPitchSpeed;
        [SerializeField] private float _rootGroundCheckDistance;
        [SerializeField] private LayerMask _rootGroundCheckLayer;
        [SerializeField] private float _rootPitchResetSpeed;

        [Space(10)]

        [Header("Sensitivity")]
        [SerializeField] private float _mouseSensitivity = 0.01f;
        [SerializeField] private float _gamePadSensitivity;

        public float WingPitchAmount => _wingPitchAmount;
        public float WingPitchSpeed => _wingPitchSpeed;
        public float WingResetSpeed => _wingResetSpeed;
        public float RootMaxRot => _rootMaxRot;
        public float RootMinRot => _rootMinRot;
        public float RootPitchSpeed => _rootPitchSpeed;
        public float RootGroundCheckDistance => _rootGroundCheckDistance;
        public LayerMask RootGroundCheckLayer => _rootGroundCheckLayer;
        public float RootPitchResetSpeed => _rootPitchResetSpeed;
        public float MouseSensitivity => _mouseSensitivity;
        public float GamePadSensitivity => _gamePadSensitivity;
    }
}
