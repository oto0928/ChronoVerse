using UnityEngine;
using UnityEngine.Events;
using ChronoVerse.Core;
using System.Collections.Generic;

namespace ChronoVerse.Story
{
    /// <summary>
    /// ストーリー進行とフラグ管理
    /// </summary>
    public class StoryManager : MonoBehaviour
    {
        private static StoryManager _instance;
        public static StoryManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<StoryManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("StoryManager");
                        _instance = go.AddComponent<StoryManager>();
                    }
                }
                return _instance;
            }
        }

        [Header("現在の進行状況")]
        [SerializeField] private int currentChapter = 1;
        [SerializeField] private string currentQuest = "";

        private Dictionary<string, bool> storyFlags = new Dictionary<string, bool>();
        private List<string> completedQuests = new List<string>();

        // イベント
        public static event System.Action<int> OnChapterChanged;
        public static event System.Action<string> OnQuestCompleted;
        public static event System.Action<string, bool> OnStoryFlagChanged;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            LoadStoryProgress();
        }

        /// <summary>
        /// ストーリー進行をロード
        /// </summary>
        private void LoadStoryProgress()
        {
            if (SaveSystem.Instance != null)
            {
                PlayerData data = SaveSystem.Instance.GetPlayerData();
                currentChapter = data.currentChapter;
                completedQuests = data.completedQuests;
                storyFlags = data.storyFlags;
            }
        }

        /// <summary>
        /// ストーリーフラグを設定
        /// </summary>
        public void SetStoryFlag(string flagName, bool value)
        {
            if (storyFlags.ContainsKey(flagName))
            {
                storyFlags[flagName] = value;
            }
            else
            {
                storyFlags.Add(flagName, value);
            }

            Debug.Log($"ストーリーフラグ設定: {flagName} = {value}");
            
            OnStoryFlagChanged?.Invoke(flagName, value);

            // SaveSystemに反映
            if (SaveSystem.Instance != null)
            {
                SaveSystem.Instance.GetPlayerData().storyFlags = storyFlags;
            }
        }

        /// <summary>
        /// ストーリーフラグを取得
        /// </summary>
        public bool GetStoryFlag(string flagName)
        {
            if (storyFlags.ContainsKey(flagName))
            {
                return storyFlags[flagName];
            }
            return false;
        }

        /// <summary>
        /// クエストを完了
        /// </summary>
        public void CompleteQuest(string questId)
        {
            if (!completedQuests.Contains(questId))
            {
                completedQuests.Add(questId);
                Debug.Log($"クエスト完了: {questId}");
                
                OnQuestCompleted?.Invoke(questId);

                // SaveSystemに反映
                if (SaveSystem.Instance != null)
                {
                    SaveSystem.Instance.GetPlayerData().completedQuests = completedQuests;
                }
            }
        }

        /// <summary>
        /// クエストが完了しているかチェック
        /// </summary>
        public bool IsQuestCompleted(string questId)
        {
            return completedQuests.Contains(questId);
        }

        /// <summary>
        /// チャプターを進める
        /// </summary>
        public void AdvanceChapter(int chapter)
        {
            if (chapter > currentChapter)
            {
                currentChapter = chapter;
                Debug.Log($"チャプター{currentChapter}に進みました");
                
                OnChapterChanged?.Invoke(currentChapter);

                // SaveSystemに反映
                if (SaveSystem.Instance != null)
                {
                    SaveSystem.Instance.GetPlayerData().currentChapter = currentChapter;
                }
            }
        }

        /// <summary>
        /// 現在のチャプターを取得
        /// </summary>
        public int GetCurrentChapter()
        {
            return currentChapter;
        }

        /// <summary>
        /// ストーリー選択肢の結果を記録
        /// </summary>
        public void RecordChoice(string choiceId, int selectedOption)
        {
            string flagName = $"choice_{choiceId}_{selectedOption}";
            SetStoryFlag(flagName, true);
        }
    }
}

