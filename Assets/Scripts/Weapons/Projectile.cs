using UnityEngine;

namespace ChronoVerse.Weapons
{
    /// <summary>
    /// 発射物（矢、弾丸、魔法弾等）
    /// </summary>
    public class Projectile : MonoBehaviour
    {
        private float damage;
        private float speed;
        private float maxDistance;
        private string ownerTag;
        
        private Vector3 startPosition;
        private Rigidbody rb;
        private bool hasHit = false;

        [Header("エフェクト")]
        [SerializeField] private GameObject hitEffectPrefab;
        [SerializeField] private TrailRenderer trail;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody>();
                rb.useGravity = false;
            }
        }

        /// <summary>
        /// 発射物の初期化
        /// </summary>
        public void Initialize(float damage, float speed, float maxDistance, string ownerTag)
        {
            this.damage = damage;
            this.speed = speed;
            this.maxDistance = maxDistance;
            this.ownerTag = ownerTag;
            
            startPosition = transform.position;

            // 速度を設定
            if (rb != null)
            {
                rb.linearVelocity = transform.forward * speed;
            }

            // 一定時間後に自動削除
            Destroy(gameObject, maxDistance / speed + 1f);
        }

        private void Update()
        {
            // 最大射程を超えたら削除
            if (Vector3.Distance(startPosition, transform.position) >= maxDistance)
            {
                DestroyProjectile();
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (hasHit) return;

            // 発射者自身には当たらない
            if (other.CompareTag(ownerTag)) return;

            // 地形や障害物に当たった場合
            if (other.gameObject.layer == LayerMask.NameToLayer("Ground") ||
                other.gameObject.layer == LayerMask.NameToLayer("Wall"))
            {
                OnHit(other.transform.position, null);
                return;
            }

            // 敵に当たった場合
            var enemy = other.GetComponent<ChronoVerse.Enemy.EnemyBase>();
            if (enemy != null)
            {
                OnHit(other.transform.position, enemy.gameObject);
                return;
            }

            // プレイヤーに当たった場合（敵の攻撃）
            if (ownerTag == "Enemy")
            {
                var player = other.GetComponent<ChronoVerse.Player.PlayerStats>();
                if (player != null)
                {
                    player.TakeDamage(damage, startPosition);
                    OnHit(other.transform.position, other.gameObject);
                    return;
                }
            }
        }

        /// <summary>
        /// 衝突時の処理
        /// </summary>
        private void OnHit(Vector3 hitPosition, GameObject target)
        {
            if (hasHit) return;
            hasHit = true;

            // ダメージを与える
            if (target != null)
            {
                var enemy = target.GetComponent<ChronoVerse.Enemy.EnemyBase>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage, startPosition);
                    Debug.Log($"発射物が{target.name}に{damage}ダメージ");
                }
            }

            // ヒットエフェクトを再生
            if (hitEffectPrefab != null)
            {
                GameObject effect = Instantiate(hitEffectPrefab, hitPosition, Quaternion.identity);
                Destroy(effect, 2f);
            }

            // 発射物を削除
            DestroyProjectile();
        }

        /// <summary>
        /// 発射物を削除
        /// </summary>
        private void DestroyProjectile()
        {
            // トレイルがある場合は残す
            if (trail != null)
            {
                trail.transform.SetParent(null);
                Destroy(trail.gameObject, trail.time);
            }

            Destroy(gameObject);
        }
    }
}

