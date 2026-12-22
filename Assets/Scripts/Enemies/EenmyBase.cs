// EnemyBase.cs
// 所有敌人的通用基类。包含血量、扣血、闪烁、击退、死亡逻辑。
// 具体敌人（僵尸、Boss）继承它，只写自己特有的行为。

using UnityEngine;
using Charge.Combat;
using Charge.Core;
using Charge.Items;
using Charge.Stats;
using UnityEngine.UIElements;
using System.Threading.Tasks;

namespace Charge.Enemies
{

    public enum EnemyRank
    {
        Normal,
        Elite, // 精英
        Boss, 
        Special // 每个特殊怪都有自己的标识
    }

    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    //       ↑ abstract：抽象类，不能直接挂到物体上，必须被继承
    {
        // ==================== 公共参数 ====================
        [Header("怪物类型与标识")]
        public EnemyRank rank = EnemyRank.Normal;
        [Tooltip("仅当阶级为Special时生效,自定义头顶标识")]
        public Sprite specialIcon;

        [Header("掉落物")]
        public GameObject itemPickupPrefab;
        public ItemDatabase itemDatabase;
        [Range(0f, 1f)]
        public float dropChance = 0.2f;
        public GameObject eliteChestPrefab;
        [Range(0f, 1f)]
        public float eliteChestChance = 0.3f;

        public GameObject bossChestPrefab;

        [Header("受击反馈")]
        public Color flashColor = Color.red;
        public float flashDuration = 0.1f;
        public float knockbackDamping = 5f;

        [Header("攻击附带状态")]
        public StatusEffectData contactAttackStatus;

        [Header("UI反馈")]
        public GameObject damagePopupPrefab;
        public GameObject healthBarPrefab;

        // ==================== 受保护的字段 ====================
        protected EntityStats _stats;
        protected Transform _playerTransform;
        protected float _hp;
        protected SpriteRenderer _sr;
        protected Rigidbody2D _rb;
        protected Color _originalColor;
        protected float _flashTimer;
        protected float CurrentMoveSpeed => _stats != null ? _stats.Get(StatType.MoveSpeed) : 0f;

        // IDamageable 的实现
        public bool isAlive => _hp > 0f;


        public float GetHealthRatio()
        {
            float maxHealth = _stats.Get(StatType.MaxHealth);
            if (maxHealth <= 0) return 0f;
            return _hp / maxHealth;
        }

        // protected virtual：子类可以 override 并加自己的逻辑
        protected virtual void Awake()
        {
            _stats = GetComponent<EntityStats>();

            _hp = _stats.Get(StatType.MaxHealth);
            _sr = GetComponent<SpriteRenderer>();
            _rb = GetComponent<Rigidbody2D>();
            _originalColor = _sr.color;

            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.linearDamping = knockbackDamping;

            // 生成血条
            if (healthBarPrefab != null)
            {
                // 下面这一句已经调用了Awake()
                GameObject hb = Instantiate(healthBarPrefab, transform.position + new Vector3(0, 0f, 0), Quaternion.identity);
                hb.transform.SetParent(transform); 
                hb.transform.localPosition = new Vector3(0, 0.2f, 0); 

                if (hb.TryGetComponent<EnemyHealthBar>(out var healthBar))
                {
                    healthBar.Init(this);
                }
            }

            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _playerTransform = playerObj.transform;

            // 向 LevelManager 报道
            if (LevelManager.Instance != null)
                LevelManager.Instance.RegisterEnemy(this);
        }

        protected virtual void Update()
        {
            // 闪烁计时（所有敌人通用的视觉反馈）
            if (_flashTimer > 0f)
            {
                _flashTimer -= Time.deltaTime;
                if (_flashTimer <= 0f)
                {
                    _sr.color = _originalColor;
                }
            }

            // 根据玩家位置进行左右翻转
            if (_playerTransform != null)
            {
                if (_playerTransform.position.x < transform.position.x)
                    _sr.flipX = true;   // 玩家在左，敌人翻转(默认敌人素材初始向右)
                else  _sr.flipX = false;
            }
        }

        // ==================== 受击逻辑 ====================
        public virtual void TakeDamage(DamageInfo info)
        {
            _hp -= info.amount;

            // 闪烁
            _sr.color = flashColor;
            _flashTimer = flashDuration;

            // 击退
            if (info.knockbackForce > 0f)
            {
                _rb.AddForce(info.knockbackDir * info.knockbackForce, ForceMode2D.Impulse);
            }

            // 生成飘字
            if (damagePopupPrefab != null)
            {
                GameObject popupObj = Instantiate(damagePopupPrefab, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
                if (popupObj.TryGetComponent<UI.DamagePopup>(out var popup))
                {
                    // 敌人受伤显示金黄色
                    popup.Setup(info.amount, new Color(1f, 0.8f, 0f));
                }
            }

             // 接收多个状态
            if (info.statusesToApply != null && info.statusesToApply.Length > 0)
            {
                if (TryGetComponent<Charge.Combat.StatusEffectManager>(out var statusMgr))
                {
                    foreach (var status in info.statusesToApply)
                    {
                        if (status != null)
                            statusMgr.AddStatus(status);
                    }
                }
            }

            if (_hp <= 0f) Die();
        }

        // ==================== 死亡 ====================
        // protected virtual：子类可以重写死亡行为（比如 Boss 死前放个爆炸）
        protected virtual void Die()
        {
            if (rank == EnemyRank.Elite && Random.value <= eliteChestChance && eliteChestPrefab != null)
            {
                SpawnChest(eliteChestPrefab);
            }
            else if (rank == EnemyRank.Boss && bossChestPrefab != null)
            {
                SpawnChest(bossChestPrefab);
            }

            if (PotionDropManager.Instance != null && itemPickupPrefab != null && itemDatabase != null)
            {
                ItemData potion = PotionDropManager.Instance.RollPotionDrop(itemDatabase, dropChance);
                if (potion != null)
                {
                    Transform roomParent = RoomManager.Instance?.CurrentRoomInstance?.transform;
                    GameObject drop = Instantiate(itemPickupPrefab, transform.position, Quaternion.identity, roomParent);
                    if (drop.TryGetComponent<ItemPickup>(out var pickup))
                        pickup.Init(potion);
                }
            }

            if (LevelManager.Instance != null)
                LevelManager.Instance.OnEnemyKilled(this);

            GameEvents.RaiseEnemyKilled(); // 通知事件管理器

            // 全局游戏记录
            Core.RunStats.EnemiesKilled++;
            if (rank == EnemyRank.Elite)
                Core.RunStats.ElitesKilled++;

            Destroy(gameObject);
        }

        void SpawnChest(GameObject chestPrefab)
        {
            Transform roomParent = RoomManager.Instance?.CurrentRoomInstance?.transform;
            Instantiate(chestPrefab, transform.position, Quaternion.identity, roomParent);
            Debug.Log($"<color=purple>[{name}] 掉落了战斗宝箱！</color>");
        }

        void DropItem()
        {
            ItemData randomItem = itemDatabase.GetRandomItem();
            if (randomItem == null) return;

            // 获取当前房间的 Transform
            Transform roomParent = RoomManager.Instance?.CurrentRoomInstance?.transform;
            GameObject drop = Instantiate(itemPickupPrefab, transform.position, Quaternion.identity, roomParent);
            
            if (drop.TryGetComponent<ItemPickup>(out var pickup))
            {
                // 以前是这样：pickup.data = randomItem;
                // 现在改成调用 Init：
                pickup.Init(randomItem); 
            }
        }

        // 关卡难度上升
        /// <summary>根据关卡数放大敌人的属性</summary>
        public void ApplyLevelScaling(float healthMultiplier)
        {
            // 通过面板加一个永久的百分比最大生命值 Buff
            float percentIncrease = healthMultiplier - 1f;
            _stats.AddModifier(new StatModifier
            {
                statType = StatType.MaxHealth,
                value = percentIncrease,
                isPercent = true,
                sourceId = "LevelScaling",
                durationType = ModifierDuration.Permanent
            });
            
            // 加成后，当前血量也同步回满
            _hp = _stats.Get(StatType.MaxHealth); 
        }

        // 给玩家上状态
        protected void ApplyContactStatus(GameObject playerObj)
        {
            if (contactAttackStatus != null && playerObj.TryGetComponent<StatusEffectManager>(out var statusMgr))
            {
                statusMgr.AddStatus(contactAttackStatus);
            }
        }

        // 给变异敌人上颜色
        public void SetOriginanlColor(Color color)
        {
            if (color != null)
                _originalColor = color;
        }
    }
}