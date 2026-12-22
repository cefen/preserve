using System.Collections.Generic;
using UnityEngine;
using Charge.Player;
using Charge.Items;
using Charge.Core;

namespace Charge.UI
{
    public class PlayerAbilityUIManager : MonoBehaviour
    {
        [Header("引用")]
        public Transform abilityContainer;
        public GameObject iconPrefab;
        public PlayerAbilityManager abilityManager;

        // 用来记录当前 UI 上的图标
        private Dictionary<AbilityData, StatusIconUI> _activeIcons = new Dictionary<AbilityData, StatusIconUI>();

        void OnEnable()
        {
            if (abilityManager != null)
                abilityManager.OnAbilityListChanged += RefreshUI;
            
            RefreshUI(); // 开局刷新一次
        }

        void OnDisable()
        {
            if (abilityManager != null)
                abilityManager.OnAbilityListChanged -= RefreshUI;
        }

        // 能力卡没有倒计时，只需要在“获得新卡”或“卡牌升级”时刷新一次即可
        void RefreshUI()
        {
            if (abilityManager == null || iconPrefab == null) return;

            var abilities = abilityManager.GetActiveAbilities();

            // 1. 处理移除（虽然目前能力通常不移除，但逻辑应保持完整）
            List<AbilityData> toRemove = new List<AbilityData>();
            foreach (var kvp in _activeIcons)
            {
                if (!abilities.Contains(kvp.Key))
                {
                    Destroy(kvp.Value.gameObject);
                    toRemove.Add(kvp.Key);
                }
            }
            foreach (var key in toRemove) _activeIcons.Remove(key);

            // 2. 处理新增和更新
            foreach (var card in abilities)
            {
                // 1. 如果还没生成图标，就生成它
                if (!_activeIcons.ContainsKey(card))
                {
                    GameObject iconObj = Instantiate(iconPrefab, abilityContainer);
                    StatusIconUI iconUI = iconObj.GetComponent<StatusIconUI>();
                    
                    // 初始化图标。提示内容先传空，后面统一更新
                    iconUI.Setup(card.icon, ""); 
                    
                    _activeIcons.Add(card, iconUI);
                }

                // 2. 更新
                int currentLevel = abilityManager.GetAbilityLevel(card);
                
                // 解析动态文本
                string parsedDesc = TextParser.ParseDynamicDescription(card.description, currentLevel);
                
                // 拼接最终提示字符串（显示在 Tooltip）
                string tooltipDesc = $"<b><color=#00FFAA>{card.cardName}</color></b>\n{parsedDesc}";
                _activeIcons[card].UpdateTooltip(tooltipDesc);

                // 让图标下方的文本显示名称或等级
                _activeIcons[card].SetText(card.cardName); 
            }

        }
    }
}