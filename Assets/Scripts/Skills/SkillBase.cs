using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.TimeTravel;

namespace ChronoVerse.Skills
{
    /// <summary>
    /// スキルの基底クラス
    /// </summary>
    public abstract class SkillBase : MonoBehaviour
    {
        [Header("スキル情報")]
        [SerializeField] protected string skillName = "Unknown Skill";
        [SerializeField] protected SkillType skillType;
        [SerializeField] protected TimeEra requiredEra;
        [SerializeField] protected string description;

        [Header("スキル性能")]
        [SerializeField] protected float manaCost = 10f;
        [SerializeField] protected float cooldownTime = 5f;
        [SerializeField] protected int skillLevel = 1;
        [SerializeField] protected int maxSkillLevel = 5;

        [Header("エフェクト")]
        [SerializeField] protected GameObject skillEffectPrefab;
        [SerializeField] protected AudioClip skillSound;

        protected float lastUseTime = -999f;
        protected bool isActive = false;

        /// <summary>
        /// スキルが使用可能かチェック
        /// </summary>
        public virtual bool CanUse()
        {
            // クールダウン中かチェック
            if (Time.time - lastUseTime < cooldownTime)
            {
                return false;
            }

            // 時代が合っているかチェック
            if (TimeTravelManager.Instance != null)
            {
                if (TimeTravelManager.Instance.GetCurrentEra() != requiredEra)
                {
                    Debug.Log($"{skillName}は{requiredEra}の時代でしか使用できません");
                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// スキルを使用
        /// </summary>
        public virtual void Use()
        {
            if (!CanUse()) return;

            lastUseTime = Time.time;
            isActive = true;

            Debug.Log($"スキル使用: {skillName} (Lv.{skillLevel})");

            // サウンド再生
            if (AudioManager.Instance != null && skillSound != null)
            {
                AudioManager.Instance.PlaySFX(skillSound);
            }

            // アニメーション再生
            var animController = GetComponentInParent<ChronoVerse.Player.PlayerAnimationController>();
            if (animController != null)
            {
                animController.TriggerSkillUse();
            }

            // 実際のスキル効果（派生クラスで実装）
            PerformSkill();
        }

        /// <summary>
        /// 実際のスキル効果（派生クラスでオーバーライド）
        /// </summary>
        protected abstract void PerformSkill();

        /// <summary>
        /// スキルのレベルアップ
        /// </summary>
        public virtual bool LevelUp()
        {
            if (skillLevel >= maxSkillLevel)
            {
                Debug.Log($"{skillName}は既に最大レベルです");
                return false;
            }

            skillLevel++;
            Debug.Log($"{skillName}がレベル{skillLevel}にアップ！");
            
            // レベルに応じてステータスを強化
            OnLevelUp();
            
            return true;
        }

        /// <summary>
        /// レベルアップ時の処理（派生クラスでオーバーライド可能）
        /// </summary>
        protected virtual void OnLevelUp()
        {
            // デフォルト：クールダウン短縮
            cooldownTime *= 0.9f;
        }

        /// <summary>
        /// 残りクールダウン時間を取得
        /// </summary>
        public float GetCooldownRemaining()
        {
            float remaining = cooldownTime - (Time.time - lastUseTime);
            return Mathf.Max(0, remaining);
        }

        /// <summary>
        /// スキルデータを取得
        /// </summary>
        public SkillData GetSkillData()
        {
            return new SkillData
            {
                skillName = skillName,
                skillType = skillType,
                level = skillLevel,
                maxLevel = maxSkillLevel,
                manaCost = manaCost,
                cooldown = cooldownTime,
                requiredEra = requiredEra,
                description = description
            };
        }

        /// <summary>
        /// エフェクトを生成
        /// </summary>
        protected GameObject SpawnEffect(Vector3 position, Quaternion rotation)
        {
            if (skillEffectPrefab != null)
            {
                GameObject effect = Instantiate(skillEffectPrefab, position, rotation);
                Destroy(effect, 5f);
                return effect;
            }
            return null;
        }
    }
}

