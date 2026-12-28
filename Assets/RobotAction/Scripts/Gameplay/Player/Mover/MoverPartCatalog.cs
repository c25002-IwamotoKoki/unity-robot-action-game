using RobotAction.Core.RobotAssembly;
using RobotAction.Gameplay.Player.Mover;
using System.Collections.Generic;
using UnityEngine;

namespace RobotAction.Gameplay.Parts.Mover
{
    [CreateAssetMenu(fileName = "MoverPartCatalog", menuName = "Robot/MoverPartCatalog")]
    public class MoverPartCatalog : ScriptableObject,IRobotPartCatalog
    {
        [SerializeField] private PlayerMoverData[] _data;

        private Dictionary<string, PlayerMoverData> _partsById;

        public void SetupDictionary()
        {
            if (_data == null || _data.Length == 0)
            {
                Debug.LogWarning("[WeaponPartsCatalog]何もデータがセットされていません");
                return;
            }

            _partsById = new(_data.Length);

            foreach (var data in _data)
            {
                if (data == null || string.IsNullOrEmpty(data.Id))
                {
                    Debug.LogWarning("[WeaponPartsCatalog]不適切なIdまたはデータが含まれています");
                    continue;
                }

                if (!_partsById.TryAdd(data.Id, data))
                {
                    Debug.LogWarning($"[WeaponPartsCatalog]Id:{data.Id}が重複しています");
                }
            }
        }

        public PlayerMoverData GetById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;

            if (_partsById.TryGetValue(id, out var data))
            {
                return data;
            }

            Debug.LogWarning($"[WeaponPartsCatalog]Id:{id}のWeaponPartが見つかりませんでした");

            return null;
        }

        public int Count()
        {
            return _data.Length;
        }

        public IRobotPartData GetDataByIndex(int index)
        {
            return _data[index];
        }

        public string GetIdByIndex(int index)
        {
            return _data[index].Id;
        }
    }
}
