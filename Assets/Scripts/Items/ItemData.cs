// ItemData.cs
// 作用：描述一个道具的数据。用 ScriptableObject，可以在 Project 里创建为资源文件。

using UnityEngine;
using Charge.Stats;   // StatModifier、StatType

namespace Charge.Items
{
    // 新增：药水稀有度枚举
    public enum PotionRarity
    {
        Common, // 普通
        Rare,   // 罕见
        Epic    // 稀有
    }

    [CreateAssetMenu(menuName = "preserve/Item", fileName = "NewItem")]
    public class ItemData : ScriptableObject
    {
        // ==================== 基本信息 ====================
        [Header("基本信息")]
        [Tooltip("道具名称（显示给玩家看）")]
        public string itemName = "未命名道具";

        [Tooltip("道具描述（拾取时显示）")]
        [TextArea(2, 4)]   // 多行文本框，2~4 行
        public string description = "";

        [Tooltip("掉落时的图标（暂时可以留空）")]
        public Sprite icon;

        [Tooltip("掉落物的颜色（用于简单区分）")]
        public Color pickupColor = Color.yellow;

        // ==================== 属性修改 ====================
        [Header("属性修改（可填多条）")]
        [Tooltip("这个道具给玩家带来的属性变化")]
        public StatModifier[] modifiers;

        // ==================== 回血效果 ====================
        [Header("瞬时效果")]
        [Tooltip("拾取时立刻回复多少血量（填 0 表示不回血）")]
        public bool isHealPercent = false;
        public float healAmount = 0f;

        // ==================== 药水 ================
        [Header("药水专属")]
        [Tooltip("药水稀有度(只有药水生效)")]
        public bool isPotion = false;
        public PotionRarity potionRarity = PotionRarity.Common;

        [Tooltip("如果是药水，按下按键后多久生效（秒）")]
        public float potionUseDelay = 0.5f;
        
    }
}