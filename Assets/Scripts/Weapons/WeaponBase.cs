using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.TimeTravel;

namespace ChronoVerse.Weapons
{
    /// <summary>
    /// 武器の基底クラス
    /// </summary>
    public abstract class WeaponBase : MonoBehaviour
    {
        [Header("武器情報")]
        [SerializeField] protected string weaponName = "Unknown Weapon";
        [SerializeField] protected WeaponType weaponType;
        [SerializeField] protected TimeEra requiredEra;

        [Header("武器性能")]
        [SerializeField] protected float baseDamage = 10f;
        [SerializeField] protected float attackSpeed = 1f;
        [SerializeField] protected float attackRange = 2f;
        [SerializeField] protected float criticalChance = 0.1f;
        [SerializeField] protected float criticalMultiplier = 2f;

        [Header("マナコスト")]
        [SerializeField] protected float manaCost = 0f;

        [Header("エフェクト")]
        [SerializeField] protected GameObject attackEffectPrefab;
        [SerializeField] protected AudioClip attackSound;
        [SerializeField] protected AudioClip hitSound;

        [Header("アニメーション")]
        [SerializeField] protected string attackAnimationTrigger = "Attack";

        protected float lastAttackTime = -999f;
        protected bool isAttacking = false;
        protected Animator animator;

        protected virtual void Awake()
        {
            animator = GetComponentInParent<Animator>();
        }

        /// <summary>
        /// 攻撃可能かチェック
        /// </summary>
        public virtual bool CanAttack()
        {
            // 攻撃速度に基づいたクールダウン
            float cooldown = 1f / attackSpeed;
            if (Time.time - lastAttackTime < cooldown)
            {
                return false;
            }

            // 攻撃モーション中は攻撃不可
            if (isAttacking)
            {
                return false;
            }

            // 時代が合っているかチェック
            if (TimeTravelManager.Instance != null)
            {
                if (TimeTravelManager.Instance.GetCurrentEra() != requiredEra)
                {
                    Debug.Log($"{weaponName}は{requiredEra}の時代でしか使用できません");
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 攻撃を実行
        /// </summary>
        public virtual void Attack()
        {
            if (!CanAttack()) return;

            lastAttackTime = Time.time;
            isAttacking = true;

            // アニメーション再生
            if (animator != null)
            {
                animator.SetTrigger(attackAnimationTrigger);
            }

            // サウンド再生
            if (AudioManager.Instance != null && attackSound != null)
            {
                AudioManager.Instance.PlaySFX(attackSound);
            }

            // 実際の攻撃処理（派生クラスで実装）
            PerformAttack();
        }

        /// <summary>
        /// 実際の攻撃処理（派生クラスでオーバーライド）
        /// </summary>
        protected abstract void PerformAttack();

        /// <summary>
        /// ダメージを計算
        /// </summary>
        protected float CalculateDamage()
        {
            float damage = baseDamage;

            // クリティカルヒット判定
            if (Random.value < criticalChance)
            {
                damage *= criticalMultiplier;
                Debug.Log("クリティカルヒット！");
            }

            return damage;
        }

        /// <summary>
        /// 攻撃モーション終了（アニメーションイベントから呼び出し）
        /// </summary>
        public virtual void OnAttackEnd()
        {
            isAttacking = false;
        }

        /// <summary>
        /// ヒットエフェクトを再生
        /// </summary>
        protected void PlayHitEffect(Vector3 position)
        {
            if (attackEffectPrefab != null)
            {
                GameObject effect = Instantiate(attackEffectPrefab, position, Quaternion.identity);
                Destroy(effect, 2f);
            }

            if (AudioManager.Instance != null && hitSound != null)
            {
                AudioManager.Instance.PlaySFX3D(hitSound, position);
            }
        }

        /// <summary>
        /// 武器情報を取得
        /// </summary>
        public WeaponData GetWeaponData()
        {
            return new WeaponData
            {
                weaponName = weaponName,
                weaponType = weaponType,
                damage = baseDamage,
                attackSpeed = attackSpeed,
                era = requiredEra
            };
        }

        protected virtual void OnDrawGizmosSelected()
        {
            // 攻撃範囲を可視化
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
        }
    }
}

