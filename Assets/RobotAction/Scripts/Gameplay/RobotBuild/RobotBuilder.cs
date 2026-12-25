using RobotAction.Core.Player;
using RobotAction.Core.RobotAssembly;
using RobotAction.Gameplay.Energy;
using RobotAction.Gameplay.Parts;
using RobotAction.Gameplay.Parts.Weapons;
using RobotAction.Gameplay.Parts.Weapons.Scriptables;
using RobotAction.Gameplay.Player;
using RobotAction.Gameplay.Player.Mover;
using RobotAction.Gameplay.Scene;
using System;
using UnityEngine;

namespace RobotAction.Gameplay.RobotBuild
{
    public sealed class RobotBuilder : MonoBehaviour
    {
        [SerializeField] private WeaponPartCatalog _weaponCatalog;
        [SerializeField] private PlayerController _player;
        [SerializeField] private PlayerMoverData _data;
        [SerializeField] private EnergyCoreData _energyCoreData;

        private void Start()
        {
            var assemblyInfo = CrossSceneRobotSession.CurrentAssemblyInfo;

            EquipWeapon(assemblyInfo.RightWeaponPartId,_player.RightWeaponPartsHandler);
            EquipWeapon(assemblyInfo.LeftWeaponPartId, _player.LeftWeaponPartsHandler);

            if (!_player.TryGetComponent(out Rigidbody playerRigidbody))
            {
                Debug.LogError("[RobotBuild]: PlayerÇ…RigidbodyÇ™Ç†ÇËÇ‹ÇπÇÒÅB");
                return;
            }

            var energyCore = new EnergyCore(_energyCoreData);
            IPlayerMover mover = new PlayerMover(_player.transform, _data, playerRigidbody, energyCore);

            _player.Initialize(mover, energyCore);

        }

        private void EquipWeapon(string partId,WeaponPartHandler handler)
        {
            if(string.IsNullOrEmpty(partId))
            {
                throw new System.ArgumentNullException(nameof(partId),partId);
            }

            IWeaponPartData weaponPartData = _weaponCatalog.GetById(partId);
            if(weaponPartData == null)
            {
                throw new InvalidOperationException($"[RobotBuilder] WeaponPartCatalogì‡ÇÃId:{partId}ÇÃWeaponPartDataÇ™nullÇ≈Ç∑");
            }

            GameObject instance = Instantiate(weaponPartData.Prefab);
            if(!instance.TryGetComponent(out IWeaponPart weapon))
            {
                throw new MissingComponentException($"[RobotBuilder]Id:{weaponPartData.Prefab.name}ÇÃPrefabÇ…{nameof(IWeaponPart)}Ç™å©Ç¬Ç©ÇËÇ‹ÇπÇÒ");
            }

            handler.Equip(weapon);
        }
    }
}
