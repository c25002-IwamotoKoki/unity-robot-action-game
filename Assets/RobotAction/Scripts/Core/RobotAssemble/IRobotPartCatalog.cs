namespace RobotAction.Core.RobotAssembly
{
    public interface IRobotPartCatalog
    {
        public int Count();

        public IRobotPartData GetDataByIndex(int index);
    }
}
