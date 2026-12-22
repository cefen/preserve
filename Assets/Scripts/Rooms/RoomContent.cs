using System.Collections.Generic;
using UnityEngine;


namespace Charge.Rooms
{
    public class RoomContent : MonoBehaviour
    {


        [System.Serializable]
        public struct EnemySpawnConfig
        {
            public GameObject enemyPrefab;
            [Tooltip("生成概率")]
            public float weight;
        }
        [Header("敌人生成权重")]
        public List<EnemySpawnConfig> spawnTable;


        [System.Serializable]
        public struct StatusMutationConfig
        {
            public Charge.Stats.StatusEffectData status;
            [Tooltip("权重越大，抽中的概率越高。例如灼烧填10，剧毒填2。")]
            public float weight;
        }
        [Header("敌人变异权重")]
        [Range(0f, 1f)]
        public float mutationChance = 0.3f;
        [Tooltip("所有可以随机赋予的负面状态池")]
        public List<StatusMutationConfig> mutationStatusPool;



        [Header("敌人总图鉴（把所有怪物预制体拖到这里）")]
        [Tooltip("RoomManager 会根据当前关卡数，自动从这个池子里抽怪")]

        [Header("实际刷新配置")]
        [HideInInspector] 
        public List<GameObject> enemyPrefabs = new List<GameObject>(); // 这一关具体要刷的怪（由 RoomManager 动态写入）
        
        [HideInInspector] 
        public float healthMultiplier = 1f; // 难度倍率（由 RoomManager 动态写入）

        [Tooltip("每个敌人生成的时间间隔（秒）")]
        public float spawnInterval = 0.2f;

        private List<Transform> _spawnPoints = new List<Transform>();

        void Awake()
        {
            foreach (Transform child in transform)
            {
                if (child.name.Contains("EnemySpawnPoint"))
                {
                    _spawnPoints.Add(child);
                }
            }
        }

        void Start()
        {
            SpawnEnemies();
        }

        void SpawnEnemies()
        {
            if (enemyPrefabs == null || enemyPrefabs.Count == 0 || _spawnPoints.Count == 0) return;

            ShuffleList(_spawnPoints);

            for (int i = 0; i < enemyPrefabs.Count; i++)
            {
                int pointIndex = Mathf.Min(i, _spawnPoints.Count - 1);
                Transform spawnPoint = _spawnPoints[pointIndex];

                // 生成敌人
                GameObject enemyObj = Instantiate(enemyPrefabs[i], spawnPoint.position, Quaternion.identity, transform);

                // 关键：让敌人应用关卡带来的属性倍率（血量变厚）
                if (enemyObj.TryGetComponent<Enemies.EnemyBase>(out var enemyBase))
                {
                    enemyBase.ApplyLevelScaling(healthMultiplier);
                }

                // 尝试使生成的敌人变异
                TryMutateEnemy(enemyObj);
            }

            // 隐藏占位方块
            foreach (var point in _spawnPoints)
            {
                var sr = point.GetComponent<SpriteRenderer>();
                if (sr != null) sr.enabled = false; 
            }
        }

        void ShuffleList(List<Transform> list)
        {
            for (int i = 0; i < list.Count; i++)
            {
                Transform temp = list[i];
                int randomIndex = Random.Range(i, list.Count);
                list[i] = list[randomIndex];
                list[randomIndex] = temp;
            }
        }

         // 尝试让生成的敌人变异
        void TryMutateEnemy(GameObject enemyObj)
        {
            if (mutationStatusPool == null || mutationStatusPool.Count == 0) return;
            if (Random.value > mutationChance) return; // 没抽中，正常怪

            // 抽中了，随机选一个状态
            // var randomStatus = mutationStatusPool[Random.Range(0, mutationStatusPool.Count)];
            // 1. 计算总权重
            float totalWeight = 0f;
            foreach (var config in mutationStatusPool) totalWeight += config.weight;

            // 2. 掷骰子
            float randomValue = Random.Range(0f, totalWeight);
            float currentWeight = 0f;
            Charge.Stats.StatusEffectData randomStatus = null;

            foreach (var config in mutationStatusPool)
            {
                currentWeight += config.weight;
                if (randomValue <= currentWeight)
                {
                    randomStatus = config.status;
                    break;
                }
            }

            if (randomStatus == null) return;

            Color popUpColor = randomStatus.popupColor;
            // 1. 如果它是法师（远程怪）
            if (enemyObj.TryGetComponent<Charge.Enemies.EnemyRanger>(out var ranger))
            {
                ranger.attackStatus = randomStatus;
                // 给变异怪一点视觉区分（比如稍微染个色，你可以根据需要改）
                ranger.SetOriginanlColor(popUpColor);
            }
            // 2. 如果它是近战怪
            else if (enemyObj.TryGetComponent<Charge.Enemies.EnemyBase>(out var enemyBase))
            {
                enemyBase.contactAttackStatus = randomStatus;
                // 给变异怪一点视觉区分
                enemyBase.SetOriginanlColor(popUpColor);
            }
            
            Debug.Log($"<color=purple>[变异] 生成了一只变异怪，附带状态：{randomStatus.statusName}</color>");
        }
    }
}