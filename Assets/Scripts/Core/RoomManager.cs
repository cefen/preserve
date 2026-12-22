using System.Collections.Generic;
using UnityEngine;
using Charge.Rooms;

namespace Charge.Core
{
    public class RoomManager : MonoBehaviour
    {
        public static RoomManager Instance { get; private set; }

        [System.Serializable]
        public class RoomEntry
        {
            public string roomName; 
            public GameObject roomPrefab;
            
            [Header("等级区间（只有在这个关卡范围内才会被抽到）")]
            public int minLevel = 1;
            public int maxLevel = 99;

            [Header("刷新权重（数字越大越容易抽到）")]
            public float weight = 1f;

            [Header("固定刷新（必出）")]
            public bool isFixed = false;
            [Tooltip("如果是固定刷新，设定在第几关出现")]
            public int fixedLevel = 1;
        }

        [Header("最大房间数")]
        public int maxRooms = 5;

        [Header("房间配置表")]
        public List<RoomEntry> roomEntries;

        [Header("结算房配置")]
        public GameObject victoryRoomPrefab;
        public bool IsInVictoryRoom { get; private set; } = false;

        private GameObject _currentRoomInstance;
        private Transform _player;
        private int _roomCount = 0; 
        private int _lastRoomIndex = -1; 

        public GameObject CurrentRoomInstance => _currentRoomInstance;
        public int CurrentRoomCount => _roomCount;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
            GenerateNextRoom();
        }

        public void GenerateNextRoom()
        {
            _roomCount++;

            if (_currentRoomInstance != null) Destroy(_currentRoomInstance);

            if (_roomCount > maxRooms && victoryRoomPrefab != null)
            {
                IsInVictoryRoom = true;
                _currentRoomInstance = Instantiate(victoryRoomPrefab, Vector3.zero, Quaternion.identity);
                
                MovePlayerToSpawn();

                FindObjectOfType<Charge.UI.VictoryPanelUI>()?.ShowVictory();
                return; 
            }

            IsInVictoryRoom = false;

            RoomEntry selectedEntry = PickRoomEntry(_roomCount);
            if (selectedEntry == null)
            {
                Debug.LogError("没有符合条件的房间可以生成！请检查 RoomManager 的配置。");
                return;
            }

            _currentRoomInstance = Instantiate(selectedEntry.roomPrefab, Vector3.zero, Quaternion.identity);

            if (_player != null)
            {
                MovePlayerToSpawn();
                var abilityManager = _player.GetComponent<Charge.Player.PlayerAbilityManager>();
                if (abilityManager != null) abilityManager.ResetRoomState();
            }

            var roomContent = _currentRoomInstance.GetComponent<RoomContent>();
            if (roomContent != null)
            {
                ConfigureRoomDifficulty(roomContent, _roomCount);
            }

            if (LevelManager.Instance != null)
            {
                StartCoroutine(ResetLevelNextFrame());
            }

            PotionDropManager.Instance?.ResetLevelDropState();
        }

        private void MovePlayerToSpawn()
        {
            if (_currentRoomInstance == null) return;

            Transform spawnPoint = _currentRoomInstance.transform.Find("PlayerSpawn");
            if (spawnPoint != null && _player != null)
            {
                _player.position = spawnPoint.position;
                var rb = _player.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
                
                // 恢复相机瞬移，防止切房间有拖影
                // if (Camera.main.TryGetComponent<Charge.Core.CameraFollow>(out var camFollow))
                //     camFollow.SnapToTarget();
            }
            else if (spawnPoint == null)
            {
                Debug.LogWarning($"[{_currentRoomInstance.name}] 房间内缺少 PlayerSpawn，玩家无法传送！");
            }
        }

        private RoomEntry PickRoomEntry(int currentLevel)
        {
            foreach (var entry in roomEntries)
            {
                if (entry.isFixed && entry.fixedLevel == currentLevel) return entry;
            }

            List<RoomEntry> validRooms = new List<RoomEntry>();
            List<float> weights = new List<float>();
            float totalWeight = 0f;

            foreach (var entry in roomEntries)
            {
                if (!entry.isFixed && currentLevel >= entry.minLevel && currentLevel <= entry.maxLevel)
                {
                    validRooms.Add(entry);
                    weights.Add(entry.weight);
                    totalWeight += entry.weight;
                }
            }

            if (validRooms.Count == 0) return null;

            if (validRooms.Count > 1 && _lastRoomIndex >= 0 && _lastRoomIndex < validRooms.Count)
            {
                totalWeight -= weights[_lastRoomIndex];
                weights[_lastRoomIndex] = 0f; 
            }

            float randomVal = Random.Range(0f, totalWeight);
            float currentSum = 0f;

            for (int i = 0; i < validRooms.Count; i++)
            {
                currentSum += weights[i];
                if (randomVal <= currentSum && weights[i] > 0)
                {
                    _lastRoomIndex = i;
                    return validRooms[i];
                }
            }

            _lastRoomIndex = 0;
            return validRooms[0];
        }

        void ConfigureRoomDifficulty(RoomContent roomContent, int level)
        {
            roomContent.enemyPrefabs.Clear();

            int enemyCount = Mathf.Clamp(3 + level - 1, 3, 8);
            float healthMultiplier = 1f + (level - 1) * 0.15f;

            float totalWeight = 0f;
            foreach (var entry in roomContent.spawnTable)
            {
                totalWeight += entry.weight;
            }

            if (totalWeight <= 0f)
            {
                Debug.LogWarning($"[房间配置] {roomContent.name} 的怪物权重全为 0，无法刷怪！");
                return;
            }

            for (int i = 0; i < enemyCount; i++)
            {
                float randomValue = Random.Range(0f, totalWeight);
                float currentSum = 0f;

                foreach (var entry in roomContent.spawnTable)
                {
                    currentSum += entry.weight;
                    if (randomValue <= currentSum)
                    {
                        roomContent.enemyPrefabs.Add(entry.enemyPrefab);
                        break;
                    }
                }
            }
            
            roomContent.healthMultiplier = healthMultiplier;
        }
 
        private System.Collections.IEnumerator ResetLevelNextFrame()
        {
            yield return null; 
            LevelManager.Instance.ResetLevel();
            var enemies = FindObjectsOfType<Charge.Enemies.EnemyBase>();
            foreach (var e in enemies) LevelManager.Instance.RegisterEnemy(e);
        }
    }
}