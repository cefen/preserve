using UnityEngine;
using Charge.Core;

namespace Charge.Rooms
{
    public class Portal : MonoBehaviour
    {
        [Header("状态")]
        public bool isActive = false; // 是否已激活（选完卡才激活）
        public bool isVictoryPortal = false;

        private SpriteRenderer _sr;
        private Color _baseColor;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
            
            // 初始状态：变暗，不可用
            SetActiveState(false);
        }

        public void SetActiveState(bool active)
        {
            isActive = active;
            if (_sr != null)
            {
                // 激活时是亮的，未激活时是半透明的灰暗状态
                _sr.color = active ? _baseColor : new Color(0.3f, 0.3f, 0.3f, 0.5f); 
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            // 只有激活了，且碰到玩家，才能传送
            if (isActive && other.CompareTag("Player"))
            {
                // 防止重复触发
                isActive = false; 
                
                if (isVictoryPortal)
                {
                    var victoryUI = FindObjectOfType<Charge.UI.VictoryPanelUI>();
                    if (victoryUI != null)
                    {
                        victoryUI.ShowVictory();
                    }
                    else
                    {
                        Debug.LogError("场景中缺少 VictoryPanelUI!");
                    }
                }

                // 调用 RoomManager 换房间
                if (RoomManager.Instance != null)
                {
                    RoomManager.Instance.GenerateNextRoom();
                }
            }
        }
    }
}