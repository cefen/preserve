using System.Collections.Generic;
using UnityEngine;
using Charge.Items;
using Charge.Stats;
using Charge.Core;
using Charge.Player;
using Unity.VisualScripting;

namespace Charge.UI
{
    public class ChestUI : MonoBehaviour
    {
        [Header("引用")]
        public GameObject chestPanel;
        public GameObject cardPrefab;      // 刚才做的 RewardCard 预制体
        public Transform cardContainer;    // 放置卡片的父节点

        // 单例模式ChestUI
        public static ChestUI Instance { get; private set; }
        void Awake()
        {
            Instance = this;
        }

        private List<RewardCardUI> _currentCards = new List<RewardCardUI>();
        private bool _currentIsBattleDrop = false;
        public void ShowChest(List<object> rewards, bool isBattleDrop = false)
        {

            if (chestPanel != null)
                chestPanel.SetActive(true);
            Time.timeScale = 0f; // 暂停游戏
            Cursor.visible = true; 
            Cursor.lockState = CursorLockMode.None;
            _currentIsBattleDrop = isBattleDrop;

            foreach (Transform child in cardContainer)
            {
                Destroy(child.gameObject);
            }
            _currentCards.Clear();

            foreach (var item in rewards)
            {
                GameObject cardObj = Instantiate(cardPrefab, cardContainer);
                RewardCardUI cardUI = cardObj.GetComponent<RewardCardUI>();
                cardUI.Setup(item, this);
                _currentCards.Add(cardUI);
            }
        }

        public void OnCardSelected(object selectedData)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;

            if (selectedData is ItemData itemData)
            {
                var stats = player.GetComponent<EntityStats>();
                var health = player.GetComponent<PlayerHealth>();

                if (itemData.healAmount > 0 && health != null) health.Heal(itemData.healAmount);

                if (stats != null && itemData.modifiers != null)
                {
                    foreach (var m in itemData.modifiers)
                    {
                        var mod = m;
                        mod.sourceId = itemData.itemName;
                        stats.AddModifier(mod);
                        RunData.PermanentModifiers.Add(mod); // 如果你有这行的话
                    }
                }
            }
            else if (selectedData is AbilityData abilityData)
            {
                var abilityManager = player.GetComponent<PlayerAbilityManager>();
                if (abilityManager != null)
                {
                    abilityManager.AddAbility(abilityData);
                }
            }

            Time.timeScale = 1f;
            chestPanel.SetActive(false);

            // 如果不是敌人掉落的宝箱，激活传送门
            if (!_currentIsBattleDrop)
            {
                var portal = FindObjectOfType<Rooms.Portal>();
                if (portal != null) portal.SetActiveState(true);
            }
        }
    

    }
}