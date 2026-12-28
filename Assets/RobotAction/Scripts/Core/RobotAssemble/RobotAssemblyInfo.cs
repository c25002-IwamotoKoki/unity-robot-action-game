namespace RobotAction.Core.RobotAssembly
{
    public readonly struct RobotAssemblyInfo
    {
        public string RightWeaponPartId { get; }
        public string LeftWeaponPartId { get; }
        public string MoverPartId { get; }

        public RobotAssemblyInfo(string rightWeaponPartId,string leftWeaponPartId,string moverPartId)
        {
            RightWeaponPartId = rightWeaponPartId;
            LeftWeaponPartId = leftWeaponPartId;
            MoverPartId = moverPartId;
        }
    }
}
