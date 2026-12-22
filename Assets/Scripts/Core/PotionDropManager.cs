using UnityEngine;
using Charge.Items;

namespace Charge.Core
{
    public class PotionDropManager : MonoBehaviour
    {
        public static PotionDropManager Instance { get; private set; }

        [Header("掉落配置")]
        [Range(0, 1)] public float falloff = 0.65f;       // 衰减系数
        public int maxPotionsPerLevel = 3;                // 每关最多掉 3 瓶

        // 内部状态
        private float _currentDropMultiplier; // 全局掉落乘数
        private float _rareChance;
        private float _epicChance;
        private float _commonChance; 
        private int _droppedThisLevel = 0;

        void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        void Start()
        {
            ResetLevelDropState();
        }

        public void ResetLevelDropState()
        {
            _currentDropMultiplier = 1f; // 进新关卡，乘数恢复 100%
            _rareChance = 0.25f;  
            _epicChance = 0.10f;  
            _commonChance = 1f - _rareChance - _epicChance; 
            _droppedThisLevel = 0;
        }

        // 注意：这里新增了一个参数 enemyBaseDropChance
        public ItemData RollPotionDrop(ItemDatabase database, float enemyBaseDropChance)
        {
            // 1. 检查上限
            if (_droppedThisLevel >= maxPotionsPerLevel) return null;

            // 2. 结合怪物自身的掉率和全局衰减乘数，算出最终掉率
            float finalChance = enemyBaseDropChance * _currentDropMultiplier;
            
            if (Random.value > finalChance) return null; // 没抽中

            // 3. 抽取稀有度（这部分不变）
            float roll = Random.value;
            PotionRarity resultRarity = PotionRarity.Common;

            if (roll <= _commonChance) resultRarity = PotionRarity.Common;
            else if (roll <= _commonChance + _rareChance) resultRarity = PotionRarity.Rare;
            else resultRarity = PotionRarity.Epic;

            // 4. 本关掉落数 +1，并更新下一次的概率
            _droppedThisLevel++;
            
            if (_droppedThisLevel < maxPotionsPerLevel) 
            {
                // 全局乘数衰减，稀有度概率上升
                _currentDropMultiplier *= falloff;
                _rareChance *= (1f + falloff);
                _epicChance *= (1f + falloff);
                _commonChance = 1f - _rareChance - _epicChance;
                
                Debug.Log($"[药水衰减] 全局乘数降至: {_currentDropMultiplier:F2}, 下次罕见: {(_rareChance*100):F1}%, 稀有: {(_epicChance*100):F1}%");
            }

            ItemData droppedPotion = database.GetRandomPotionByRarity(resultRarity);
            Debug.Log($"[掉落] 掉落了 {resultRarity} 药水：{droppedPotion?.itemName}");
            return droppedPotion;
        }
    }
}