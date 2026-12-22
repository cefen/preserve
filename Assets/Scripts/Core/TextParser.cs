using System.Text.RegularExpressions;
using UnityEngine;

namespace Charge.Core
{
    public static class TextParser
    {
        /// <summary>
        /// 解析描述文本中的动态数值并高亮。
        /// 用法：在 Inspector 里写 "移动速度 <val>20</val>%"
        /// </summary>
        /// <param name="description">原始描述文本</param>
        /// <param name="level">当前等级（如果是状态，可以传层数 stack）</param>
        /// <returns>替换好高亮颜色和数值的富文本</returns>
        public static string ParseDynamicDescription(string description, int level)
        {
            if (string.IsNullOrEmpty(description)) return "";

            // 正则匹配 <val>数字</val>，提取中间的纯数字
            string pattern = @"<val>(\d+(\.\d+)?)</val>";
            
            // 替换逻辑
            string result = Regex.Replace(description, pattern, (Match match) =>
            {
                // 提取括号里的基础数值（比如 20）
                float baseValue = float.Parse(match.Groups[1].Value);
                
                // 乘以等级
                float finalValue = baseValue * level;
                
                // 格式化：如果是个整数就去掉小数点（比如 40 而不是 40.0）
                string valueStr = finalValue % 1 == 0 
                    ? finalValue.ToString("F0") 
                    : finalValue.ToString("F1");

                // 返回高亮的富文本。这里用了青色(#00FFAA) + 加粗
                return $"<b><color=#00FFAA>{valueStr}</color></b>";
            });

            return result;
        }
    }
}