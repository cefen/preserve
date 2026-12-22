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
        public Transform abilityContainer;      // 拖入 AbilityPanel
        public GameObject iconPrefab;           // ⭐ 直接复用 StatusIcon 预制体！
        public PlayerAbilityManager abilityManager; // 拖入 Player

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

        // 因为能力卡没有倒计时，我们只需要在“获得新卡”或“卡牌升级”时刷新一次即可
        void RefreshUI()
        {
            if (abilityManager == null || iconPrefab == null) return;

            var abilities = abilityManager.GetActiveAbilities();

            foreach (var card in abilities)
            {
                // 1. 如果还没生成图标，就生成它
                if (!_activeIcons.ContainsKey(card))
                {
                    GameObject iconObj = Instantiate(iconPrefab, abilityContainer);
                    StatusIconUI iconUI = iconObj.GetComponent<StatusIconUI>();
                    _activeIcons.Add(card, iconUI);
                }

                // 关键修复：无论是不是新卡，每一次刷新都把最新的等级算出来，并更新文本！
                int currentLevel = abilityManager.GetAbilityLevel(card);
                
                // 解析动态文本
                string parsedDesc = TextParser.ParseDynamicDescription(card.description, currentLevel);
                
                // 拼接最终字符串
                string desc = $"<b><color=#00FFAA>{card.cardName}</color></b>\n{parsedDesc}";
                
                // 调用 UpdateTooltip 强制覆盖旧文本
                _activeIcons[card].UpdateTooltip(desc);
            }

        }
    }
}