using UnityEngine;

namespace Charge.Core
{
    public static class RunStats
    {
        public static float StartTime;
        public static float TotalDamageDealt;
        public static int EnemiesKilled;
        public static int ElitesKilled;
        public static float TotalDamageTaken;
        public static float TotalHealed;

        public static void StartRun()
        {
            StartTime = Time.time;
            TotalDamageDealt = 0;
            EnemiesKilled = 0;
            ElitesKilled = 0;
            TotalDamageTaken = 0;
            TotalHealed = 0;
        }

        // 获取格式化通关时间
        public static string GetFormattedTime()
        {
            float duration = Time.time - StartTime;
            int minutes = Mathf.FloorToInt(duration / 60f);
            int seconds = Mathf.FloorToInt(duration % 60f);
            return $"{minutes} 分 {seconds} 秒";
        }
    }
}