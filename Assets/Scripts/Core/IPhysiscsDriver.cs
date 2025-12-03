using System.Numerics; // 注意：Core層用 System.Numerics 或自定義 Vector3，這裡為求方便與Unity對接，我們暫用簡單結構

namespace MyGame.Core
{
    public interface IPhysicsDriver
    {
        // 取得物件的尺寸 (長寬高)
        SimpleVector3 GetItemSize(string itemID);
    }
}