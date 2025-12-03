using System.Collections.Generic;
using MyGame.Core;

namespace MyGame.Core
{
    public class RoomGenerator
    {
        private RuleGenerator _ruleGen; // 👈 持有生成器
        private readonly ILogger _logger;
        private readonly IItemLibrary _library; // 👈 新增

        // 建構子注入 Library
        public RoomGenerator(ILogger logger, IItemLibrary library)
        {
            _logger = logger;
            _library = library;
            _ruleGen = new RuleGenerator(); // 👈 初始化
        }

        // 這是 Director 的入口
        public RoomBlueprint GenerateFromTheme(SimpleBounds roomBounds, string themeID)
        {
            _logger.Log($"Director: 開始根據主題 '{themeID}' 生成...");
            var bp = new RoomBlueprint();

            // 1. 讀取通告單 (從 Config 讀，而不是寫死在 Code 裡)
            List<string> itemsToPlace = _library.GetItemsInTheme(themeID);

            // 🔍 Debug 1: 檢查有沒有撈到清單
            _logger.Log($"[Debug] 找到 {itemsToPlace.Count} 個物品要生成"); 

            if (itemsToPlace.Count == 0)
            {
                _logger.LogWarning($"主題清單是空的！請檢查 ThemeID: {themeID} 是否設定正確？");
                return bp;
            }

            // 2. 自動佈局 (Auto Layout)
            // 將這些物品交給遞迴切割器
            IContainer rootContainer = CreateAutoSplitLayout(itemsToPlace);

            // 3. 執行生成
            bp.nodes = rootContainer.Resolve(roomBounds, null);

            // 🔍 Debug 2: 檢查最後生成了幾個節點
            _logger.Log($"[Debug] 最終生成了 {bp.nodes.Count} 個節點");

            return bp;
        }

        // 👇 這就是 "自動導演" 的核心邏輯
        // 它會把一份清單 [A, B, C, D] 變成一棵樹
        private IContainer CreateAutoSplitLayout(List<string> items)
        {
            // 終止條件：如果只剩一個物品，就直接建立 ItemContainer
            if (items.Count == 1)
            {
                return new ItemContainer(items[0], themeID, _library, _ruleGen);
            }

            // 遞迴步驟：
            // 把清單切成兩半 (例如 4個 切成 2個 + 2個)
            int mid = items.Count / 2;
            List<string> leftItems = items.GetRange(0, mid);
            List<string> rightItems = items.GetRange(mid, items.Count - mid);

            // 建立左子樹和右子樹
            IContainer leftChild = CreateAutoSplitLayout(leftItems);
            IContainer rightChild = CreateAutoSplitLayout(rightItems);

            // 隨機決定切直的還是切橫的 (增加變化性)
            // 注意：這裡應該注入一個 Random，為了簡化先用 System.Random
            bool splitVertical = new System.Random().Next(2) == 0; 

            // 回傳組合容器
            return new SplitContainer(leftChild, rightChild, splitVertical);
        }
    

        // [舊的] 堆疊測試 (為了相容性，我們簡單回傳空藍圖或保留舊邏輯但移除 driver 呼叫)
        public RoomBlueprint GenerateStackDemo() 
        {
            // 這裡原本有用到 driver.GetItemSize，現在先為了編譯通過而拿掉
            // 因為重點是下面的 GenerateContainerDemo
            return new RoomBlueprint(); 
        }

        // [新的] 容器測試
        public RoomBlueprint GenerateContainerDemo(SimpleBounds roomBounds)
        {
            _logger.Log("開始容器生成測試 (含約束檢查)...");
            var bp = new RoomBlueprint();

            // 傳入 _library 給容器
            IContainer leftItem = new ItemContainer("Table", _library);
            IContainer rightItem = new ItemContainer("Table", _library);

            IContainer rootContainer = new SplitContainer(leftItem, rightItem, true);

            bp.nodes = rootContainer.Resolve(roomBounds, null);
            return bp;
        }
    }
}