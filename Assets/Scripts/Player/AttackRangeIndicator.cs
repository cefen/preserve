using System.Collections;
using UnityEngine;
using Charge.Player;
using Charge.Stats;

namespace Charge.Player
{
    [RequireComponent(typeof(LineRenderer))]
    public class AttackRangeIndicator : MonoBehaviour
    {
        [Header("数据源")]
        public PlayerChargeAttack attack;
        public Transform attackOrigin;

        [Header("外观")]
        public float lineWidth = 0.08f;
        public Color startColor = new Color(0.3f, 0.6f, 1f);
        public Color endColor = new Color(1f, 0.85f, 0.2f);

        [Header("残影设置")]
        public float holdDuration = 0.2f;
        public float fadeDuration = 0.2f;

        private LineRenderer _lr;
        private Vector3[] _cachedPositions = new Vector3[4];
        private Color _cachedColor;

        void Awake()
        {
            _lr = GetComponent<LineRenderer>();
            if (!attack) attack = GetComponent<PlayerChargeAttack>();
            if (!attackOrigin) attackOrigin = transform;

            _lr.loop = true;
            _lr.useWorldSpace = true;
            _lr.positionCount = 4;
            _lr.startWidth = lineWidth;
            _lr.endWidth = lineWidth;
            _lr.enabled = false;
        }

        void OnEnable()
        {
            if (attack != null)
                attack.OnAttackReleased += HandleAttackReleased;
        }

        void OnDisable()
        {
            if (attack != null)
                attack.OnAttackReleased -= HandleAttackReleased;
            StopAllCoroutines();
        }

        void Update()
        {
            // 只有在蓄力期间，才实时跟随鼠标更新框
            if (attack.State != ChargeState.Idle)
            {
                StopAllCoroutines(); // 打断上一次的残影淡出
                _lr.enabled = true;
                CalculatePositions(); // 重新计算当前位置
                UpdateColor();
            }
        }

        // 单独抽出计算位置的方法
        void CalculatePositions()
        {
            Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mouseWorld.z = 0f;
            Vector2 origin = attackOrigin.position;
            Vector2 dir = ((Vector2)mouseWorld - origin).normalized;

            Vector2 forward = dir;
            Vector2 right = new Vector2(-dir.y, dir.x);
            Vector2 center = origin + forward * (attack.attackLength * 0.5f);
            Vector2 halfL = forward * (attack.attackLength * 0.5f);
            Vector2 halfW = right * (attack.attackWidth * 0.5f);

            _cachedPositions[0] = center - halfL - halfW;
            _cachedPositions[1] = center + halfL - halfW;
            _cachedPositions[2] = center + halfL + halfW;
            _cachedPositions[3] = center - halfL + halfW;

            for (int i = 0; i < 4; i++)
                _lr.SetPosition(i, _cachedPositions[i]);
        }

        void UpdateColor()
        {
            float peak = attack.stats.Get(StatType.PeakIntensity);
            float ratio = peak > 0f ? attack.CurrentIntensity / peak : 0f;
            _cachedColor = Color.Lerp(startColor, endColor, ratio);
            
            _lr.startColor = _cachedColor;
            _lr.endColor = _cachedColor;
        }

        // 当玩家攻击释放的瞬间触发
        void HandleAttackReleased(float intensity)
        {
            // ⭐ 核心修复：在释放的瞬间，强行计算一次当前位置，确保残影是准确的
            _lr.enabled = true;
            CalculatePositions(); 
            
            // 根据强度算个颜色 (直接用传进来的 intensity 更准)
            float peak = attack.stats.Get(StatType.PeakIntensity);
            float ratio = peak > 0f ? intensity / peak : 0f;
            _cachedColor = Color.Lerp(startColor, endColor, ratio);
            _lr.startColor = _cachedColor;
            _lr.endColor = _cachedColor;

            // 启动淡出协程
            StartCoroutine(PlayAfterImageRoutine());
        }

        private IEnumerator PlayAfterImageRoutine()
        {
            // 1. 停留阶段
            yield return new WaitForSeconds(holdDuration);

            // 2. 淡出阶段
            float elapsed = 0f;
            Color fadeColor = _cachedColor;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
                
                fadeColor.a = alpha;
                _lr.startColor = fadeColor;
                _lr.endColor = fadeColor;

                yield return null;
            }

            // 3. 隐藏
            _lr.enabled = false;
        }
    }
}