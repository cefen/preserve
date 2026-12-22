using System;

namespace Charge.Core
{
    public static class GameEvents
    {
        public static event Action OnEnemyKilled;
        public static event Action OnRoomCleared;
        public static event Action OnPlayerHitEnemy; 
        public static event Action OnPotionUsed;

        public static void RaiseEnemyKilled() => OnEnemyKilled?.Invoke();
        public static void RaiseRoomCleared() => OnRoomCleared?.Invoke();
        public static void RaisePlayerHitEnemy() => OnPlayerHitEnemy?.Invoke();
        public static void RaisePotionUsed() => OnPotionUsed?.Invoke();
    }
}