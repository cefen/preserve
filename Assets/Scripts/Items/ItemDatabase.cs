using System.Collections.Generic;
using UnityEngine;

namespace Charge.Items
{
    // 依然使用 ScriptableObject，这样你可以建一个资产来配掉落池
    [CreateAssetMenu(menuName = "preserve/Item Database", fileName = "ItemDatabase")]
    public class ItemDatabase : ScriptableObject
    {
        [Tooltip("把所有可能掉落的道具拖到这里")]
        public List<ItemData> allItems;

        /// <summary>
        /// 随机获取一个道具
        /// </summary>
        public ItemData GetRandomItem()
        {
            if (allItems == null || allItems.Count == 0) return null;
            
            int randomIndex = Random.Range(0, allItems.Count);
            return allItems[randomIndex];
        }

         /// <summary>
        /// 随机抽 N 个不重复的（给宝箱三选一用）
        /// </summary>
        public List<ItemData> GetRandomItems(int count)
        {
            List<ItemData> result = new List<ItemData>();
            if (allItems == null || allItems.Count == 0) return result;

            // 复制一份临时列表，这样抽取时不会改变原池子的数据
            List<ItemData> tempPool = new List<ItemData>(allItems);

            // 如果池子里的道具比要求的还要少，就全给他
            count = Mathf.Min(count, tempPool.Count);

            for (int i = 0; i < count; i++)
            {
                int randomIndex = Random.Range(0, tempPool.Count);
                result.Add(tempPool[randomIndex]);
                tempPool.RemoveAt(randomIndex); // 抽走一个就删掉，保证三张卡片不一样
            }

            return result;
        }

        // 根据稀有度，获取对应稀有度池子里的一瓶药水
        public ItemData GetRandomPotionByRarity(PotionRarity rarity)
        {
            List<ItemData> pool = new List<ItemData>();
            foreach (var item in allItems)
            {
                if (item.isPotion && item.potionRarity == rarity)
                    pool.Add(item);
            }
            if (pool.Count == 0) return null; // 如果这个稀有度没配药水，就返回空
            return pool[Random.Range(0, pool.Count)];
        }
    }
}