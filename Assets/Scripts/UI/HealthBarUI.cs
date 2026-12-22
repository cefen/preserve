using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Charge.Player;

namespace Charge.UI
{
    public class HealthBarUI : MonoBehaviour 
    {
        public PlayerHealth health;
        public Image fillImage;
        public TMP_Text healthText;
        
        [Header("护盾显示")]
        public Image shieldFillImage; 

        [Header("配置")]
        [Tooltip("血条满血时的总宽度（像素）")]
        public float maxBarWidth = 400f; 

        public Color healthyColor = new Color(0.3f, 0.9f, 0.3f);
        public Color dangerColor = new Color(1f, 0.2f, 0.2f);
        [Range(0f, 1f)] public float dangerThreshold = 0.3f;

        void OnEnable() 
        {
            if (health != null)
            {
                health.OnHealthChanged += UpdateUI;
                health.OnShieldChanged += UpdateShieldUI; 
            }
        }

        void OnDisable() 
        {
            if (health != null)
            {
                health.OnHealthChanged -= UpdateUI;
                health.OnShieldChanged -= UpdateShieldUI;
            }
        }

        void UpdateUI(float current, float maxHealth)
        {
            float ratio = maxHealth > 0f ? current / maxHealth : 0f;

            if (fillImage != null) fillImage.fillAmount = ratio;
            if (healthText != null) healthText.text = $"{Mathf.CeilToInt(current)} / {Mathf.CeilToInt(maxHealth)}";

            if (fillImage != null)
            {
                if (ratio <= dangerThreshold)
                {
                    float t = dangerThreshold > 0f ? ratio / dangerThreshold : 0f;
                    fillImage.color = Color.Lerp(dangerColor, healthyColor, t);
                }
                else fillImage.color = healthyColor;
            }

            // ⭐ 血量变化时，护盾的位置也要跟着变，所以在这里同步刷新一次
            UpdateShieldUI(health.CurrentShield, maxHealth);
        }

        // ⭐ 核心：动态计算护盾条的位置和宽度
        void UpdateShieldUI(float currentShield, float maxHealth)
        {
            if (shieldFillImage != null)
            {
                if (currentShield <= 0f)
                {
                    shieldFillImage.gameObject.SetActive(false);
                    return;
                }

                shieldFillImage.gameObject.SetActive(true);

                // 1. 计算血条的当前像素宽度
                float hpRatio = maxHealth > 0f ? health.CurrentHealth / maxHealth : 0f;
                float currentHpWidth = hpRatio * maxBarWidth;

                // 2. 计算护盾条的像素宽度（护盾值 / 最大血量 * 满血宽度）
                float shieldRatio = maxHealth > 0f ? currentShield / maxHealth : 0f;
                float currentShieldWidth = shieldRatio * maxBarWidth;

                // 3. 设置护盾条宽度
                // sizeDelta 的 X 就是宽度，Y 保持和原来一样的高度
                shieldFillImage.rectTransform.sizeDelta = new Vector2(currentShieldWidth, shieldFillImage.rectTransform.sizeDelta.y);

                // 4. 设置护盾条的 X 坐标
                // 因为 Pivot 是 Left，我们要让它紧贴着血条的右边缘
                shieldFillImage.rectTransform.anchoredPosition = new Vector2(currentHpWidth, shieldFillImage.rectTransform.anchoredPosition.y);
            }
        }
    }
}