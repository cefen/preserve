// GameOverUI.cs
// 作用：玩家死亡时显示死亡面板。点击按钮重新开始游戏。

using UnityEngine;
using UnityEngine.SceneManagement;   // SceneManager
using Charge.Player;
using Charge.Core;                 // PlayerHealth

namespace Charge.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [Header("数据源")]
        [Tooltip("玩家血量组件（留空则自动找 Tag=Player 的物体）")]
        public PlayerHealth health;

        [Header("UI")]
        [Tooltip("死亡时显示的面板")]
        public GameObject gameOverPanel;

        // ==================== Unity 生命周期 ====================
        void Awake()
        {
            // 如果没拖引用，自动找玩家
            if (health == null)
            {
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                    health = player.GetComponent<PlayerHealth>();
            }
        }

        void OnEnable()
        {
            // 订阅死亡事件
            if (health != null)
                health.OnDied += ShowGameOver;
        }

        void OnDisable()
        {
            // 取消订阅
            if (health != null)
                health.OnDied -= ShowGameOver;
        }

        void ShowGameOver()
        {
            if (gameOverPanel != null)
                gameOverPanel.SetActive(true);

            // 暂停游戏
            Time.timeScale = 0f;
        }

        public void OnRestartClicked()
        {
            // 先清空属性箱内属性
            RunData.ClearData();

            // 重置时间
            Time.timeScale = 1f;

            // 重新加载主菜单场景
            SceneManager.LoadScene("MainMenu");
        }
    }
}