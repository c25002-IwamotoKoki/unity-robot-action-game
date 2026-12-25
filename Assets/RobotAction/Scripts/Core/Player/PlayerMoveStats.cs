namespace RobotAction.Core.Player
{
    public readonly struct PlayerMoveStats
    {
        public readonly float MoveSpeed;
        public readonly float DefaultMaxSpeed;
        public readonly float MoveEnergyCost;
        public readonly float BoostSpeed;
        public readonly float BoostEnergyCost;
        public readonly float BoostMaxSpeed;
        public readonly float MaxSpeedDeceleration;

        public PlayerMoveStats(
            float moveSpeed,
            float defaultMaxSpeed,
            float moveEnergyCost,
            float boostSpeed,
            float boostEnergyCost,
            float boostMaxSpeed,
            float maxSpeedDeceleration)
        {
            MoveSpeed = moveSpeed;
            DefaultMaxSpeed = defaultMaxSpeed;
            MoveEnergyCost = moveEnergyCost;
            BoostSpeed = boostSpeed;
            BoostEnergyCost = boostEnergyCost;
            BoostMaxSpeed = boostMaxSpeed;
            MaxSpeedDeceleration = maxSpeedDeceleration;
        }
    }
}
