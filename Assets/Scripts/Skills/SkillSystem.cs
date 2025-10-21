using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.Player;
using System.Collections.Generic;

namespace ChronoVerse.Skills
{
    /// <summary>
    /// スキルシステムの管理
    /// </summary>
    public class SkillSystem : MonoBehaviour
    {
        [Header("スキル設定")]
        [SerializeField] private List<SkillBase> availableSkills = new List<SkillBase>();
        
        private Dictionary<KeyCode, SkillBase> skillHotkeys = new Dictionary<KeyCode, SkillBase>();
        private PlayerStats playerStats;

        private void Awake()
        {
            playerStats = GetComponent<PlayerStats>();
        }

        private void Start()
        {
            // デフォルトのスキルホットキー設定
            SetupDefaultHotkeys();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.currentGameState != GameState.Playing)
            {
                return;
            }

            HandleSkillInput();
        }

        /// <summary>
        /// スキル入力の処理
        /// </summary>
        private void HandleSkillInput()
        {
            foreach (var kvp in skillHotkeys)
            {
                if (Input.GetKeyDown(kvp.Key))
                {
                    UseSkill(kvp.Value);
                }
            }
        }

        /// <summary>
        /// スキルを使用
        /// </summary>
        public bool UseSkill(SkillBase skill)
        {
            if (skill == null) return false;

            if (skill.CanUse())
            {
                // マナコストをチェック
                if (playerStats != null)
                {
                    SkillData data = skill.GetSkillData();
                    if (!playerStats.UseMana(data.manaCost))
                    {
                        Debug.Log($"マナが足りません (必要: {data.manaCost})");
                        return false;
                    }
                }

                skill.Use();
                return true;
            }

            return false;
        }

        /// <summary>
        /// スキルを習得
        /// </summary>
        public void UnlockSkill(SkillBase skill)
        {
            if (!availableSkills.Contains(skill))
            {
                availableSkills.Add(skill);
                Debug.Log($"スキルを習得: {skill.GetSkillData().skillName}");
            }
        }

        /// <summary>
        /// スキルホットキーを設定
        /// </summary>
        public void SetSkillHotkey(KeyCode key, SkillBase skill)
        {
            if (skillHotkeys.ContainsKey(key))
            {
                skillHotkeys[key] = skill;
            }
            else
            {
                skillHotkeys.Add(key, skill);
            }
        }

        /// <summary>
        /// デフォルトのホットキー設定
        /// </summary>
        private void SetupDefaultHotkeys()
        {
            // Q, E, F, Z, X, C キーにスキルを割り当て
            KeyCode[] keys = { KeyCode.Q, KeyCode.F, KeyCode.Z, KeyCode.X, KeyCode.C };
            
            for (int i = 0; i < availableSkills.Count && i < keys.Length; i++)
            {
                if (availableSkills[i] != null)
                {
                    SetSkillHotkey(keys[i], availableSkills[i]);
                }
            }
        }

        /// <summary>
        /// 利用可能なスキルのリストを取得
        /// </summary>
        public List<SkillBase> GetAvailableSkills()
        {
            return availableSkills;
        }
    }
}

