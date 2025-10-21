using UnityEngine;
using UnityEngine.AI;
using ChronoVerse.Core;
using ChronoVerse.Player;
using ChronoVerse.TimeTravel;

namespace ChronoVerse.Enemy
{
    /// <summary>
    /// 敵キャラクターの基底クラス
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyBase : MonoBehaviour
    {
        [Header("敵情報")]
        [SerializeField] protected string enemyName = "Enemy";
        [SerializeField] protected TimeEra era = TimeEra.Past;

        [Header("ステータス")]
        [SerializeField] protected float maxHealth = 100f;
        [SerializeField] protected float currentHealth = 100f;
        [SerializeField] protected float attackDamage = 10f;
        [SerializeField] protected float attackRange = 2f;
        [SerializeField] protected float attackCooldown = 1.5f;

        [Header("移動")]
        [SerializeField] protected float moveSpeed = 3.5f;
        [SerializeField] protected float chaseRange = 10f;
        [SerializeField] protected float stopChaseDistance = 15f;

        [Header("報酬")]
        [SerializeField] protected float experienceReward = 50f;
        [SerializeField] protected GameObject[] dropItems;

        [Header("エフェクト")]
        [SerializeField] protected GameObject deathEffectPrefab;
        [SerializeField] protected AudioClip attackSound;
        [SerializeField] protected AudioClip hurtSound;
        [SerializeField] protected AudioClip deathSound;

        // コンポーネント
        protected NavMeshAgent navAgent;
        protected Animator animator;

        // 状態
        protected GameObject player;
        protected EnemyState currentState = EnemyState.Idle;
        protected float lastAttackTime = -999f;
        protected bool isDead = false;

        // 時間停止
        protected float timeSlowFactor = 1f;
        protected float originalSpeed;

        protected virtual void Awake()
        {
            navAgent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
            originalSpeed = moveSpeed;
        }

        protected virtual void Start()
        {
            // プレイヤーを探す
            player = GameObject.FindGameObjectWithTag("Player");

            // NavMeshAgentの設定
            if (navAgent != null)
            {
                navAgent.speed = moveSpeed;
            }

            currentHealth = maxHealth;
        }

        protected virtual void Update()
        {
            if (isDead) return;

            // 時代が合わない場合は非アクティブ
            if (TimeTravelManager.Instance != null)
            {
                bool shouldBeActive = (TimeTravelManager.Instance.GetCurrentEra() == era);
                if (!shouldBeActive)
                {
                    gameObject.SetActive(false);
                    return;
                }
                else if (!gameObject.activeSelf)
                {
                    gameObject.SetActive(true);
                }
            }

            UpdateAI();
        }

        /// <summary>
        /// AIの更新
        /// </summary>
        protected virtual void UpdateAI()
        {
            if (player == null) return;

            float distanceToPlayer = Vector3.Distance(transform.position, player.transform.position);

            switch (currentState)
            {
                case EnemyState.Idle:
                    if (distanceToPlayer <= chaseRange)
                    {
                        SetState(EnemyState.Chase);
                    }
                    break;

                case EnemyState.Chase:
                    if (distanceToPlayer > stopChaseDistance)
                    {
                        SetState(EnemyState.Idle);
                    }
                    else if (distanceToPlayer <= attackRange)
                    {
                        SetState(EnemyState.Attack);
                    }
                    else
                    {
                        ChasePlayer();
                    }
                    break;

                case EnemyState.Attack:
                    if (distanceToPlayer > attackRange * 1.5f)
                    {
                        SetState(EnemyState.Chase);
                    }
                    else
                    {
                        AttackPlayer();
                    }
                    break;
            }
        }

        /// <summary>
        /// 状態を変更
        /// </summary>
        protected virtual void SetState(EnemyState newState)
        {
            currentState = newState;

            if (animator != null)
            {
                animator.SetInteger("State", (int)newState);
            }
        }

        /// <summary>
        /// プレイヤーを追跡
        /// </summary>
        protected virtual void ChasePlayer()
        {
            if (navAgent != null && player != null)
            {
                navAgent.SetDestination(player.transform.position);
                navAgent.isStopped = false;
            }
        }

        /// <summary>
        /// プレイヤーを攻撃
        /// </summary>
        protected virtual void AttackPlayer()
        {
            if (navAgent != null)
            {
                navAgent.isStopped = true;
            }

            // プレイヤーの方を向く
            Vector3 direction = (player.transform.position - transform.position).normalized;
            direction.y = 0;
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }

            // 攻撃クールダウンチェック
            if (Time.time - lastAttackTime >= attackCooldown)
            {
                PerformAttack();
                lastAttackTime = Time.time;
            }
        }

        /// <summary>
        /// 実際の攻撃処理
        /// </summary>
        protected virtual void PerformAttack()
        {
            if (animator != null)
            {
                animator.SetTrigger("Attack");
            }

            if (AudioManager.Instance != null && attackSound != null)
            {
                AudioManager.Instance.PlaySFX3D(attackSound, transform.position);
            }

            // ダメージを与える（アニメーションイベントで呼ぶこともできる）
            Invoke(nameof(DealDamageToPlayer), 0.5f);
        }

        /// <summary>
        /// プレイヤーにダメージを与える
        /// </summary>
        protected virtual void DealDamageToPlayer()
        {
            if (player == null) return;

            float distance = Vector3.Distance(transform.position, player.transform.position);
            if (distance <= attackRange * 1.2f)
            {
                var playerStats = player.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.TakeDamage(attackDamage, transform.position);
                }
            }
        }

        /// <summary>
        /// ダメージを受ける
        /// </summary>
        public virtual void TakeDamage(float damage, Vector3 damageSource)
        {
            if (isDead) return;

            currentHealth -= damage;

            Debug.Log($"{enemyName}が{damage}ダメージを受けた (残りHP: {currentHealth}/{maxHealth})");

            // ヒットエフェクト
            if (animator != null)
            {
                animator.SetTrigger("Hit");
            }

            if (AudioManager.Instance != null && hurtSound != null)
            {
                AudioManager.Instance.PlaySFX3D(hurtSound, transform.position);
            }

            // 死亡判定
            if (currentHealth <= 0)
            {
                Die();
            }
            else
            {
                // プレイヤーを追跡開始
                if (currentState == EnemyState.Idle)
                {
                    SetState(EnemyState.Chase);
                }
            }
        }

        /// <summary>
        /// 死亡処理
        /// </summary>
        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;

            Debug.Log($"{enemyName}が倒された");

            // 死亡アニメーション
            if (animator != null)
            {
                animator.SetTrigger("Death");
            }

            // サウンド
            if (AudioManager.Instance != null && deathSound != null)
            {
                AudioManager.Instance.PlaySFX3D(deathSound, transform.position);
            }

            // NavMeshAgentを無効化
            if (navAgent != null)
            {
                navAgent.enabled = false;
            }

            // 経験値を付与
            if (player != null)
            {
                var playerStats = player.GetComponent<PlayerStats>();
                if (playerStats != null)
                {
                    playerStats.AddExperience(experienceReward);
                }

                // プレイヤーデータの統計更新
                if (SaveSystem.Instance != null)
                {
                    PlayerData data = SaveSystem.Instance.GetPlayerData();
                    data.enemiesDefeated++;
                }
            }

            // アイテムドロップ
            DropItems();

            // 死亡エフェクト
            if (deathEffectPrefab != null)
            {
                Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            }

            // オブジェクトを削除
            Destroy(gameObject, 3f);
        }

        /// <summary>
        /// アイテムをドロップ
        /// </summary>
        protected virtual void DropItems()
        {
            if (dropItems != null && dropItems.Length > 0)
            {
                foreach (var item in dropItems)
                {
                    if (item != null && Random.value < 0.5f) // 50%の確率でドロップ
                    {
                        Vector3 dropPosition = transform.position + Vector3.up + Random.insideUnitSphere * 0.5f;
                        Instantiate(item, dropPosition, Quaternion.identity);
                    }
                }
            }
        }

        /// <summary>
        /// 時間減速を適用
        /// </summary>
        public virtual void ApplyTimeSlow(float factor)
        {
            timeSlowFactor = factor;
            
            if (navAgent != null)
            {
                navAgent.speed = originalSpeed * timeSlowFactor;
            }

            if (animator != null)
            {
                animator.speed = timeSlowFactor;
            }
        }

        /// <summary>
        /// 時間減速を解除
        /// </summary>
        public virtual void RemoveTimeSlow()
        {
            timeSlowFactor = 1f;
            
            if (navAgent != null)
            {
                navAgent.speed = originalSpeed;
            }

            if (animator != null)
            {
                animator.speed = 1f;
            }
        }

        protected virtual void OnDrawGizmosSelected()
        {
            // 攻撃範囲
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);

            // 追跡範囲
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, chaseRange);

            // 追跡停止範囲
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, stopChaseDistance);
        }
    }

    /// <summary>
    /// 敵の状態
    /// </summary>
    public enum EnemyState
    {
        Idle = 0,
        Chase = 1,
        Attack = 2,
        Hurt = 3,
        Death = 4
    }
}

