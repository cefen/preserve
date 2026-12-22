using TMPro;
using UnityEngine;

namespace Charge.UI
{
    public class DamagePopup : MonoBehaviour
    {
        private TextMeshPro _textMesh; 
        private float _disappearTimer;
        private Color _textColor;
        private Vector3 _moveVector;
        private bool _isSetupDone = false;

        // ⭐ 修改 Setup，让它接收自定义颜色和文本
        public void Setup(float amount, Color color)
        {
            _textMesh = GetComponent<TextMeshPro>();
            if (_textMesh == null) return;

            // 设置文字：比如 "-100" 或 "+20"
            _textMesh.SetText($"{amount:F0}");
            _textMesh.color = color;

            _textColor = _textMesh.color;
            _moveVector = new Vector3(Random.Range(-1f, 1f), 3f, 0f); 
            _disappearTimer = 0.6f; 
            _isSetupDone = true;
        }

        void Update()
        {
            if (!_isSetupDone || _textMesh == null) return;

            transform.position += _moveVector * Time.unscaledDeltaTime;
            _moveVector.y -= 8f * Time.unscaledDeltaTime;

            _disappearTimer -= Time.unscaledDeltaTime;
            if (_disappearTimer < 0.3f)
            {
                _textColor.a = Mathf.Lerp(0f, 1f, _disappearTimer / 0.3f);
                _textMesh.color = _textColor;
            }

            if (_disappearTimer <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}