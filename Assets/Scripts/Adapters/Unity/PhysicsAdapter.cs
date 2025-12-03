using System.Collections.Generic;
using UnityEngine;
using MyGame.Core;

namespace MyGame.Adapters.Unity
{
    public class PhysicsAdapter : IPhysicsDriver
    {
        private Dictionary<string, ItemDefinition> _database;

        public PhysicsAdapter(List<ItemDefinition> items)
        {
            _database = new Dictionary<string, ItemDefinition>();
            foreach (var item in items)
            {
                if (item != null && !_database.ContainsKey(item.itemID))
                {
                    _database.Add(item.itemID, item);
                }
            }
        }

        public SimpleVector3 GetItemSize(string itemID)
        {
            // 1. 查表
            if (_database.TryGetValue(itemID, out ItemDefinition def))
            {
                // 2. 直接回傳數據裡存好的尺寸 (完全不碰 Prefab，也不 Instantiate)
                return new SimpleVector3(def.logicalSize.x, def.logicalSize.y, def.logicalSize.z);
            }

            // 找不到時的預設值
            return new SimpleVector3(1, 1, 1);
        }
    }
}