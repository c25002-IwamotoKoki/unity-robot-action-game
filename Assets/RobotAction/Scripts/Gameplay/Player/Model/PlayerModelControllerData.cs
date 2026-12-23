using UnityEngine;

namespace RobotAction.Gameplay.Player.Model
{
    [CreateAssetMenu(fileName = "PlayerModelControllerData", menuName = "Player/ModelControllerData")]
    public class PlayerModelControllerData : ScriptableObject
    {
        [SerializeField] private float _wingPitchAmount;
        [SerializeField] private float _wingPitchSpeed;
        [SerializeField] private float _wingResetSpeed;

        public float WingPitchAmount => _wingPitchAmount;
        public float WingPitchSpeed => _wingPitchSpeed;
        public float WingResetSpeed => _wingResetSpeed;
    }
}
