using System.Collections;
using UnityEngine;

namespace Charge.Core
{
    public class HitStopManager : MonoBehaviour
    {
        public static HitStopManager Instance { get; private set; }

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        /// <summary>触发顿帧</summary>
        /// <param name="duration">冻结时间（秒），一般 0.02 ~ 0.1 之间</param>
        public void DoHitStop(float duration)
        {
            // 如果游戏本来就已经暂停了（比如开着宝箱），就不触发顿帧
            if (Time.timeScale == 0f) return; 

            StopAllCoroutines(); // 防止多次受击导致时间叠加卡死
            StartCoroutine(HitStopCoroutine(duration));
        }

        private IEnumerator HitStopCoroutine(float duration)
        {
            Time.timeScale = 0f; // 冻结时间
            // 强制物理引擎的固定时间步长也为0（防止某些物理更新漏网）
            Time.fixedDeltaTime = 0f; 

            // 使用真实时间等待，否则时间冻结了计时器也会停住
            yield return new WaitForSecondsRealtime(duration);
            
            Time.timeScale = 1f; // 恢复时间
            // 恢复正常的物理时间步长（默认是0.02秒
            Time.fixedDeltaTime = 0.02f;
        }
    }
}