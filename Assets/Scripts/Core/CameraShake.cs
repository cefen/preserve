using UnityEngine;

namespace Charge.Core
{
    public class CameraShake : MonoBehaviour
    {
        public static CameraShake Instance { get; private set; }

        private float _shakeIntensity = 0f;
        private float _shakeDecay = 5f;
        private Vector3 _currentOffset = Vector3.zero; // 新增：只负责提供偏移量

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Update()
        {
            if (_shakeIntensity > 0f)
            {
                // 计算当前的随机偏移
                _currentOffset = new Vector3(
                    Random.Range(-1f, 1f) * _shakeIntensity,
                    Random.Range(-1f, 1f) * _shakeIntensity,
                    0f
                );
                _shakeIntensity -= _shakeDecay * Time.deltaTime;
            }
            else
            {
                _currentOffset = Vector3.zero;
            }
        }

        // 提供给 CameraFollow 读取
        public Vector3 GetShakeOffset()
        {
            return _currentOffset;
        }

        public void Shake(float intensity, float decaySpeed = 5f)
        {
            _shakeIntensity = intensity;
            _shakeDecay = decaySpeed;
        }
    }
}