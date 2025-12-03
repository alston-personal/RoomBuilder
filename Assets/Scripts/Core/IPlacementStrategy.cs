using System.Collections.Generic;

namespace MyGame.Core
{
    // 所有的擺放邏輯都要遵守這個規則
    public interface IPlacementStrategy
    {
        /// <summary>
        /// 計算並產生節點清單
        /// </summary>
        /// <param name="parentID">父物件是誰</param>
        /// <param name="itemID">要放什麼東西</param>
        /// <param name="count">要放幾個</param>
        /// <returns>產生出來的 PropNode 列表</returns>
        List<PropNode> Generate(string parentID, string itemID, int count);
    }
}