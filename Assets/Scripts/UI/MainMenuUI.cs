using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Charge.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        [Header("面板引用")]
        public GameObject mainMenuPanel;
        public GameObject confirmPanel;
        public GameObject guidePanel;
        
        [Header("确认弹窗 UI")]
        public TMP_Text confirmMessageText;

        [Header("游戏启动场景名")]
        public string gameSceneName = "SampleScene";

        private System.Action _onConfirmYesAction; // 记录点击“是”后要执行的动作

        void Start()
        {
            // 确保时间流速正常（防止从暂停菜单回来时间还是冻结的）
            Time.timeScale = 1f; 
            
            mainMenuPanel.SetActive(true);
            confirmPanel.SetActive(false);
            guidePanel.SetActive(false);
        }

        // --- 主菜单按钮事件 ---
        public void OnStartGameClicked()
        {
            SceneManager.LoadScene(gameSceneName);
        }

        public void OnWikiClicked()
        {
            // 以后实现
            // mainMenuPanel.SetActive(false);
            
            Debug.Log("打开百科大全");
        }

        public void OnQuitClicked()
        {
            mainMenuPanel.SetActive(false);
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
            mainMenuPanel.SetActive(false);
            guidePanel.SetActive(true);
        }

        public void OnCloseGuideClicked()
        {
            mainMenuPanel.SetActive(true);
            guidePanel.SetActive(false);
        }

        // --- 通用二次确认弹窗 ---
        public void ShowConfirmDialog(string message, System.Action onYes)
        {
            mainMenuPanel.SetActive(false);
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
            mainMenuPanel.SetActive(true);
            confirmPanel.SetActive(false);
            _onConfirmYesAction = null;
        }
    }
}