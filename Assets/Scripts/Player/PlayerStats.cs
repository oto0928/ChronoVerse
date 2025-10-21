using UnityEngine;
using UnityEngine.UI;
using ChronoVerse.Core;
using System;

namespace ChronoVerse.Player
{
    /// <summary>
    /// プレイヤーのステータスと体力・マナ管理
    /// </summary>
    public class PlayerStats : MonoBehaviour
    {
        [Header("ステータス参照")]
        private PlayerData playerData;

        [Header("回復設定")]
        [SerializeField] private float healthRegenRate = 5f; // 戦闘外の回復速度
        [SerializeField] private float manaRegenRate = 10f;  // マナ自動回復速度
        [SerializeField] private float regenDelay = 5f;      // ダメージ後の回復開始までの時間

        private float timeSinceLastDamage = 0f;
        private bool isInCombat = false;

        // イベント
        public static event Action<float, float> OnHealthChanged;  // 現在HP, 最大HP
        public static event Action<float, float> OnManaChanged;    // 現在MP, 最大MP
        public static event Action OnPlayerDeath;
        public static event Action<int> OnLevelUp;

        private void Start()
        {
            // SaveSystemからプレイヤーデータを取得
            if (SaveSystem.Instance != null)
            {
                playerData = SaveSystem.Instance.GetPlayerData();
            }
            else
            {
                // SaveSystemがない場合は新規データを作成
                playerData = new PlayerData();
            }

            // UIに初期値を通知
            OnHealthChanged?.Invoke(playerData.currentHealth, playerData.maxHealth);
            OnManaChanged?.Invoke(playerData.currentMana, playerData.maxMana);
        }

        private void Update()
        {
            HandleRegeneration();
        }

        /// <summary>
        /// 自動回復処理
        /// </summary>
        private void HandleRegeneration()
        {
            timeSinceLastDamage += Time.deltaTime;

            // 戦闘外の自動回復
            if (timeSinceLastDamage >= regenDelay)
            {
                isInCombat = false;

                // 体力回復
                if (playerData.currentHealth < playerData.maxHealth)
                {
                    Heal(healthRegenRate * Time.deltaTime);
                }
            }

            // マナは常に回復
            if (playerData.currentMana < playerData.maxMana)
            {
                RestoreMana(manaRegenRate * Time.deltaTime);
            }
        }

        /// <summary>
        /// ダメージを受ける
        /// </summary>
        public void TakeDamage(float damage, Vector3 damageSource = default)
        {
            if (playerData == null) return;

            playerData.TakeDamage(damage);
            timeSinceLastDamage = 0f;
            isInCombat = true;

            OnHealthChanged?.Invoke(playerData.currentHealth, playerData.maxHealth);

            Debug.Log($"プレイヤーがダメージを受けた: {damage} (残りHP: {playerData.currentHealth}/{playerData.maxHealth})");

            // ノックバック効果（オプション）
            if (damageSource != default)
            {
                Vector3 knockbackDirection = (transform.position - damageSource).normalized;
                PlayerController controller = GetComponent<PlayerController>();
                if (controller != null)
                {
                    controller.ApplyKnockback(knockbackDirection, 5f);
                }
            }

            // 死亡判定
            if (playerData.currentHealth <= 0)
            {
                Die();
            }
        }

        /// <summary>
        /// 回復
        /// </summary>
        public void Heal(float amount)
        {
            if (playerData == null) return;

            playerData.Heal(amount);
            OnHealthChanged?.Invoke(playerData.currentHealth, playerData.maxHealth);
        }

        /// <summary>
        /// マナを消費
        /// </summary>
        public bool UseMana(float amount)
        {
            if (playerData == null) return false;

            bool success = playerData.UseMana(amount);
            if (success)
            {
                OnManaChanged?.Invoke(playerData.currentMana, playerData.maxMana);
            }
            return success;
        }

        /// <summary>
        /// マナを回復
        /// </summary>
        public void RestoreMana(float amount)
        {
            if (playerData == null) return;

            playerData.RestoreMana(amount);
            OnManaChanged?.Invoke(playerData.currentMana, playerData.maxMana);
        }

        /// <summary>
        /// 経験値を追加
        /// </summary>
        public void AddExperience(float amount)
        {
            if (playerData == null) return;

            bool leveledUp = playerData.AddExperience(amount);
            
            if (leveledUp)
            {
                Debug.Log($"レベルアップ！ 現在レベル: {playerData.level}");
                OnLevelUp?.Invoke(playerData.level);
                
                // レベルアップ時にHP/MPを全回復
                playerData.currentHealth = playerData.maxHealth;
                playerData.currentMana = playerData.maxMana;
                
                OnHealthChanged?.Invoke(playerData.currentHealth, playerData.maxHealth);
                OnManaChanged?.Invoke(playerData.currentMana, playerData.maxMana);
            }
        }

        /// <summary>
        /// プレイヤーの死亡処理
        /// </summary>
        private void Die()
        {
            Debug.Log("プレイヤーが死亡しました");
            
            OnPlayerDeath?.Invoke();

            // アニメーション再生（実装時）
            PlayerAnimationController animController = GetComponent<PlayerAnimationController>();
            if (animController != null)
            {
                animController.TriggerDeath();
            }

            // 移動を無効化
            PlayerController controller = GetComponent<PlayerController>();
            if (controller != null)
            {
                controller.SetMovementEnabled(false);
            }

            // ゲームオーバー状態に遷移
            if (GameManager.Instance != null)
            {
                Invoke(nameof(ShowGameOver), 2f);
            }
        }

        /// <summary>
        /// ゲームオーバー画面を表示
        /// </summary>
        private void ShowGameOver()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGameState(GameState.GameOver);
            }
        }

        /// <summary>
        /// プレイヤーデータを取得
        /// </summary>
        public PlayerData GetPlayerData()
        {
            return playerData;
        }

        /// <summary>
        /// 現在戦闘中か
        /// </summary>
        public bool IsInCombat()
        {
            return isInCombat;
        }

        /// <summary>
        /// デバッグ用：ステータスを表示
        /// </summary>
        private void OnGUI()
        {
            if (GameManager.Instance != null && GameManager.Instance.debugMode && playerData != null)
            {
                GUILayout.BeginArea(new Rect(10, 10, 300, 200));
                GUILayout.Label($"レベル: {playerData.level}");
                GUILayout.Label($"HP: {playerData.currentHealth:F0}/{playerData.maxHealth:F0}");
                GUILayout.Label($"MP: {playerData.currentMana:F0}/{playerData.maxMana:F0}");
                GUILayout.Label($"経験値: {playerData.experience:F0}/{playerData.experienceToNextLevel:F0}");
                GUILayout.Label($"攻撃力: {playerData.attackPower}");
                GUILayout.Label($"防御力: {playerData.defensePower}");
                GUILayout.Label($"現在の時代: {playerData.currentEra}");
                GUILayout.EndArea();
            }
        }
    }
}

