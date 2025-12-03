using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Adapters.Unity
{
    public enum PlacementType
    {
        Fixed,
        Scatter,
        Stack
    }

    [System.Serializable]
    public struct GenerationRule
    {
        [Header("目標設定")]
        public bool useTag;           // 👈 新增：開關 (要不要用 Tag?)
        public string targetIDorTag;  // 👈 修改：原本叫 targetItemID，現在改這個名字比較準確

        [Header("擺放方式")]
        public PlacementType type;

        [Header("數量控制")]
        public int minCount;
        public int maxCount;
        [Range(0f, 1f)]
        public float probability;

        [Header("參數")]
        public Vector3 offset;
        public float radius;
    }

    [CreateAssetMenu(menuName = "PCG/ItemDefinition")]
    public class ItemDefinition : ScriptableObject
    {
        public string itemID;
        public GameObject prefab;

        [Header("分類標籤")] 
        public string categoryTag; // 👈 新增：這個物品屬於哪一類？ (例如 "Small_Prop")

        [Header("邏輯數據")]
        public Vector3 logicalSize = Vector3.one;

        [Header("生成限制")]
        public Vector3 minBounds = Vector3.one;

        [Header("生成邏輯")]
        public List<GenerationRule> rules; 
    }
}