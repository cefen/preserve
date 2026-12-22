using System.Collections.Generic;
using UnityEngine;

namespace Charge.Items
{
    public class Chest : MonoBehaviour
    {
        [Header("配置")]
        [Tooltip("数值卡池")]
        public ItemDatabase ItemDatabase;   
        [Tooltip("能力卡池")]
        public AbilityDatabase abilityDatabase;
        [Tooltip("能力卡掉落比例")]
        [Range(0f, 1f)]
        public float abilityChance = 0.3f;

        [Header("宝箱类型")]
        public bool isBattleDrop = false;

        public GameObject promptUI;        // 可以做个简单的“按 E 开启”文本，没有就空着

        private bool _isPlayerInRange = false;
        private bool _isOpened = false;

        void Start()
        {
            if (promptUI != null) promptUI.SetActive(false);
            
        }

        void Update()
        {
            if (_isPlayerInRange && !_isOpened && Input.GetKeyDown(KeyCode.E))
            {
                if (!isBattleDrop && CheckForUnlootedBattleChests())
                {
                    Debug.LogWarning("请先拾取场上所有的战利品宝箱！");
                    // 这里可以让屏幕弹个警告 UI，或者播放个错误音效
                    return;
                }

                OpenChest();
            }
        }

         // 检查场上是否还有未开启的战斗宝箱
        private bool CheckForUnlootedBattleChests()
        {
            var allChests = FindObjectsOfType<Chest>();
            foreach (var chest in allChests)
            {
                if (chest != this && chest.isBattleDrop)
                    return true; // 发现还有战斗宝箱没开
            }
            return false;
        }

        void OpenChest()
        {
            _isOpened = true;
            if (promptUI != null) promptUI.SetActive(false);

            List<object> mixedRewards = new List<object>();

            for (int i = 0; i < 3; i++)
            {
                // 判定出能力卡还是数值卡
                if (Random.value < abilityChance && abilityDatabase != null && abilityDatabase.allAbilities.Count > 0)
                {
                    mixedRewards.Add(abilityDatabase.GetRandomAbility());
                }
                else if (ItemDatabase != null)
                {
                    mixedRewards.Add(ItemDatabase.GetRandomItem());
                }
            }

            if (mixedRewards.Count > 0 && Charge.UI.ChestUI.Instance != null)
            {
                Charge.UI.ChestUI.Instance.ShowChest(mixedRewards, isBattleDrop);
                Destroy(gameObject); 
            }
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _isPlayerInRange = true;
                if (promptUI != null) promptUI.SetActive(true);
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if (other.CompareTag("Player"))
            {
                _isPlayerInRange = false;
                if (promptUI != null) promptUI.SetActive(false);
            }
        }
    }
}