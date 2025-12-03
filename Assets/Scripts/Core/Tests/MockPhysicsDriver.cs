using System.Collections.Generic;

namespace MyGame.Core.Tests
{
    // 這是一個 "假的" 物理驅動，完全不依賴 Unity
    public class MockPhysicsDriver : IPhysicsDriver
    {
        // 用一個簡單的字典來當資料庫
        private Dictionary<string, SimpleVector3> _fakeData;

        public MockPhysicsDriver()
        {
            _fakeData = new Dictionary<string, SimpleVector3>();
            // 手動定義資料，或者從 JSON/Excel 讀取
            _fakeData.Add("Table", new SimpleVector3(1.0f, 1.0f, 1.0f));
            _fakeData.Add("Cup", new SimpleVector3(0.2f, 0.2f, 0.2f));
        }

        public SimpleVector3 GetItemSize(string itemID)
        {
            if (_fakeData.ContainsKey(itemID))
                return _fakeData[itemID];
            return new SimpleVector3(1, 1, 1);
        }
    }
}