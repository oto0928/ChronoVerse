using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ChronoVerse.Player;
using ChronoVerse.Core;
using ChronoVerse.TimeTravel;

namespace ChronoVerse.UI
{
    /// <summary>
    /// プレイヤーHUDの管理
    /// </summary>
    public class PlayerHUD : MonoBehaviour
    {
        [Header("体力表示")]
        [SerializeField] private Slider healthBar;
        [SerializeField] private TextMeshProUGUI healthText;

        [Header("マナ表示")]
        [SerializeField] private Slider manaBar;
        [SerializeField] private TextMeshProUGUI manaText;

        [Header("経験値表示")]
        [SerializeField] private Slider experienceBar;
        [SerializeField] private TextMeshProUGUI levelText;

        [Header("時代表示")]
        [SerializeField] private TextMeshProUGUI eraText;
        [SerializeField] private Image eraIcon;
        [SerializeField] private Sprite pastEraSprite;
        [SerializeField] private Sprite futureEraSprite;

        [Header("武器表示")]
        [SerializeField] private TextMeshProUGUI weaponNameText;
        [SerializeField] private TextMeshProUGUI ammoText;

        [Header("クロスヘア")]
        [SerializeField] private Image crosshair;

        [Header("ダメージ表示")]
        [SerializeField] private Image damageVignette;
        [SerializeField] private float vignetteDecaySpeed = 2f;

        private float currentVignetteAlpha = 0f;

        private void Start()
        {
            // イベント購読
            PlayerStats.OnHealthChanged += UpdateHealth;
            PlayerStats.OnManaChanged += UpdateMana;
            PlayerStats.OnLevelUp += UpdateLevel;
            TimeTravelManager.OnEraChanged += UpdateEra;

            // 初期状態を更新
            UpdateHUD();
        }

        private void OnDestroy()
        {
            // イベント購読解除
            PlayerStats.OnHealthChanged -= UpdateHealth;
            PlayerStats.OnManaChanged -= UpdateMana;
            PlayerStats.OnLevelUp -= UpdateLevel;
            TimeTravelManager.OnEraChanged -= UpdateEra;
        }

        private void Update()
        {
            UpdateWeaponDisplay();
            UpdateDamageVignette();
        }

        /// <summary>
        /// HUD全体を更新
        /// </summary>
        private void UpdateHUD()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerStats stats = player.GetComponent<PlayerStats>();
                if (stats != null)
                {
                    PlayerData data = stats.GetPlayerData();
                    UpdateHealth(data.currentHealth, data.maxHealth);
                    UpdateMana(data.currentMana, data.maxMana);
                    UpdateLevel(data.level);
                }
            }

            if (TimeTravelManager.Instance != null)
            {
                UpdateEra(TimeTravelManager.Instance.GetCurrentEra(), TimeTravelManager.Instance.GetCurrentEra());
            }
        }

        /// <summary>
        /// 体力バーを更新
        /// </summary>
        private void UpdateHealth(float current, float max)
        {
            if (healthBar != null)
            {
                healthBar.maxValue = max;
                healthBar.value = current;
            }

            if (healthText != null)
            {
                healthText.text = $"{current:F0}/{max:F0}";
            }

            // ダメージビネット効果
            if (current < max)
            {
                currentVignetteAlpha = Mathf.Max(currentVignetteAlpha, 0.5f);
            }
        }

        /// <summary>
        /// マナバーを更新
        /// </summary>
        private void UpdateMana(float current, float max)
        {
            if (manaBar != null)
            {
                manaBar.maxValue = max;
                manaBar.value = current;
            }

            if (manaText != null)
            {
                manaText.text = $"{current:F0}/{max:F0}";
            }
        }

        /// <summary>
        /// レベル表示を更新
        /// </summary>
        private void UpdateLevel(int level)
        {
            if (levelText != null)
            {
                levelText.text = $"Lv.{level}";
            }

            // 経験値バーも更新
            UpdateExperienceBar();
        }

        /// <summary>
        /// 経験値バーを更新
        /// </summary>
        private void UpdateExperienceBar()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerStats stats = player.GetComponent<PlayerStats>();
                if (stats != null && experienceBar != null)
                {
                    PlayerData data = stats.GetPlayerData();
                    experienceBar.maxValue = data.experienceToNextLevel;
                    experienceBar.value = data.experience;
                }
            }
        }

        /// <summary>
        /// 時代表示を更新
        /// </summary>
        private void UpdateEra(TimeEra previousEra, TimeEra newEra)
        {
            if (eraText != null)
            {
                eraText.text = newEra == TimeEra.Past ? "過去" : "未来";
            }

            if (eraIcon != null)
            {
                eraIcon.sprite = newEra == TimeEra.Past ? pastEraSprite : futureEraSprite;
            }
        }

        /// <summary>
        /// 武器表示を更新
        /// </summary>
        private void UpdateWeaponDisplay()
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                Combat.PlayerCombat combat = player.GetComponent<Combat.PlayerCombat>();
                if (combat != null)
                {
                    Weapons.WeaponBase weapon = combat.GetCurrentWeapon();
                    if (weapon != null)
                    {
                        // 武器名表示
                        if (weaponNameText != null)
                        {
                            weaponNameText.text = weapon.GetWeaponData().weaponName;
                        }

                        // 弾薬表示（遠距離武器の場合）
                        Weapons.RangedWeapon rangedWeapon = weapon as Weapons.RangedWeapon;
                        if (rangedWeapon != null && ammoText != null)
                        {
                            ammoText.gameObject.SetActive(true);
                            ammoText.text = $"{rangedWeapon.GetCurrentAmmo()}/{rangedWeapon.GetMaxAmmo()}";
                        }
                        else if (ammoText != null)
                        {
                            ammoText.gameObject.SetActive(false);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// ダメージビネット効果を更新
        /// </summary>
        private void UpdateDamageVignette()
        {
            if (damageVignette != null)
            {
                currentVignetteAlpha = Mathf.Max(0, currentVignetteAlpha - vignetteDecaySpeed * Time.deltaTime);
                
                Color color = damageVignette.color;
                color.a = currentVignetteAlpha;
                damageVignette.color = color;
            }
        }

        /// <summary>
        /// クロスヘアの表示/非表示
        /// </summary>
        public void SetCrosshairVisible(bool visible)
        {
            if (crosshair != null)
            {
                crosshair.gameObject.SetActive(visible);
            }
        }
    }
}

