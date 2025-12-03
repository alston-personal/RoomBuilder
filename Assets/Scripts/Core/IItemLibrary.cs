using System.Collections.Generic;

namespace MyGame.Core
{
    public enum CorePlacementType { Fixed, Scatter, Stack }

    public struct CoreGenerationRule
    {
        public bool useTag;          // 👈 新增
        public string targetIDorTag; // 👈 修改名稱
        public CorePlacementType type;
        public int minCount;
        public int maxCount;
        public float probability;
        public SimpleVector3 offset;
        public float radius;
    }

    public interface IItemLibrary
    {
        SimpleVector3 GetMinBounds(string itemID);
        List<CoreGenerationRule> GetRules(string itemID);
        SimpleVector3 GetItemSize(string itemID);

        // 👈 新增：給我一個 Tag，我隨機吐一個 ItemID 給你
        string GetRandomItemIDByTag(string tag);
        // 👈 新增：查主題
        List<string> GetItemsInTheme(string themeID);

    }
}