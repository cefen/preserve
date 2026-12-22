using UnityEngine;
using UnityEngine.EventSystems; // 必须引入这个命名空间才能用悬停接口
using Charge.Items;
using Charge.Player;

namespace Charge.UI
{
    // 实现 IPointerEnterHandler 和 IPointerExitHandler 接口
    public class PotionSlotHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("配置")]
        [Tooltip("拖入场景中的 Player，它身上有 PotionInventory")]
        public PotionInventory inventory;
        
        [Tooltip("当前槽位的索引：Slot1填0，Slot2填1，Slot3填2")]
        public int slotIndex;

        // 鼠标进入时触发
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (inventory == null) return;

            var potions = inventory.GetPotions();
            // Debug.Log("获得药水列表"); OK
            
            // 检查当前槽位是否有药水
            if (slotIndex < potions.Count && potions[slotIndex] != null)
            {
                ItemData potion = potions[slotIndex];
                
                // 拼接显示的文字（支持富文本，用 <b> 加粗名字）
                string text = $"{potion.itemName}\n\n{potion.description}";
                // Debug.Log($"拼接显示文字{text}"); OK 

                Debug.Log($"显示文字: {text}");

                // 调用 TooltipUI 单例显示
                if (TooltipUI.Instance != null)
                {
                    // Debug.Log("调用单例显示");
                    TooltipUI.Instance.Show(text);
                }
            }
        }

        // 鼠标离开时触发
        public void OnPointerExit(PointerEventData eventData)
        {
            if (TooltipUI.Instance != null)
            {
                TooltipUI.Instance.Hide();
            }
        }
    }
}