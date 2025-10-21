using UnityEngine;
using System;
using System.Collections.Generic;

namespace ChronoVerse.Core
{
    /// <summary>
    /// プレイヤーのセーブデータ
    /// </summary>
    [Serializable]
    public class PlayerData
    {
        // 基本情報
        public string playerName = "クロノブレイカー";
        public int level = 1;
        public float experience = 0f;
        public float experienceToNextLevel = 100f;
        
        // ステータス
        public float maxHealth = 100f;
        public float currentHealth = 100f;
        public float maxMana = 50f;
        public float currentMana = 50f;
        public float attackPower = 10f;
        public float defensePower = 5f;
        
        // 位置情報
        public string currentScene = "GameScenes/Chapter1";
        public SerializableVector3 position = new SerializableVector3(0, 0, 0);
        public SerializableVector3 rotation = new SerializableVector3(0, 0, 0);
        
        // 時代情報
        public TimeEra currentEra = TimeEra.Past;
        
        // インベントリ
        public List<ItemData> inventory = new List<ItemData>();
        public List<WeaponData> weapons = new List<WeaponData>();
        public WeaponData currentWeapon;
        
        // スキル
        public List<SkillData> unlockedSkills = new List<SkillData>();
        public int availableSkillPoints = 0;
        
        // ストーリー進行
        public int currentChapter = 1;
        public List<string> completedQuests = new List<string>();
        public Dictionary<string, bool> storyFlags = new Dictionary<string, bool>();
        
        // 統計
        public float totalPlayTime = 0f;
        public int enemiesDefeated = 0;
        public int timesTimeTraveled = 0;
        
        // セーブ日時
        public string lastSaveTime;

        public PlayerData()
        {
            lastSaveTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");
            
            // 初期装備の設定
            currentWeapon = new WeaponData
            {
                weaponId = "starter_sword",
                weaponName = "初心者の剣",
                weaponType = WeaponType.MagicSword,
                damage = 10f,
                era = TimeEra.Past
            };
            
            weapons.Add(currentWeapon);
        }

        /// <summary>
        /// 経験値を追加してレベルアップ処理
        /// </summary>
        public bool AddExperience(float amount)
        {
            experience += amount;
            
            if (experience >= experienceToNextLevel)
            {
                LevelUp();
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// レベルアップ処理
        /// </summary>
        private void LevelUp()
        {
            level++;
            experience -= experienceToNextLevel;
            experienceToNextLevel = Mathf.Floor(experienceToNextLevel * 1.5f);
            
            // ステータス上昇
            maxHealth += 20f;
            currentHealth = maxHealth;
            maxMana += 10f;
            currentMana = maxMana;
            attackPower += 2f;
            defensePower += 1f;
            
            // スキルポイント付与
            availableSkillPoints += 2;
            
            Debug.Log($"レベルアップ！ Lv.{level} に到達しました");
        }

        /// <summary>
        /// ダメージを受ける
        /// </summary>
        public void TakeDamage(float damage)
        {
            float actualDamage = Mathf.Max(0, damage - defensePower);
            currentHealth = Mathf.Max(0, currentHealth - actualDamage);
        }

        /// <summary>
        /// 回復
        /// </summary>
        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        }

        /// <summary>
        /// マナを使用
        /// </summary>
        public bool UseMana(float amount)
        {
            if (currentMana >= amount)
            {
                currentMana -= amount;
                return true;
            }
            return false;
        }

        /// <summary>
        /// マナを回復
        /// </summary>
        public void RestoreMana(float amount)
        {
            currentMana = Mathf.Min(maxMana, currentMana + amount);
        }
    }

    /// <summary>
    /// Vector3をシリアライズ可能な形式に変換
    /// </summary>
    [Serializable]
    public class SerializableVector3
    {
        public float x, y, z;

        public SerializableVector3(float x, float y, float z)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        public SerializableVector3(Vector3 vector)
        {
            x = vector.x;
            y = vector.y;
            z = vector.z;
        }

        public Vector3 ToVector3()
        {
            return new Vector3(x, y, z);
        }
    }

    /// <summary>
    /// 時代の列挙型
    /// </summary>
    public enum TimeEra
    {
        Past,      // 過去（魔法の時代）
        Future     // 未来（テクノロジーの時代）
    }

    /// <summary>
    /// アイテムデータ
    /// </summary>
    [Serializable]
    public class ItemData
    {
        public string itemId;
        public string itemName;
        public ItemType itemType;
        public int quantity = 1;
        public string description;
    }

    public enum ItemType
    {
        Consumable,    // 消耗品
        KeyItem,       // 重要アイテム
        Material       // 素材
    }

    /// <summary>
    /// 武器データ
    /// </summary>
    [Serializable]
    public class WeaponData
    {
        public string weaponId;
        public string weaponName;
        public WeaponType weaponType;
        public float damage;
        public float attackSpeed = 1f;
        public TimeEra era;
        public string description;
    }

    public enum WeaponType
    {
        MagicSword,      // 魔法の剣（過去）
        MagicStaff,      // 魔法の杖（過去）
        Bow,             // 弓（過去）
        LaserGun,        // レーザー銃（未来）
        PlasmaBlade,     // プラズマブレード（未来）
        EnergyRifle      // エネルギーライフル（未来）
    }

    /// <summary>
    /// スキルデータ
    /// </summary>
    [Serializable]
    public class SkillData
    {
        public string skillId;
        public string skillName;
        public SkillType skillType;
        public int level = 1;
        public int maxLevel = 5;
        public float manaCost;
        public float cooldown;
        public TimeEra requiredEra;
        public string description;
    }

    public enum SkillType
    {
        // 過去のスキル（魔法）
        Fireball,        // ファイアボール
        IceSpike,        // アイススパイク
        Heal,            // ヒール
        TimeStop,        // 時間停止
        
        // 未来のスキル（テクノロジー）
        EnergyShield,    // エネルギーシールド
        TeleportDash,    // テレポートダッシュ
        DroneAttack,     // ドローン攻撃
        HackingSkill,    // ハッキング
        
        // 共通スキル
        TimeTravelSkill  // タイムトラベル能力
    }
}

