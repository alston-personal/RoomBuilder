using System;
using System.Collections.Generic;

namespace MyGame.Core
{
    public class RandomScatterStrategy : IPlacementStrategy
    {
        private readonly System.Random _random;
        private readonly float _radius;      // 放置範圍 (桌子半徑)
        private readonly float _minSpacing;  // 最小間距 (杯子寬度 + 縫隙)
        private readonly int _maxAttempts;   // 最大嘗試次數 (避免塞滿了還一直算，導致當機)

        // 建構子加入 minSpacing
        public RandomScatterStrategy(float radius, float minSpacing)
        {
            _random = new System.Random();
            _radius = radius;
            _minSpacing = minSpacing;
            _maxAttempts = 10; // 每個物品試 10 次，塞不進去就算了
        }

        public List<PropNode> Generate(string parentID, string itemID, int count)
        {
            var result = new List<PropNode>();
            
            // 用來暫存已經確定的位置，用做比對
            var allocatedPoints = new List<SimpleVector3>();

            for (int i = 0; i < count; i++)
            {
                // --- 開始試錯迴圈 ---
                for (int attempt = 0; attempt < _maxAttempts; attempt++)
                {
                    // 1. 隨機選點
                    float randomX = (float)(_random.NextDouble() * (_radius * 2) - _radius);
                    float randomZ = (float)(_random.NextDouble() * (_radius * 2) - _radius);
                    var candidatePos = new SimpleVector3(randomX, 0, randomZ);

                    // 2. 檢查是否合法 (有沒有跟之前的太近?)
                    if (IsPositionValid(candidatePos, allocatedPoints))
                    {
                        // 3. 合法！加入結果
                        var node = new PropNode
                        {
                            instanceID = $"{itemID}_{Guid.NewGuid().ToString().Substring(0, 5)}",
                            itemID = itemID,
                            parentID = parentID,
                            position = candidatePos,
                            rotation = SimpleVector3.Zero
                        };
                        result.Add(node);
                        
                        // 記住這個位置
                        allocatedPoints.Add(candidatePos);
                        
                        // 跳出試錯迴圈，繼續生下一個杯子
                        break; 
                    }
                    
                    // 如果不合法，迴圈會繼續 (attempt++)，重選一次
                }
            }

            return result;
        }

        // 簡單的距離檢查函數
        private bool IsPositionValid(SimpleVector3 candidate, List<SimpleVector3> others)
        {
            foreach (var other in others)
            {
                // 計算平面距離 (只看 X 和 Z)
                float dx = candidate.x - other.x;
                float dz = candidate.z - other.z;
                float distSq = dx * dx + dz * dz; // 用平方距離比較比較快，不用開根號

                // 如果距離小於最小間距，就是重疊了
                if (distSq < _minSpacing * _minSpacing)
                {
                    return false; // 重疊！
                }
            }
            return true; // 沒重疊
        }
    }
}