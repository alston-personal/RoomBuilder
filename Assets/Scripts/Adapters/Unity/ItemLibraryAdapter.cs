using System.Collections.Generic;
using System.Linq;
using MyGame.Core;
using Random = System.Random;

namespace MyGame.Adapters.Unity
{
    public class ItemLibraryAdapter : IItemLibrary
    {
        private Dictionary<string, ItemDefinition> _database;
        private Dictionary<string, RoomTheme> _themeDatabase; // 👈 新增主題資料庫
        private Random _random;

        public ItemLibraryAdapter(List<ItemDefinition> items, List<RoomTheme> themes)
        {
            _database = new Dictionary<string, ItemDefinition>();
            _themeDatabase = new Dictionary<string, RoomTheme>(); // Init
            _random = new Random();

            foreach (var item in items)
            {
                if (item != null && !_database.ContainsKey(item.itemID))
                    _database.Add(item.itemID, item);
            }
            // 載入主題
            foreach (var theme in themes) if (theme != null && !_themeDatabase.ContainsKey(theme.themeID)) _themeDatabase.Add(theme.themeID, theme);
        }

        // 👈 實作新介面
        public List<string> GetItemsInTheme(string themeID)
        {
            if (_themeDatabase.TryGetValue(themeID, out RoomTheme theme))
            {
                return new List<string>(theme.requiredItems); // 回傳清單副本
            }
            return new List<string>();
        }

        // 1. 取得最小邊界 (用於空間檢查)
        public SimpleVector3 GetMinBounds(string itemID)
        {
            if (_database.TryGetValue(itemID, out ItemDefinition def))
            {
                return new SimpleVector3(def.minBounds.x, def.minBounds.y, def.minBounds.z);
            }
            return new SimpleVector3(0, 0, 0);
        }

        // 2. 取得規則列表 (用於連鎖反應)
        public List<CoreGenerationRule> GetRules(string itemID)
        {
            var result = new List<CoreGenerationRule>();
            if (_database.TryGetValue(itemID, out ItemDefinition def) && def.rules != null)
            {
                foreach (var r in def.rules)
                {
                    result.Add(new CoreGenerationRule
                    {
                        useTag = r.useTag,
                        targetIDorTag = r.targetIDorTag,
                        type = (CorePlacementType)r.type,
                        minCount = r.minCount,
                        maxCount = r.maxCount,
                        probability = r.probability,
                        offset = new SimpleVector3(r.offset.x, r.offset.y, r.offset.z),
                        radius = r.radius
                    });
                }
            }
            return result;
        }

        // 3. 👇 補上這個缺少的實作：取得物品尺寸 (用於計算散佈間距)
        public SimpleVector3 GetItemSize(string itemID)
        {
            if (_database.TryGetValue(itemID, out ItemDefinition def))
            {
                // 直接讀取我們在設定檔裡算好的 Logical Size
                return new SimpleVector3(def.logicalSize.x, def.logicalSize.y, def.logicalSize.z);
            }
            return new SimpleVector3(1, 1, 1); // 預設值
        }

        // 4. 根據 Tag 隨機取得 ID
        public string GetRandomItemIDByTag(string tag)
        {
            var candidates = _database.Values
                .Where(def => def.categoryTag == tag)
                .Select(def => def.itemID)
                .ToList();

            if (candidates.Count == 0) return null;

            int index = _random.Next(candidates.Count);
            return candidates[index];
        }
    }
}