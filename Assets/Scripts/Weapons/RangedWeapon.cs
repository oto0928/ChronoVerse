using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.Weapons
{
    /// <summary>
    /// 遠距離武器（弓、銃、レーザー等）
    /// </summary>
    public class RangedWeapon : WeaponBase
    {
        [Header("遠距離攻撃設定")]
        [SerializeField] private GameObject projectilePrefab;
        [SerializeField] private Transform firePoint;
        [SerializeField] private float projectileSpeed = 20f;
        [SerializeField] private float maxRange = 50f;

        [Header("弾薬設定")]
        [SerializeField] private bool useAmmo = false;
        [SerializeField] private int maxAmmo = 30;
        [SerializeField] private int currentAmmo = 30;
        [SerializeField] private float reloadTime = 2f;
        
        private bool isReloading = false;

        [Header("精度設定")]
        [SerializeField] private float baseAccuracy = 0.95f;
        [SerializeField] private float movingAccuracyPenalty = 0.2f;

        protected override void PerformAttack()
        {
            // リロード中は攻撃不可
            if (isReloading) return;

            // 弾薬チェック
            if (useAmmo)
            {
                if (currentAmmo <= 0)
                {
                    Debug.Log("弾薬切れ！リロードが必要です");
                    StartReload();
                    return;
                }
                
                currentAmmo--;
            }

            // 発射位置の設定
            Vector3 spawnPosition = firePoint != null ? firePoint.position : transform.position;
            
            // カメラの向いている方向に発射
            Vector3 targetDirection = Camera.main.transform.forward;

            // 精度計算
            float accuracy = CalculateAccuracy();
            
            // 散弾を追加（精度に応じて）
            float spread = (1f - accuracy) * 10f;
            targetDirection = AddSpread(targetDirection, spread);

            // 発射物を生成
            if (projectilePrefab != null)
            {
                GameObject projectile = Instantiate(projectilePrefab, spawnPosition, Quaternion.LookRotation(targetDirection));
                
                // Projectileコンポーネントに情報を渡す
                Projectile proj = projectile.GetComponent<Projectile>();
                if (proj != null)
                {
                    proj.Initialize(CalculateDamage(), projectileSpeed, maxRange, gameObject.tag);
                }
            }
            else
            {
                // 発射物がない場合はレイキャスト攻撃
                PerformRaycastAttack(spawnPosition, targetDirection);
            }

            Debug.Log($"{weaponName} 発射！ (残弾: {currentAmmo}/{maxAmmo})");
        }

        /// <summary>
        /// レイキャスト攻撃（即着弾型）
        /// </summary>
        private void PerformRaycastAttack(Vector3 origin, Vector3 direction)
        {
            RaycastHit hit;
            
            if (Physics.Raycast(origin, direction, out hit, maxRange))
            {
                Debug.Log($"ヒット: {hit.collider.name}");

                // ダメージを与える
                var enemy = hit.collider.GetComponent<ChronoVerse.Enemy.EnemyBase>();
                if (enemy != null)
                {
                    enemy.TakeDamage(CalculateDamage(), transform.position);
                }

                PlayHitEffect(hit.point);

                // デバッグ用：弾道を可視化
                Debug.DrawLine(origin, hit.point, Color.red, 0.5f);
            }
            else
            {
                Debug.DrawRay(origin, direction * maxRange, Color.yellow, 0.5f);
            }
        }

        /// <summary>
        /// 精度を計算
        /// </summary>
        private float CalculateAccuracy()
        {
            float accuracy = baseAccuracy;

            // 移動中は精度が下がる
            CharacterController controller = GetComponentInParent<CharacterController>();
            if (controller != null && controller.velocity.magnitude > 0.1f)
            {
                accuracy -= movingAccuracyPenalty;
            }

            return Mathf.Clamp01(accuracy);
        }

        /// <summary>
        /// 散弾を追加
        /// </summary>
        private Vector3 AddSpread(Vector3 direction, float spreadAmount)
        {
            Vector3 spread = new Vector3(
                Random.Range(-spreadAmount, spreadAmount),
                Random.Range(-spreadAmount, spreadAmount),
                0
            );

            return (direction + spread).normalized;
        }

        /// <summary>
        /// リロード開始
        /// </summary>
        public void StartReload()
        {
            if (!useAmmo || isReloading || currentAmmo >= maxAmmo) return;

            Debug.Log($"{weaponName} リロード開始...");
            isReloading = true;
            Invoke(nameof(CompleteReload), reloadTime);
        }

        /// <summary>
        /// リロード完了
        /// </summary>
        private void CompleteReload()
        {
            currentAmmo = maxAmmo;
            isReloading = false;
            Debug.Log($"{weaponName} リロード完了！");
        }

        /// <summary>
        /// 弾薬を追加
        /// </summary>
        public void AddAmmo(int amount)
        {
            if (!useAmmo) return;
            currentAmmo = Mathf.Min(currentAmmo + amount, maxAmmo);
        }

        public override bool CanAttack()
        {
            if (isReloading) return false;
            if (useAmmo && currentAmmo <= 0) return false;
            return base.CanAttack();
        }

        /// <summary>
        /// 現在の弾薬数を取得
        /// </summary>
        public int GetCurrentAmmo()
        {
            return currentAmmo;
        }

        /// <summary>
        /// 最大弾薬数を取得
        /// </summary>
        public int GetMaxAmmo()
        {
            return maxAmmo;
        }
    }
}

