using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.Weapons
{
    /// <summary>
    /// 近接武器（剣、プラズマブレード等）
    /// </summary>
    public class MeleeWeapon : WeaponBase
    {
        [Header("近接攻撃設定")]
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private float attackAngle = 90f;
        [SerializeField] private bool useSweepAttack = true;

        [Header("コンボ設定")]
        [SerializeField] private int maxComboCount = 3;
        [SerializeField] private float comboResetTime = 1.5f;
        
        private int currentCombo = 0;
        private float lastComboTime = 0f;

        protected override void PerformAttack()
        {
            // コンボ管理
            if (Time.time - lastComboTime > comboResetTime)
            {
                currentCombo = 0;
            }

            currentCombo = (currentCombo % maxComboCount) + 1;
            lastComboTime = Time.time;

            Debug.Log($"{weaponName} 攻撃！ (コンボ {currentCombo}/{maxComboCount})");

            // 攻撃判定を少し遅延させる（アニメーションと同期）
            Invoke(nameof(DetectHit), 0.2f);
        }

        /// <summary>
        /// ヒット判定
        /// </summary>
        private void DetectHit()
        {
            Vector3 attackPosition = transform.position + transform.forward * (attackRange / 2f);
            Collider[] hits;

            if (useSweepAttack)
            {
                // 扇形の攻撃判定
                hits = Physics.OverlapSphere(attackPosition, attackRange, targetLayers);
                
                foreach (var hit in hits)
                {
                    // 攻撃角度内かチェック
                    Vector3 directionToTarget = (hit.transform.position - transform.position).normalized;
                    float angle = Vector3.Angle(transform.forward, directionToTarget);
                    
                    if (angle <= attackAngle / 2f)
                    {
                        ApplyDamage(hit.gameObject);
                    }
                }
            }
            else
            {
                // 球状の攻撃判定
                hits = Physics.OverlapSphere(attackPosition, attackRange, targetLayers);
                
                foreach (var hit in hits)
                {
                    ApplyDamage(hit.gameObject);
                }
            }
        }

        /// <summary>
        /// ダメージを適用
        /// </summary>
        private void ApplyDamage(GameObject target)
        {
            if (target == null) return;

            // 自分自身には攻撃しない
            if (target.transform.root == transform.root) return;

            float damage = CalculateDamage();

            // コンボボーナス
            damage *= (1f + (currentCombo - 1) * 0.1f);

            // ダメージを与える
            var enemy = target.GetComponent<ChronoVerse.Enemy.EnemyBase>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, transform.position);
                PlayHitEffect(target.transform.position);
                Debug.Log($"{target.name}に{damage}ダメージ");
            }

            // プレイヤーにも攻撃可能（フレンドリーファイア）
            var player = target.GetComponent<ChronoVerse.Player.PlayerStats>();
            if (player != null && target.CompareTag("Player") == false)
            {
                // 敵の攻撃の場合
                player.TakeDamage(damage, transform.position);
                PlayHitEffect(target.transform.position);
            }
        }

        /// <summary>
        /// 特殊攻撃（チャージアタック）
        /// </summary>
        public void ChargeAttack()
        {
            if (!CanAttack()) return;

            Debug.Log($"{weaponName} チャージ攻撃！");
            
            float chargedDamage = baseDamage * 2f;
            
            // 通常攻撃より広範囲
            Vector3 attackPosition = transform.position + transform.forward * attackRange;
            Collider[] hits = Physics.OverlapSphere(attackPosition, attackRange * 1.5f, targetLayers);

            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<ChronoVerse.Enemy.EnemyBase>();
                if (enemy != null)
                {
                    enemy.TakeDamage(chargedDamage, transform.position);
                    
                    // ノックバック効果
                    Vector3 knockbackDir = (hit.transform.position - transform.position).normalized;
                    // enemy.ApplyKnockback(knockbackDir, 10f);
                }
                
                PlayHitEffect(hit.transform.position);
            }

            lastAttackTime = Time.time;
        }

        protected override void OnDrawGizmosSelected()
        {
            base.OnDrawGizmosSelected();

            // 攻撃角度を可視化
            if (useSweepAttack)
            {
                Gizmos.color = Color.yellow;
                Vector3 forward = transform.forward * attackRange;
                
                // 扇形の両端
                Vector3 leftBound = Quaternion.Euler(0, -attackAngle / 2f, 0) * forward;
                Vector3 rightBound = Quaternion.Euler(0, attackAngle / 2f, 0) * forward;
                
                Gizmos.DrawLine(transform.position, transform.position + leftBound);
                Gizmos.DrawLine(transform.position, transform.position + rightBound);
            }
        }
    }
}

