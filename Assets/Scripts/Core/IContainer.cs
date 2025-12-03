using System.Collections.Generic;

namespace MyGame.Core
{
    public interface IContainer
    {
        // 核心方法：給我一個空間，我告訴你這個空間裡要放什麼 (PropNode)
        List<PropNode> Resolve(SimpleBounds bounds, string parentID);
    }
}