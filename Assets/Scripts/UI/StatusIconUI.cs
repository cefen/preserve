using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using Charge.Stats;

namespace Charge.UI
{
    public class StatusIconUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("UI 引用")]
        public Image iconImage;
        public TMP_Text durationText;

        private string _tooltipContent; // 缓存的提示内容

        // 设置图标（供状态和能力卡共用）
        public void Setup(Sprite icon, string tooltipText)
        {
            if (iconImage != null) iconImage.sprite = icon;
            _tooltipContent = tooltipText;

            if (durationText != null)
                durationText.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (TooltipUI.Instance != null)
            {
                TooltipUI.Instance.Hide();
            }
        }

        // 刷新持续时间（只有状态才需要，能力卡传 -1 即可）
        public void UpdateDuration(float currentDuration)
        {
            if (durationText == null) return;

            if (currentDuration > 0)
            {
                durationText.gameObject.SetActive(true);
                durationText.text = Mathf.Ceil(currentDuration).ToString() + "s";
            }
            else
            {
                durationText.gameObject.SetActive(false);
            }
        }

        // 鼠标悬停进入
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (TooltipUI.Instance != null && !string.IsNullOrEmpty(_tooltipContent))
            {
                TooltipUI.Instance.Show(_tooltipContent);
            }
        }

        // 鼠标悬停离开  
        public void OnPointerExit(PointerEventData eventData)
        {
            if (TooltipUI.Instance != null)
            {
                TooltipUI.Instance.Hide();
            }
        }

        public void UpdateTooltip(string newContent)
        {
            _tooltipContent = newContent;
        }

        // 设置下方显示的文本（名称、等级或持续时间）
        public void SetText(string text)
        {
            if (durationText != null)
            {
                durationText.gameObject.SetActive(true);
                durationText.text = text;
            }
        }
    }
}