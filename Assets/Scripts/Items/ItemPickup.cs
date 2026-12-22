// ItemPickup.cs
using UnityEngine;
using Charge.Stats;   
using Charge.Player;

namespace Charge.Items
{
    [RequireComponent(typeof(Collider2D))]
    public class ItemPickup : MonoBehaviour
    {
        [Header("道具数据")]
        public ItemData data;

        [Header("视觉")]
        public float bobAmplitude = 0.15f;
        public float bobFrequency = 2f;

        Vector3 _initialPosition;

        void Awake()
        {
            _initialPosition = transform.position;

            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        public void Init(ItemData itemData)
        {
            data = itemData;

            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && data != null)
            {
                if (data.icon != null)
                {
                    // 有图标就用图标
                    sr.sprite = data.icon;
                    sr.color = Color.white;
                }
                else
                {
                    sr.color = data.pickupColor;
                }
            }
        }

        void Update()
        {
            float offset = Mathf.Sin(Time.time * bobFrequency) * bobAmplitude;
            transform.position = _initialPosition + new Vector3(0f, offset, 0f);
        }

        void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.TryGetComponent<EntityStats>(out var stats)) return;

            if (data.isPotion)
            {
                var potionInv = other.GetComponent<Player.PotionInventory>();
                if (potionInv != null)
                {
                    if (potionInv.TryAddPotion(data))
                    {
                        Destroy(gameObject);
                    }
                    else
                    {
                        // Debug.Log("药水栏满了，无法拾取！");
                    }
                }
                return; 
            }

            ApplyTo(stats);
            ItemEvents.RaiseItemPicked(data);
            Destroy(gameObject);
        }

        void ApplyTo(EntityStats stats)
        {
            if (data == null) return;

            if (data.modifiers != null)
            {
                foreach(var m in data.modifiers)
                {
                    var mod = m;
                    mod.sourceId = data.itemName;
                    stats.AddModifier(mod);
                }
            }

            if (data.healAmount != 0)
            {
                var health = stats.GetComponent<PlayerHealth>();
                if (health != null) 
                {
                    // 计算最终要变化的数值（正数回血，负数扣血）
                    float finalAmount = data.isHealPercent ? data.healAmount * health.MaxHealth : data.healAmount;
                    
                    health.Heal(finalAmount); 
                }
            }
        }
    }
}