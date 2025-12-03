using System.Collections.Generic;
using UnityEngine;

namespace MyGame.Adapters.Unity
{
    [CreateAssetMenu(menuName = "PCG/RoomTheme")]
    public class RoomTheme : ScriptableObject
    {
        public string themeID; // 例如 "LivingRoom"
        
        [Header("核心家具清單 (種子)")]
        // 導演只管大項目，剩下的細節(杯子)由家具自己決定
        public List<string> requiredItems; 
    }
}