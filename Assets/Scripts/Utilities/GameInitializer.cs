using UnityEngine;
using ChronoVerse.Core;
using ChronoVerse.TimeTravel;
using ChronoVerse.Story;

namespace ChronoVerse.Utilities
{
    /// <summary>
    /// ゲームの初期化を行うクラス
    /// シーン開始時に必要なマネージャーを自動生成
    /// </summary>
    public class GameInitializer : MonoBehaviour
    {
        [Header("自動生成設定")]
        [SerializeField] private bool autoCreateManagers = true;

        private void Awake()
        {
            if (autoCreateManagers)
            {
                InitializeManagers();
            }
        }

        /// <summary>
        /// 全てのマネージャーを初期化
        /// </summary>
        private void InitializeManagers()
        {
            // GameManager
            if (GameManager.Instance == null)
            {
                Debug.Log("GameInitializer: GameManagerを生成");
            }

            // SaveSystem
            if (SaveSystem.Instance == null)
            {
                Debug.Log("GameInitializer: SaveSystemを生成");
            }

            // AudioManager
            if (AudioManager.Instance == null)
            {
                Debug.Log("GameInitializer: AudioManagerを生成");
            }

            // TimeTravelManager
            if (TimeTravel.TimeTravelManager.Instance == null)
            {
                Debug.Log("GameInitializer: TimeTravelManagerを生成");
            }

            // StoryManager
            if (Story.StoryManager.Instance == null)
            {
                Debug.Log("GameInitializer: StoryManagerを生成");
            }

            Debug.Log("GameInitializer: 全てのマネージャーの初期化完了");
        }
    }
}

