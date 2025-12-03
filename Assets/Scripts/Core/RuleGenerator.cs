using System.Collections.Generic;

namespace MyGame.Core
{
    // 這是專門負責 "填表" 的大腦
    public class RuleGenerator
    {
        // 輸入：現在是什麼主題？我是什麼物品？
        // 輸出：那我應該產生什麼規則？
        public List<CoreGenerationRule> GenerateRules(string themeID, string hostItemID, string hostTag)
        {
            var rules = new List<CoreGenerationRule>();

            // ---------------------------------------------------------
            // 這裡就是你可以用 Code、用亂數、甚至接 AI 的地方
            // 目前我們先寫死 (Hardcode) 邏輯，但這是寫在 Code 裡，不是 Asset 裡
            // ---------------------------------------------------------

            // 範例邏輯：如果是 "LivingRoom" 主題
            if (themeID == "LivingRoom")
            {
                // 如果我是 "Table" (或任何有 Surface 標籤的東西)
                if (hostItemID == "Table" || hostTag == "Surface")
                {
                    // 動態產生一條規則：桌上要有杯子
                    rules.Add(new CoreGenerationRule
                    {
                        useTag = true,
                        targetIDorTag = "Small_Prop", // 指定標籤，不要指定 ID
                        type = CorePlacementType.Scatter,
                        
                        // 這裡可以使用密度 (Phase 5 的概念)
                        // 我們暫時用數量
                        minCount = 2,
                        maxCount = 5,
                        probability = 1.0f,
                        radius = 0.4f 
                    });
                }
            }

            // 範例邏輯：如果是 "Warehouse" (倉庫) 主題
            if (themeID == "Warehouse")
            {
                if (hostItemID == "Table")
                {
                    // 倉庫的桌子應該是堆滿箱子，而不是杯子
                    rules.Add(new CoreGenerationRule
                    {
                        useTag = false,
                        targetIDorTag = "Box",
                        type = CorePlacementType.Stack, // 堆疊策略
                        minCount = 5,
                        maxCount = 10,
                        probability = 1.0f
                    });
                }
            }

            return rules;
        }
    }
}