// LevelManager.cs
// 作用：管理当前关卡的敌人，当敌人清空时触发清关逻辑。

using System;
using System.Collections.Generic;
using UnityEngine;
using Charge.Enemies;
using Charge.Stats;
using UnityEngine.InputSystem.LowLevel;

namespace Charge.Core
{
    public class LevelManager : MonoBehaviour 
    {
        public static LevelManager Instance { get; private set; }

        /// <summary>清关时触发的事件</summary>
        public event Action OnLevelCleared;

        // 记录当前活着的敌人
        private List<EnemyBase> _aliveEnemies = new List<EnemyBase>();
        
        // 防止重复触发清关
        private bool _isCleared = false;

        [Header("宝箱")]
        public GameObject chestPrefab; 
   
        [Header("传送门")]
        public GameObject portalPrefab;
        public GameObject victoryPoratalPerfab;

        void Awake()
        {
            // 单例模式初始化
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        public void RegisterEnemy(EnemyBase enemy)
        {
            if (!_aliveEnemies.Contains(enemy)) // 若是新生成的敌人
            {
                _aliveEnemies.Add(enemy);
            }
        }

        public void OnEnemyKilled(EnemyBase enemy)
        {
            if (_aliveEnemies.Contains(enemy))
            {
                _aliveEnemies.Remove(enemy);
            }

            CheckClearCondition();
        }

        void CheckClearCondition()
        {
            // 如果是结算房，不刷宝箱and传送门
            if (Charge.Core.RoomManager.Instance != null && Charge.Core.RoomManager.Instance.IsInVictoryRoom)
                return;

            if (_aliveEnemies.Count == 0 && !_isCleared)
            {
                _isCleared = true;
                Debug.Log("[关卡] 敌人已全部清除！");

                // 清理地上所有没捡的临时道具
                var remainingPickups = FindObjectsOfType<Charge.Items.ItemPickup>();
                foreach (var pickup in remainingPickups)
                {
                    // 这里可以加个粒子效果，现在先直接销毁
                    if (IsTemporaryItem(pickup.data))
                        Destroy(pickup.gameObject); 
                }
                // 清理玩家身上的临时 Buff 和 限时 Buff
                var player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    var stats = player.GetComponent<EntityStats>();
                    if (stats != null) stats.ClearAllTemporaryModifiers();
                }


                Transform roomParent = RoomManager.Instance != null && RoomManager.Instance.CurrentRoomInstance != null 
                    ? RoomManager.Instance.CurrentRoomInstance.transform 
                    : null;

                if (chestPrefab != null)
                {
                    Vector3 spawnPos = Vector3.zero;

                    // 在半径 2 的范围内找找有没有别的宝箱
                    Collider2D[] nearby = Physics2D.OverlapCircleAll(spawnPos, 2f);
                    foreach (var col in nearby)
                    {
                        if (col.TryGetComponent<Items.Chest>(out _))
                        {
                            // 如果发现了别的宝箱，把生成位置往右上推一点
                            spawnPos += new Vector3(1.5f, 1.5f, 0f); 
                            break;
                        }
                    }


                    Instantiate(chestPrefab, spawnPos, Quaternion.identity, roomParent);
                }
                else
                {
                    Debug.LogWarning("[关卡] 没有配置 chestPrefab，无法生成宝箱！");
                }

                if (portalPrefab != null  && Core.RoomManager.Instance != null)
                {
                    Vector3 portalPos = new Vector3(0, 0, 0);
                    // 最后一关
                    if (Core.RoomManager.Instance.CurrentRoomCount >= Core.RoomManager.Instance.maxRooms)
                    {
                       GameObject victoryPortal = Instantiate(victoryPoratalPerfab, portalPos, Quaternion.identity, roomParent);
                       victoryPortal.GetComponent<Charge.Rooms.Portal>().isVictoryPortal = true;
                    }
                    else
                    {
                        Instantiate(portalPrefab, portalPos, Quaternion.identity, roomParent);
                    }
                }

                OnLevelCleared?.Invoke();
                
                GameEvents.RaiseRoomCleared();

            }
        }

        private bool IsTemporaryItem(Charge.Items.ItemData data)
        {
            // 如果没有配置数据，当作垃圾销毁掉
            if (data == null || data.modifiers == null) return true;

            // 遍历道具的所有修改器，只要发现有一个是 LevelOnly 或 Timed，就判定为临时道具
            foreach (var mod in data.modifiers)
            {
                if (mod.durationType == Charge.Stats.ModifierDuration.LevelOnly || 
                    mod.durationType == Charge.Stats.ModifierDuration.Timed)
                {
                    return true;
                }
            }

            // 如果全是 Permanent 或者只有回血（没填 modifiers），则保留
            return false; 
        }

        // 进入下一关时调用
        public void ResetLevel()
        {
            _isCleared = false;
            _aliveEnemies.Clear();
        }

    }
}