using UnityEngine;

namespace RobotAction.Core.RobotAssembly
{
    public interface IWeaponPartData : IRobotPartData
    {
        public GameObject Prefab { get; }
        public Sprite Sprite { get; }
    }
}
