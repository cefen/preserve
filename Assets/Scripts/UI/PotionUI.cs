using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Charge.Player;
using Charge.Items;
using UnityEngine.Rendering;

namespace Charge.UI
{
    public class PotionUI : MonoBehaviour
    {
        public PotionInventory inventory;
        
        [Header("槽位")]
        public Image[] slotImages;  // 药水图片
        public Image[] slotBackgrounds;  // 背景，用来区分稀有度
        public TMP_Text[] slotTexts; // 用来显示按键 1, 2, 3

        void OnEnable()
        {
            if (inventory != null)
                inventory.OnPotionListChanged += UpdateUI;
            UpdateUI();
        }

        void OnDisable()
        {
            if (inventory != null)
                inventory.OnPotionListChanged -= UpdateUI;
        }

        void UpdateUI()
        {
            var potions = inventory.GetPotions();

            for (int i = 0; i < slotImages.Length; i++)
            {
                if (i < potions.Count && potions[i] != null)
                {
                    if (potions[i].icon != null)
                    {
                        slotImages[i].sprite = potions[i].icon;
                        slotImages[i].enabled = true;
                        slotImages[i].color = Color.white; // 防止改变药水图片颜色
                    }

                    // 根据稀有度设置背景颜色
                    if (slotBackgrounds != null && i < slotBackgrounds.Length && slotBackgrounds[i] != null)
                    {
                        switch (potions[i].potionRarity)
                        {
                            case PotionRarity.Common: 
                                slotBackgrounds[i].color = new Color(0.4f, 0.4f, 0.4f, 1f); // 灰色
                                break;
                            case PotionRarity.Rare:   
                                slotBackgrounds[i].color = new Color(0.2f, 0.5f, 1f, 1f);   // 蓝色
                                break;
                            case PotionRarity.Epic:   
                                slotBackgrounds[i].color = new Color(1f, 0.8f, 0.2f, 1f);  // 金色
                                break;
                        }
                    }

                }
                else
                {
                    // 没药水：半透明/变暗
                    slotImages[i].sprite = null;
                    slotImages[i].enabled = false;
                    if (slotBackgrounds != null && i < slotBackgrounds.Length && slotBackgrounds[i] != null)
                    {
                        slotBackgrounds[i].color = new Color(0.2f, 0.2f, 0.2f, 0.5f); // 默认的暗色背景
                    }
                }
            }
        }
    }
}