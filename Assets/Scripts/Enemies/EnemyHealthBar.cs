using UnityEngine;
using UnityEngine.UI;

namespace Charge.Enemies
{
    public class EnemyHealthBar : MonoBehaviour
    {
        [Header("敌人阶级标识")]
        public Image rankIconImage;

        [Header("标识素材")]
        public Sprite eliteSprite; 
        public Sprite bossSprite;

        [Header("血条 UI 引用")]
        public Image fillImage; // 拖入刚才建的 Fill

        [Header("阈值变色")]
        [Range(0f, 1f)]
        public float lowHealthThreshold = 0.3f; 
        
        public Color normalColor = Color.green;
        public Color lowColor = Color.yellow;

        private EnemyBase _enemy;
        private float _lastRatio = -1f;

        public void Init(EnemyBase enemy)
        {
            _enemy = enemy;

            // 根据阶级设置头顶图标
            if (rankIconImage != null)
            {
                if (enemy.rank == EnemyRank.Normal)
                {
                    rankIconImage.gameObject.SetActive(false);
                }
                else if (enemy.rank == EnemyRank.Elite)
                {
                    rankIconImage.gameObject.SetActive(true);
                    rankIconImage.sprite = eliteSprite;
                }
                else if (enemy.rank == EnemyRank.Boss)
                {
                    rankIconImage.gameObject.SetActive(true);
                    rankIconImage.sprite = bossSprite;
                }
                else if (enemy.rank == EnemyRank.Special && enemy.specialIcon != null)
                {
                    rankIconImage.gameObject.SetActive(true);
                    rankIconImage.sprite = enemy.specialIcon;
                }
            }
        }

        void Update()
        {

            if (_enemy == null) Debug.LogError("错误：_enemy 是空的！血条没找到父物体上的怪物脚本。");
            if (fillImage == null) Debug.LogError("错误：fillImage 是空的！你没在 Inspector 里把 Fill 拖进去。");

            if (_enemy == null || fillImage == null) return;

            float ratio = _enemy.GetHealthRatio();

            if (Mathf.Approximately(ratio, _lastRatio)) return;
            _lastRatio = ratio;

            Debug.Log($"[血条更新] 怪物血量比例变成：{ratio}, UI 的 fillAmount 准备设为：{fillImage.fillAmount}");

            fillImage.fillAmount = ratio;

            if (ratio <= lowHealthThreshold)
                fillImage.color = lowColor;
            else
                fillImage.color = normalColor;
        }
    }
}