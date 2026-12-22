using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Charge.Core;
using Charge.Player;

namespace Charge.UI
{
    public class VictoryPanelUI : MonoBehaviour
    {
        [Header("面板引用")]
        public GameObject victoryPanel;

        [Header("文本引用")]
        public TMP_Text timeText;
        public TMP_Text damageText;
        public TMP_Text killText;
        public TMP_Text damageTakenText;
        public TMP_Text healedText;
        public TMP_Text healthText;
        public TMP_Text eliteKillText;

        // 显示结算界面
        public void ShowVictory()
        {
            victoryPanel.SetActive(true);
            // Time.timeScale = 0f;
            
            var player = GameObject.FindGameObjectWithTag("Player");
            string healthStr = "0 / 0";
            if (player != null)
            {
                var health = player.GetComponent<PlayerHealth>();
                if (health != null)
                {
                    healthStr = $"{Mathf.CeilToInt(health.CurrentHealth)} / {Mathf.CeilToInt(health.MaxHealth)}";
                }
            }

            // 赋值数据
            timeText.text = $"用时: {RunStats.GetFormattedTime()}";
            damageText.text = $"造成伤害: {Mathf.RoundToInt(RunStats.TotalDamageDealt)} 点";
            killText.text = $"消灭敌人: {RunStats.EnemiesKilled} 只";
            damageTakenText.text = $"受到伤害: {Mathf.RoundToInt(RunStats.TotalDamageTaken)} 点";
            healedText.text = $"获得治疗: {Mathf.RoundToInt(RunStats.TotalHealed)} 点";
            healthText.text = $"胜利时生命: {healthStr}";
            eliteKillText.text = $"消灭精英: {RunStats.ElitesKilled}";
        }

        // 返回主菜单按钮事件
        public void OnContinueButtonClicked()
        {
            Time.timeScale = 1f; 
            RunData.ClearData(); // 清理局内数据
            SceneManager.LoadScene("MainMenu");
        }
    }
}