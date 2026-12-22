// RunData.cs
// 作用：跨场景保存当前这一局的永久数据。

using System.Collections.Generic;
using Charge.Stats;

namespace Charge.Core
{
    public static class RunData
    {
        // 存储玩家通过宝箱获得的永久属性修改器
        public static List<StatModifier> PermanentModifiers = new List<StatModifier>();

        // 存储上一关结束时的血量（-1 表示新开一局，需要满血）
        public static float SavedHealth = -1f;
        
        // 存储上一关的最大血量（用于按比例恢复）
        public static float SavedMaxHealth = -1f;

        // 当玩家死亡或重新开始时，清空局内数据
        public static void ClearData()
        {
            PermanentModifiers.Clear();
            SavedHealth = -1f;
            SavedMaxHealth = -1f;
        }
    }
}