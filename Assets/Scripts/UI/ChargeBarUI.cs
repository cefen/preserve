using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Charge.Player;

namespace Charge.UI
{
    public class ChargeBarUI : MonoBehaviour 
    {
        [Header("数据源")]
        [Tooltip("玩家的蓄力攻击组件")]
        public PlayerChargeAttack attack;

        [Header("UI 元素")]
        [Tooltip("进度条的填充层 Image")]
        public Image fillImage;

        [Tooltip("显示强度数值的文字")]
        public TMP_Text intensityText;

        [Header("颜色")]
        [Tooltip("蓄力初色")]
        public Color startColor = new Color(0.3f, 0.6f, 1f);   // 淡蓝色

        [Tooltip("蓄力满色")]
        public Color endColor = new Color(1f, 0.85f, 0.2f);      // 金色


        // 订阅&取消事件
        // OnEnable 每次组件被启用时调用
        void OnEnable() 
        {
            if (attack != null)    
                attack.OnIntensityChanged += UpdateUI;
        }

        void OnDisable() 
        {
            if (attack != null)
                attack.OnIntensityChanged -= UpdateUI;
        }

        // 事件实现
        void UpdateUI(float current, float peak)
        {
            float ratio = peak > 0f ? current / peak : 0f;

            if (fillImage != null)
                fillImage.fillAmount = ratio;

            if (intensityText != null)
                intensityText.text = $"{Mathf.RoundToInt(current)} / {Mathf.RoundToInt(peak)}";

            if (fillImage != null)
            {
                fillImage.color = Color.Lerp(startColor, endColor, ratio);
            }
        }
    }
}