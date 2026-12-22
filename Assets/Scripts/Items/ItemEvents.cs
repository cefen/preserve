// ItemEvents.cs
// 作用：全局道具事件中转站。
// 用于解耦"拾取道具"和"UI显示"——双方都不需要知道对方的存在。

using System;

namespace Charge.Items
{
    /// <summary>
    /// 全局静态事件。任何地方都能订阅/广播。
    /// </summary>
    public static class ItemEvents
    {
        /// <summary>道具被拾取时触发。</summary>
        public static event Action<ItemData> OnItemPicked;

        /// <summary>广播"道具被拾取"。只有 ItemPickup 会调用。</summary>
        public static void RaiseItemPicked(ItemData item)
        {
            OnItemPicked?.Invoke(item);
        }
    }
}