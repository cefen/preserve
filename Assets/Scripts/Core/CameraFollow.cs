using UnityEngine;

namespace Charge.Core
{
    public class CameraFollow : MonoBehaviour
    {
        [Header("目标")]
        public Transform target;

        [Header("跟随设置")]
        [Range(0f, 1f)]
        public float smoothTime = 0.15f;

        public float zOffset = -10f;

        Vector3 _velocity = Vector3.zero;

        void LateUpdate()
        {
            if (target == null) return;

            // 1. 基础目标位置：跟随目标的 x/y，但 z 固定为 zOffset
            Vector3 targetPos = new Vector3(
                target.position.x,
                target.position.y,
                zOffset
            );

            // 2. 获取震屏偏移量（如果有震屏脚本的话）
            Vector3 shakeOffset = Vector3.zero;
            if (CameraShake.Instance != null)
            {
                shakeOffset = CameraShake.Instance.GetShakeOffset();
            }

            // 3. 最终位置 = 平滑跟到目标位置 + 加上震动偏移
            // 注意：这里我们直接设置位置，不平滑震动偏移，否则震动会变软绵绵的
            transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref _velocity, smoothTime) + shakeOffset;
        }
    }
}