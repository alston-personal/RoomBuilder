using System;
using System.Collections.Generic;

namespace MyGame.Core
{
    // ==========================================
    // 1. 葉容器 (負責生成物品，包含規則檢測與遞迴生成子物件)
    // ==========================================
    public class ItemContainer : IContainer
    {
        private string _itemID;
        private IItemLibrary _library;
        private RuleGenerator _ruleGen; // 👈 注入規則生成器
        private string _currentTheme;   // 👈 記得要傳入現在的主題        

        public ItemContainer(string itemID, IItemLibrary library)
        {
            _itemID = itemID;
            _currentTheme = theme;
            _library = library;
            _ruleGen = ruleGen;
        }

        public List<PropNode> Resolve(SimpleBounds bounds, string parentID)
        {
            // ------------------------------------------------
            // Phase 3: 空間約束檢查 (Constraints Check)
            // ------------------------------------------------
            SimpleVector3 minReq = _library != null ? _library.GetMinBounds(_itemID) : new SimpleVector3(0, 0, 0);

            // 這裡只檢查 X 和 Z (平面空間)，忽略 Y 軸高度限制
            bool fitsX = bounds.size.x >= minReq.x;
            bool fitsZ = bounds.size.z >= minReq.z;

            // 如果空間太小，拒絕生成 (回傳空清單)
            // 未來這裡可以加入 Fallback 邏輯 (嘗試生成更小的物件)
            if (!fitsX || !fitsZ)
            {
                return new List<PropNode>();
            }

            // ------------------------------------------------
            // Phase 1 & 2: 生成自己 (Self Generation)
            // ------------------------------------------------
            var resultList = new List<PropNode>();
            string myInstanceID = $"{_itemID}_{Guid.NewGuid().ToString().Substring(0, 4)}";

            var myNode = new PropNode
            {
                instanceID = myInstanceID,
                itemID = _itemID,
                parentID = parentID,
                position = bounds.center,
                rotation = SimpleVector3.Zero
            };
            resultList.Add(myNode);

            // ==========================================
            // 改動這裡：不再從 library 讀死資料，而是動態請求
            // ==========================================
            
            // 1. 先查一下自己的 Tag (方便生成器判斷)
            // (假設 Library 有提供 GetTag 方法，若無可暫時傳 null)
            string myTag = "Surface"; // 暫時寫死或擴充 Library 查詢

            // 2. 呼叫 Function 取得規則
            var rules = _ruleGen.GenerateRules(_currentTheme, _itemID, myTag);

            // 3. 執行規則 (後面的邏輯完全不用變！)
            foreach (var rule in rules)
            {
                // ... (原有的生成邏輯：機率、數量、Tag解析、策略執行) ...
            }

            return resultList;        }
    }

    // ==========================================
    // 2. 切分容器 (負責切空間，Phase 2 的邏輯)
    // ==========================================
    public class SplitContainer : IContainer
    {
        private IContainer _childA;
        private IContainer _childB;
        private bool _splitVertical; // true=切左右, false=切前後

        public SplitContainer(IContainer childA, IContainer childB, bool splitVertical)
        {
            _childA = childA;
            _childB = childB;
            _splitVertical = splitVertical;
        }

        public List<PropNode> Resolve(SimpleBounds bounds, string parentID)
        {
            var result = new List<PropNode>();

            SimpleBounds boundsA, boundsB;
            SimpleVector3 originalSize = bounds.size;
            SimpleVector3 originalCenter = bounds.center;

            if (_splitVertical) // 切 X 軸 (左右分)
            {
                float halfWidth = originalSize.x / 2;

                // 左邊區域
                boundsA = new SimpleBounds(
                    new SimpleVector3(originalCenter.x - halfWidth / 2, originalCenter.y, originalCenter.z),
                    new SimpleVector3(halfWidth, originalSize.y, originalSize.z)
                );

                // 右邊區域
                boundsB = new SimpleBounds(
                    new SimpleVector3(originalCenter.x + halfWidth / 2, originalCenter.y, originalCenter.z),
                    new SimpleVector3(halfWidth, originalSize.y, originalSize.z)
                );
            }
            else // 切 Z 軸 (前後分)
            {
                float halfDepth = originalSize.z / 2;

                // 前面區域
                boundsA = new SimpleBounds(
                    new SimpleVector3(originalCenter.x, originalCenter.y, originalCenter.z - halfDepth / 2),
                    new SimpleVector3(originalSize.x, originalSize.y, halfDepth)
                );

                // 後面區域
                boundsB = new SimpleBounds(
                    new SimpleVector3(originalCenter.x, originalCenter.y, originalCenter.z + halfDepth / 2),
                    new SimpleVector3(originalSize.x, originalSize.y, halfDepth)
                );
            }

            // 遞迴呼叫
            result.AddRange(_childA.Resolve(boundsA, parentID));
            result.AddRange(_childB.Resolve(boundsB, parentID));

            return result;
        }
    }
}