using System.Collections.Generic;
using UnityEngine;
using Charge.Combat;
using Charge.Stats;

namespace Charge.UI
{
    public class PlayerStatusUIManager : MonoBehaviour
    {
        [Header("引用")]
        public Transform statusContainer;    // 拖入 StatusPanel
        public GameObject iconPrefab;        // 拖入刚才做的 StatusIcon 预制体
        public StatusEffectManager playerStatusManager; // 拖入玩家，自动获取

        // 用来记录当前 UI 上的图标，方便刷新
        private Dictionary<StatusEffectData, StatusIconUI> _activeIcons = new Dictionary<StatusEffectData, StatusIconUI>();

        void Update()
        {
            if (playerStatusManager == null) return;

            var activeStatuses = playerStatusManager.GetActiveStatuses();

            // 1. 处理已经被移除的状态（销毁图标）
            List<StatusEffectData> toRemove = new List<StatusEffectData>();
            foreach (var kvp in _activeIcons)
            {
                bool stillActive = activeStatuses.Exists(s => s.data == kvp.Key);
                if (!stillActive)
                {
                    Destroy(kvp.Value.gameObject);
                    toRemove.Add(kvp.Key);
                }
            }
            foreach (var key in toRemove) _activeIcons.Remove(key);

            // 2. 处理新增的状态 和 更新持续时间
            foreach (var status in activeStatuses)
            {
                if (!_activeIcons.ContainsKey(status.data))
                {
                    // 新增状态，生成图标
                    GameObject iconObj = Instantiate(iconPrefab, statusContainer);
                    StatusIconUI iconUI = iconObj.GetComponent<StatusIconUI>();
                    
                    // 拼接提示内容（带富文本颜色）
                    string desc = $"<b><color=#FF5555>{status.data.statusName}</color></b>\n{status.data.description}";
                    iconUI.Setup(status.data.icon, desc);
                    
                    _activeIcons.Add(status.data, iconUI);
                }

                // 每帧刷新持续时间
                _activeIcons[status.data].UpdateDuration(status.currentDuration);
            }
        }
    }
}