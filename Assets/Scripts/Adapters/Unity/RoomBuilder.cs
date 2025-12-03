using System.Collections.Generic;
using UnityEngine;
using MyGame.Core;
using ILogger = MyGame.Core.ILogger;


namespace MyGame.Adapters.Unity
{
    public class RoomBuilder : MonoBehaviour
    {
        public List<ItemDefinition> database;
        public List<RoomTheme> themeDatabase; // 👈 新增：拖入你的主題檔
        
        public string themeToBuild = "LivingRoom"; // 👈 指定要生成哪個主題
        // 設定房間大小 (由 Client 決定)
        public Vector3 roomSize = new Vector3(10, 1, 10);

        [ContextMenu("Build Phase 4 (Director)")]
        public void Build()
        {
            foreach (Transform child in transform) DestroyImmediate(child.gameObject);

            ILogger logger = new LoggerAdapter();
            
            // 傳入 item database 和 theme database
            IItemLibrary library = new ItemLibraryAdapter(database, themeDatabase); 

            RoomGenerator generator = new RoomGenerator(logger, library);

            var coreSize = new SimpleVector3(roomSize.x, roomSize.y, roomSize.z);
            var coreCenter = new SimpleVector3(0, 0, 0);
            var roomBounds = new SimpleBounds(coreCenter, coreSize);

            // 👈 呼叫新的 Director 方法
            RoomBlueprint blueprint = generator.GenerateFromTheme(roomBounds, themeToBuild);

            var spawnedMap = BuildFromBlueprint(blueprint);
            ApplyPhysicsSnapping(spawnedMap, blueprint);
        }


        private Dictionary<string, Transform> BuildFromBlueprint(RoomBlueprint bp)
        {
            Dictionary<string, Transform> spawnedMap = new Dictionary<string, Transform>();
            Dictionary<string, ItemDefinition> defMap = new Dictionary<string, ItemDefinition>();
            foreach (var d in database) defMap[d.itemID] = d;

            foreach (var node in bp.nodes)
            {
                if (!defMap.ContainsKey(node.itemID)) continue;

                ItemDefinition def = defMap[node.itemID];
                GameObject go = Instantiate(def.prefab);
                go.name = node.instanceID;

                // 先設定 X, Z，Y 暫時設為 0
                Vector3 pos = new Vector3(node.position.x, 0, node.position.z);
                
                if (!string.IsNullOrEmpty(node.parentID) && spawnedMap.ContainsKey(node.parentID))
                {
                    go.transform.SetParent(spawnedMap[node.parentID]);
                    go.transform.localPosition = pos; 
                }
                else
                {
                    go.transform.SetParent(this.transform);
                    go.transform.position = pos + transform.position;
                }
                
                spawnedMap[node.instanceID] = go.transform;
            }
            return spawnedMap;
        }

        // --- 新增：物理貼合邏輯 ---
        private void ApplyPhysicsSnapping(Dictionary<string, Transform> spawnedMap, RoomBlueprint bp)
        {
            // 強制刷新一次物理狀態，確保 Collider 位置更新
            Physics.SyncTransforms();

            foreach (var node in bp.nodes)
            {
                // 只處理有父物件的 (因為根物件通常放地板，或是由 Blueprint 決定絕對座標)
                if (!string.IsNullOrEmpty(node.parentID))
                {
                    if (spawnedMap.TryGetValue(node.instanceID, out Transform child) &&
                        spawnedMap.TryGetValue(node.parentID, out Transform parent))
                    {
                        SnapChildToParentSurface(child, parent);
                    }
                }
            }
        }

        private void SnapChildToParentSurface(Transform child, Transform parent)
        {
            // 1. 取得父物件的頂部高度 (世界座標)
            float parentTopY = parent.position.y;
            Collider parentCol = parent.GetComponentInChildren<Collider>();
            if (parentCol != null)
            {
                parentTopY = parentCol.bounds.max.y;
            }

            // 2. 取得子物件的底部偏移 (Pivot 到底部的距離)
            float childBottomOffset = 0f;
            Collider childCol = child.GetComponentInChildren<Collider>();
            if (childCol != null)
            {
                // 計算 Pivot(Position) 到 Bounds 底部的距離
                childBottomOffset = child.position.y - childCol.bounds.min.y;
            }

            // 3. 計算目標 Y 座標 (世界座標)
            // 目標位置 = 父頂部 + 子底部偏移
            float targetWorldY = parentTopY + childBottomOffset;

            // 4. 設定
            Vector3 finalPos = child.position;
            finalPos.y = targetWorldY;
            child.position = finalPos;
        }

        // 👇 加入這段視覺化程式碼
        void OnDrawGizmos()
        {
            if (transform.childCount == 0) return;

            foreach (Transform child in transform) // 遍歷桌子
            {
                // 畫出桌子的邏輯邊界 (黃色)
                DrawGizmosForID(child, Color.yellow);

                foreach (Transform grandChild in child) // 遍歷杯子
                {
                    // 畫出杯子的邏輯邊界 (紅色)
                    DrawGizmosForID(grandChild, Color.red);
                }
            }
        }

        void DrawGizmosForID(Transform t, Color color)
        {
            // 嘗試從名字 "Cup_xxxx" 抓出 "Cup"
            string id = t.name.Split('_')[0];
            
            // 去資料庫查這個 ID 的數據
            ItemDefinition def = database.Find(d => d.itemID == id);
            if (def != null)
            {
                Gizmos.color = color;
                // 畫出程式以為的大小
                Gizmos.DrawWireCube(t.position, def.logicalSize);
                
                // 畫出程式使用的「散佈間距」 (綠色圈圈)
                // 假設你在 ItemContainer 裡是用 size.x * 1.2f
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(t.position, def.logicalSize.x * 1.2f * 0.5f); 
            }
        }
    }
}