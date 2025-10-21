using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.Weapons;
using ChronoVerse.Player;

namespace ChronoVerse.Combat
{
    /// <summary>
    /// プレイヤーの戦闘システム
    /// </summary>
    public class PlayerCombat : MonoBehaviour
    {
        [Header("武器管理")]
        [SerializeField] private Transform weaponHolder;
        [SerializeField] private WeaponBase[] startingWeapons;
        
        private WeaponBase currentWeapon;
        private WeaponBase[] equippedWeapons = new WeaponBase[6]; // 武器スロット
        private int currentWeaponIndex = 0;

        [Header("コンバットモード")]
        [SerializeField] private bool combatMode = false;
        [SerializeField] private float combatModeTimeout = 5f;
        
        private float lastCombatActionTime = 0f;

        private PlayerStats playerStats;
        private PlayerAnimationController animationController;

        private void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
            animationController = GetComponent<PlayerAnimationController>();

            // 武器ホルダーがない場合は作成
            if (weaponHolder == null)
            {
                GameObject holder = new GameObject("WeaponHolder");
                holder.transform.SetParent(transform);
                weaponHolder = holder.transform;
            }
        }

        private void Start()
        {
            // 初期武器を装備
            if (startingWeapons != null && startingWeapons.Length > 0)
            {
                for (int i = 0; i < startingWeapons.Length && i < equippedWeapons.Length; i++)
                {
                    if (startingWeapons[i] != null)
                    {
                        EquipWeapon(startingWeapons[i], i);
                    }
                }
                
                // 最初の武器を装備
                SwitchWeapon(0);
            }
        }

        private void Update()
        {
            HandleCombatInput();
            UpdateCombatMode();
        }

        /// <summary>
        /// 戦闘入力の処理
        /// </summary>
        private void HandleCombatInput()
        {
            if (GameManager.Instance != null && GameManager.Instance.currentGameState != GameState.Playing)
            {
                return;
            }

            // 左クリック：通常攻撃
            if (Input.GetMouseButtonDown(0))
            {
                PerformAttack();
            }

            // 右クリック：特殊攻撃
            if (Input.GetMouseButtonDown(1))
            {
                PerformSpecialAttack();
            }

            // Rキー：リロード（遠距離武器の場合）
            if (Input.GetKeyDown(KeyCode.R))
            {
                ReloadWeapon();
            }

            // 数字キー：武器切り替え
            for (int i = 0; i < 6; i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SwitchWeapon(i);
                }
            }

            // マウスホイール：武器切り替え
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll > 0)
            {
                SwitchToNextWeapon();
            }
            else if (scroll < 0)
            {
                SwitchToPreviousWeapon();
            }
        }

        /// <summary>
        /// 通常攻撃
        /// </summary>
        public void PerformAttack()
        {
            if (currentWeapon == null) return;

            if (currentWeapon.CanAttack())
            {
                currentWeapon.Attack();
                lastCombatActionTime = Time.time;
                combatMode = true;
            }
        }

        /// <summary>
        /// 特殊攻撃
        /// </summary>
        public void PerformSpecialAttack()
        {
            if (currentWeapon == null) return;

            // 近接武器の場合：チャージアタック
            MeleeWeapon meleeWeapon = currentWeapon as MeleeWeapon;
            if (meleeWeapon != null)
            {
                meleeWeapon.ChargeAttack();
                lastCombatActionTime = Time.time;
                combatMode = true;
            }

            // 遠距離武器の場合：照準モード等（今後実装）
        }

        /// <summary>
        /// 武器をリロード
        /// </summary>
        public void ReloadWeapon()
        {
            if (currentWeapon == null) return;

            RangedWeapon rangedWeapon = currentWeapon as RangedWeapon;
            if (rangedWeapon != null)
            {
                rangedWeapon.StartReload();
            }
        }

        /// <summary>
        /// 武器を装備
        /// </summary>
        public void EquipWeapon(WeaponBase weaponPrefab, int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= equippedWeapons.Length) return;

            // 既存の武器を削除
            if (equippedWeapons[slotIndex] != null)
            {
                Destroy(equippedWeapons[slotIndex].gameObject);
            }

            // 新しい武器を生成
            if (weaponPrefab != null)
            {
                GameObject weaponObj = Instantiate(weaponPrefab.gameObject, weaponHolder);
                WeaponBase weapon = weaponObj.GetComponent<WeaponBase>();
                equippedWeapons[slotIndex] = weapon;
                
                // 最初は非表示
                weaponObj.SetActive(false);
                
                Debug.Log($"武器をスロット{slotIndex}に装備: {weaponPrefab.name}");
            }
        }

        /// <summary>
        /// 武器を切り替え
        /// </summary>
        public void SwitchWeapon(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= equippedWeapons.Length) return;
            if (equippedWeapons[slotIndex] == null) return;

            // 現在の武器を非表示
            if (currentWeapon != null)
            {
                currentWeapon.gameObject.SetActive(false);
            }

            // 新しい武器を表示
            currentWeapon = equippedWeapons[slotIndex];
            currentWeapon.gameObject.SetActive(true);
            currentWeaponIndex = slotIndex;

            Debug.Log($"武器切り替え: {currentWeapon.GetWeaponData().weaponName}");
        }

        /// <summary>
        /// 次の武器に切り替え
        /// </summary>
        public void SwitchToNextWeapon()
        {
            int nextIndex = (currentWeaponIndex + 1) % equippedWeapons.Length;
            
            // 武器が装備されているスロットを探す
            for (int i = 0; i < equippedWeapons.Length; i++)
            {
                if (equippedWeapons[nextIndex] != null)
                {
                    SwitchWeapon(nextIndex);
                    return;
                }
                nextIndex = (nextIndex + 1) % equippedWeapons.Length;
            }
        }

        /// <summary>
        /// 前の武器に切り替え
        /// </summary>
        public void SwitchToPreviousWeapon()
        {
            int prevIndex = currentWeaponIndex - 1;
            if (prevIndex < 0) prevIndex = equippedWeapons.Length - 1;
            
            // 武器が装備されているスロットを探す
            for (int i = 0; i < equippedWeapons.Length; i++)
            {
                if (equippedWeapons[prevIndex] != null)
                {
                    SwitchWeapon(prevIndex);
                    return;
                }
                prevIndex--;
                if (prevIndex < 0) prevIndex = equippedWeapons.Length - 1;
            }
        }

        /// <summary>
        /// コンバットモードの更新
        /// </summary>
        private void UpdateCombatMode()
        {
            if (combatMode && Time.time - lastCombatActionTime > combatModeTimeout)
            {
                combatMode = false;
            }
        }

        /// <summary>
        /// 現在の武器を取得
        /// </summary>
        public WeaponBase GetCurrentWeapon()
        {
            return currentWeapon;
        }

        /// <summary>
        /// コンバットモード中かどうか
        /// </summary>
        public bool IsInCombatMode()
        {
            return combatMode;
        }
    }
}

