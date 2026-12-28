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
        [SerializeField] private PlayerMoverData _playerMoverData;
        [SerializeField] private EnergyCoreData _energyCoreData;

#if UNITY_EDITOR
        [SerializeField] private bool _isSkipWeaponEquip;
#endif

        private void Awake()
        {
            var energyCore = new EnergyCore(_energyCoreData);

            var playerMoveStats = new PlayerMoveStats(
                moveSpeed: _playerMoverData.MoveSpeed,
                defaultMaxSpeed: _playerMoverData.DefaultMaxSpeed,
                moveEnergyCost: _playerMoverData.MoveEnergyCost,
                boostSpeed: _playerMoverData.BoostSpeed,
                boostEnergyCost: _playerMoverData.BoostEnergyCost,
                boostMaxSpeed: _playerMoverData.BoostMaxSpeed,
                maxSpeedDeceleration: _playerMoverData.MaxSpeedDeceleration
            );

            if (!_player.TryGetComponent(out Rigidbody playerRigidbody))
            {
                Debug.LogError("[RobotBuild]: PlayerにRigidbodyがありません。");
                return;
            }

            IPlayerMover mover = new PlayerMover(_player.transform, playerMoveStats, playerRigidbody, energyCore);

            _player.Initialize(mover, energyCore);
        }

        private void Start()
        {
            //BattleScene以外での検証をする際武器の装備に依存させないためのガードの流れ
            var shouldEquipWeapon = true;
#if UNITY_EDITOR
            shouldEquipWeapon = !_isSkipWeaponEquip;
#endif
            if(shouldEquipWeapon)
            {
                var assemblyInfo = CrossSceneRobotSession.CurrentAssemblyInfo;

                EquipWeapon(assemblyInfo.RightWeaponPartId, _player.RightWeaponPartsHandler);
                EquipWeapon(assemblyInfo.LeftWeaponPartId, _player.LeftWeaponPartsHandler);
            }
      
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
                throw new InvalidOperationException($"[RobotBuilder] WeaponPartCatalog内のId:{partId}のWeaponPartDataがnullです");
            }

            GameObject instance = Instantiate(weaponPartData.Prefab);
            if(!instance.TryGetComponent(out IWeaponPart weapon))
            {
                throw new MissingComponentException($"[RobotBuilder]Id:{weaponPartData.Prefab.name}のPrefabに{nameof(IWeaponPart)}が見つかりません");
            }

            handler.Equip(weapon);
        }
    }
}
