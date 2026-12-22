// 只是一份数据，保存修改记录
using System;

namespace Charge.Stats
{
    public enum ModifierDuration
    {
        LevelOnly,   // 本关卡有效（清怪开宝箱时清除）
        Permanent,   // 永久有效（跨关卡保留）
        Timed        // 限时有效（如 10 秒）
    }

     /// <summary>
    /// 单条属性修改记录。多个 modifier 累加后形成最终属性值。
    /// </summary>
    [Serializable]  // 让unity可以将类的字段显示在Inspector中
    public struct StatModifier
    {
        public StatType statType;

        public float value;

        public bool isPercent;  // 是否是百分比加成

        /// <summary>
        /// 来源标识，用来标记来自什么道具的效果，方便移除
        /// </summary>
        public string sourceId;

        public ModifierDuration durationType;
        public float durationSeconds;   // 若选Timed, 这里就是持续秒数
    }
}