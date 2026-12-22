using TMPro;
using UnityEngine;
using UnityEngine.UI; // 需要用到 Image

namespace Charge.UI
{
    public class TooltipUI : MonoBehaviour
    {
        public static TooltipUI Instance { get; private set; }

        [Header("UI 引用")]
        public GameObject tooltipPanel; 
        public TMP_Text tooltipText;    

        private RectTransform _panelRect;

        void Awake()
        {
            Instance = this;
            
            if (tooltipPanel != null)
            {
                _panelRect = tooltipPanel.GetComponent<RectTransform>();
                
                // 强制关闭射线阻挡，避免闪烁 Bug
                var img = tooltipPanel.GetComponent<Image>();
                if (img != null) img.raycastTarget = false;
                if (tooltipText != null) tooltipText.raycastTarget = false;

                tooltipPanel.SetActive(false); 
            }
        }

        void Update()
        {
            if (tooltipPanel != null && tooltipPanel.activeSelf)
            {
                Vector2 localPoint;
                RectTransform canvasRect = tooltipPanel.transform.parent.GetComponent<RectTransform>();
                
                // 获取鼠标在 Canvas 里的相对坐标
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect, Input.mousePosition, null, out localPoint
                );

                // 1. 因为你的 Pivot 是 (0, 1)【左上角】，要在鼠标右下角展开，X 加正数，Y 加负数
                Vector2 offset = new Vector2(20f, -20f);
                Vector2 finalPos = localPoint + offset;

                // 2. 边界检测（防止飞出屏幕）
                float panelWidth = _panelRect.rect.width;
                float panelHeight = _panelRect.rect.height;
                float canvasWidth = canvasRect.rect.width;
                float canvasHeight = canvasRect.rect.height;

                // 如果鼠标靠右了，框就翻转到鼠标左边显示
                if (finalPos.x + panelWidth > canvasWidth / 2f)
                {
                    finalPos.x = localPoint.x - panelWidth - 20f;
                }
                
                // 如果鼠标靠上了，框就翻转到鼠标下方显示
                if (finalPos.y - panelHeight < -canvasHeight / 2f)
                {
                    finalPos.y = localPoint.y + panelHeight + 20f;
                }

                // 3. 最终应用位置
                _panelRect.localPosition = finalPos;
            }
        }

        public void Show(string content)
        {
            if (tooltipPanel != null && tooltipText != null)
            {
                tooltipText.text = content;
                tooltipPanel.SetActive(true);
            }
        }

        // public void Show(string content)
        // {
        //     // 1. 疯狂打印，看看组件到底有没有绑定
        //     Debug.Log($"--- [Tooltip测试开始] ---");
        //     Debug.Log($"panel 为空吗？ {tooltipPanel == null}");
        //     Debug.Log($"text 为空吗？ {tooltipText == null}");

        //     if (tooltipPanel != null && tooltipText != null)
        //     {
        //         // 2. 强行显示物体
        //         tooltipPanel.SetActive(true);
        //         tooltipText.gameObject.SetActive(true);

        //         // 3. 强行赋文字、强制红色、强制字号
        //         tooltipText.text = content;
        //         tooltipText.color = Color.red;
        //         tooltipText.fontSize = 36;

        //         // 4. ⭐ 核心：把整个面板强行移动到屏幕正中央（无视鼠标跟随）
        //         // 这样不管你的坐标计算是不是飞出了屏幕，它都会在正中间
        //         RectTransform panelRect = tooltipPanel.GetComponent<RectTransform>();
        //         panelRect.anchoredPosition = Vector2.zero; 

        //         Debug.Log($"已强行显示，当前文字内容: {tooltipText.text}，颜色: {tooltipText.color}");
        //     }
        //     else
        //     {
        //         Debug.LogError("致命错误：TooltipUI 脚本里的 Panel 或 Text 槽位是空的！没拖引用！");
        //     }
        // }

        public void Hide()
        {
            if (tooltipPanel != null)
            {
                tooltipPanel.SetActive(false);
            }
        }
    }
}