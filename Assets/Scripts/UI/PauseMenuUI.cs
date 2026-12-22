using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Charge.Core;

namespace Charge.UI
{
    public class PauseMenuUI : MonoBehaviour
    {
        [Header("面板引用")]
        public GameObject pausePanel;
        public GameObject confirmPanel;
        public GameObject guidePanel;
        public TMP_Text confirmMessageText;

        [Header("主菜单场景名")]
        public string mainMenuSceneName = "MainMenu";

        private System.Action _onConfirmYesAction;
        private bool _isPaused = false;

        void Update()
        {
            // 监听 Esc 键
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                // 如果正在显示确认弹窗或指导，按 Esc 优先关闭它们
                if (confirmPanel.activeSelf) OnConfirmNoClicked();
                else if (guidePanel.activeSelf) guidePanel.SetActive(false);
                else TogglePause();
            }
        }

        private void TogglePause()
        {
            _isPaused = !_isPaused;
            pausePanel.SetActive(_isPaused);
            
            // 冻结/恢复游戏时间
            Time.timeScale = _isPaused ? 0f : 1f;
            Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Confined;
        }

        // --- 暂停面板按钮 ---
        public void OnRestartClicked()
        {
            pausePanel.SetActive(false);
            ShowConfirmDialog("是否重新开始游戏? \n <color=red>当前进度将会丢失! </color>", () => {
                // 点击“是”，回到主菜单（或者你也可以选择重载当前场景）
                Time.timeScale = 1f;
                RunData.ClearData();
                SceneManager.LoadScene(mainMenuSceneName);
            });
        }

        public void OnQuitClicked()
        {
            pausePanel.SetActive(false);
            ShowConfirmDialog("是否退出游戏?", () => {
                Debug.Log("退出游戏");
                Application.Quit();
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
                #endif
            });
        }

        public void OnGuideClicked() 
        {
            pausePanel.SetActive(false);
            guidePanel.SetActive(true);
        }
        public void OnCloseGuideClicked()
        {
            pausePanel.SetActive(true);
            guidePanel.SetActive(false);
        }

        // --- 弹窗逻辑 ---
        public void ShowConfirmDialog(string message, System.Action onYes)
        {
            confirmMessageText.text = message;
            _onConfirmYesAction = onYes;
            confirmPanel.SetActive(true);
        }

        public void OnConfirmYesClicked()
        {
            confirmPanel.SetActive(false);
            _onConfirmYesAction?.Invoke();
        }

        public void OnConfirmNoClicked()
        {
            confirmPanel.SetActive(false);
            pausePanel.SetActive(true);
            _onConfirmYesAction = null;
        }
    }
}