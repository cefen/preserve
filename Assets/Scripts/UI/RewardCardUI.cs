using TMPro;
using UnityEngine.UI;
using Charge.Items;
using UnityEngine;
using Charge.Core;

namespace Charge.UI
{
    public class RewardCardUI : MonoBehaviour
    {
        public TMP_Text nameText; // 名字
        public TMP_Text descText; // 描述
        public Button button;
        public Image iconImage;

        public Image backgroundImage; // 用于区分能力卡和数值卡的背景框

        private object _myData;
        private ChestUI _parentUI;

        // 初始化卡片信息
        public void Setup(object data, ChestUI parentUI)
        {
            _myData = data;
            _parentUI = parentUI;

            // 1. 分别读取名字、描述和图标
            string itemName = "";
            string itemDesc = "";
            Sprite itemIcon = null;

            if (data is ItemData item)
            {
                itemName = item.itemName;
                itemDesc = item.description;
                itemIcon = item.icon;
                if (backgroundImage != null) backgroundImage.color = new Color(0.2f, 0.2f, 0.2f, 0.9f); // 数值卡用深灰色底
            }
            else if (data is AbilityData ability)
            {
                itemName = $"[能力] {ability.cardName}"; // 加点前缀区分
                itemDesc = TextParser.ParseDynamicDescription(ability.description, 1);  // 选卡时默认显示Lv1的数值
                itemIcon = ability.icon;
                if (backgroundImage != null) backgroundImage.color = new Color(0.4f, 0.2f, 0.1f, 0.9f); // 能力卡用暗金色底
            }

            nameText.text = itemName;
            descText.text = itemDesc;

            if (iconImage != null)
            {
                if (itemIcon != null) { iconImage.sprite = itemIcon; iconImage.color = Color.white; }
                else { iconImage.sprite = null; iconImage.color = new Color(1, 1, 1, 0); }
            }

            button.onClick.RemoveAllListeners();    
            button.onClick.AddListener(OnCardClicked);
        }
        

        void OnCardClicked()
        {
            _parentUI.OnCardSelected(_myData);
        }
    }
}