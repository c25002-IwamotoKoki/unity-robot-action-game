using RobotAction.Core.RobotAssembly;
using UnityEngine;

namespace RobotAction.Gameplay.Player.Mover
{
    [CreateAssetMenu(fileName = "PlayerMoverData", menuName = "Player/MoverData")]
    public class PlayerMoverData : ScriptableObject,IRobotPartData
    {
        [Header("Basic Movement")]
        [SerializeField] private float _moveSpeed;
        [SerializeField] private float _defaultMaxSpeed;
        [SerializeField] private float _moveEnergyCost;

        [Space(10)]

        [Header("Boost Movement")]
        [SerializeField] private float _boostSpeed;
        [SerializeField] private float _boostEnergyCost;
        [SerializeField] private float _boostMaxSpeed;

        [Space(10)]

        [Header("Physics")]
        [SerializeField] private float _maxSpeedDeceleration;

        [Header("PartData")]
        [SerializeField] private string _name;
        [SerializeField] private string _id;
        [SerializeField] private float _weight;

        public float MoveSpeed => _moveSpeed;
        public float DefaultMaxSpeed => _defaultMaxSpeed;
        public float MoveEnergyCost => _moveEnergyCost;
        public float BoostSpeed => _boostSpeed;
        public float BoostEnergyCost => _boostEnergyCost;
        public float BoostMaxSpeed => _boostMaxSpeed;
        public float MaxSpeedDeceleration => _maxSpeedDeceleration;
        public string Name => _name;
        public string Id => _id;
        public float Weight => _weight;
    }
}
