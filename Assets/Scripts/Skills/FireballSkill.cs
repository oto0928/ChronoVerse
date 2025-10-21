using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.Weapons;

namespace ChronoVerse.Skills
{
    /// <summary>
    /// ファイアボールスキル（過去の魔法）
    /// </summary>
    public class FireballSkill : SkillBase
    {
        [Header("ファイアボール設定")]
        [SerializeField] private GameObject fireballPrefab;
        [SerializeField] private float damage = 30f;
        [SerializeField] private float projectileSpeed = 15f;
        [SerializeField] private float explosionRadius = 3f;

        protected override void PerformSkill()
        {
            // ファイアボールを発射
            Vector3 spawnPosition = transform.position + transform.forward + Vector3.up;
            Vector3 direction = Camera.main.transform.forward;

            if (fireballPrefab != null)
            {
                GameObject fireball = Instantiate(fireballPrefab, spawnPosition, Quaternion.LookRotation(direction));
                
                // Projectileコンポーネントを設定
                Projectile proj = fireball.GetComponent<Projectile>();
                if (proj != null)
                {
                    float scaledDamage = damage * (1f + (skillLevel - 1) * 0.2f);
                    proj.Initialize(scaledDamage, projectileSpeed, 50f, "Player");
                }

                // 爆発エフェクトを追加（着弾時）
                FireballExplosion explosion = fireball.AddComponent<FireballExplosion>();
                explosion.Initialize(damage, explosionRadius);
            }
            else
            {
                Debug.LogWarning("FireballSkill: ファイアボールのプレハブが設定されていません");
            }
        }

        protected override void OnLevelUp()
        {
            base.OnLevelUp();
            
            // レベルに応じてダメージと範囲を強化
            damage += 5f;
            explosionRadius += 0.3f;
        }
    }

    /// <summary>
    /// ファイアボールの爆発処理
    /// </summary>
    public class FireballExplosion : MonoBehaviour
    {
        private float damage;
        private float radius;

        public void Initialize(float damage, float radius)
        {
            this.damage = damage;
            this.radius = radius;
        }

        private void OnDestroy()
        {
            // 範囲内の敵にダメージ
            Collider[] hits = Physics.OverlapSphere(transform.position, radius);
            
            foreach (var hit in hits)
            {
                var enemy = hit.GetComponent<ChronoVerse.Enemy.EnemyBase>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, transform.position);
                }
            }
        }
    }
}

