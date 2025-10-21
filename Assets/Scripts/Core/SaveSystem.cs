using UnityEngine;
using System.IO;
using System;

namespace ChronoVerse.Core
{
    /// <summary>
    /// セーブ・ロードを管理するシングルトンクラス
    /// </summary>
    public class SaveSystem : MonoBehaviour
    {
        private static SaveSystem _instance;
        public static SaveSystem Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SaveSystem>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("SaveSystem");
                        _instance = go.AddComponent<SaveSystem>();
                    }
                }
                return _instance;
            }
        }

        private PlayerData currentPlayerData;
        private string saveFilePath;
        private const string SAVE_FILE_NAME = "savegame.json";

        // イベント
        public static event Action<PlayerData> OnGameSaved;
        public static event Action<PlayerData> OnGameLoaded;

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }

            _instance = this;
            DontDestroyOnLoad(gameObject);

            // セーブファイルのパスを設定
            saveFilePath = Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME);
            Debug.Log($"SaveSystem: セーブファイルパス - {saveFilePath}");
        }

        /// <summary>
        /// 現在のプレイヤーデータを取得
        /// </summary>
        public PlayerData GetPlayerData()
        {
            if (currentPlayerData == null)
            {
                currentPlayerData = new PlayerData();
            }
            return currentPlayerData;
        }

        /// <summary>
        /// プレイヤーデータを設定
        /// </summary>
        public void SetPlayerData(PlayerData data)
        {
            currentPlayerData = data;
        }

        /// <summary>
        /// ゲームをセーブ
        /// </summary>
        public bool SaveGame()
        {
            try
            {
                if (currentPlayerData == null)
                {
                    Debug.LogWarning("SaveSystem: セーブするデータがありません");
                    return false;
                }

                // 最終セーブ時刻を更新
                currentPlayerData.lastSaveTime = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

                // JSONに変換
                string json = JsonUtility.ToJson(currentPlayerData, true);

                // ファイルに書き込み
                File.WriteAllText(saveFilePath, json);

                Debug.Log($"SaveSystem: ゲームをセーブしました - {saveFilePath}");
                OnGameSaved?.Invoke(currentPlayerData);

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"SaveSystem: セーブに失敗しました - {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// ゲームをロード
        /// </summary>
        public bool LoadGame()
        {
            try
            {
                if (!File.Exists(saveFilePath))
                {
                    Debug.LogWarning("SaveSystem: セーブファイルが存在しません");
                    return false;
                }

                // ファイルから読み込み
                string json = File.ReadAllText(saveFilePath);

                // JSONからデータに変換
                currentPlayerData = JsonUtility.FromJson<PlayerData>(json);

                Debug.Log($"SaveSystem: ゲームをロードしました - Lv.{currentPlayerData.level} {currentPlayerData.playerName}");
                OnGameLoaded?.Invoke(currentPlayerData);

                return true;
            }
            catch (Exception e)
            {
                Debug.LogError($"SaveSystem: ロードに失敗しました - {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// セーブデータが存在するかチェック
        /// </summary>
        public bool HasSaveData()
        {
            return File.Exists(saveFilePath);
        }

        /// <summary>
        /// セーブデータを削除
        /// </summary>
        public bool DeleteSaveData()
        {
            try
            {
                if (File.Exists(saveFilePath))
                {
                    File.Delete(saveFilePath);
                    currentPlayerData = null;
                    Debug.Log("SaveSystem: セーブデータを削除しました");
                    return true;
                }
                return false;
            }
            catch (Exception e)
            {
                Debug.LogError($"SaveSystem: セーブデータの削除に失敗しました - {e.Message}");
                return false;
            }
        }

        /// <summary>
        /// オートセーブ
        /// </summary>
        public void AutoSave()
        {
            if (SaveGame())
            {
                Debug.Log("SaveSystem: オートセーブ完了");
            }
        }

        /// <summary>
        /// プレイ時間を更新
        /// </summary>
        private void Update()
        {
            if (currentPlayerData != null && GameManager.Instance != null)
            {
                if (GameManager.Instance.currentGameState == GameState.Playing)
                {
                    currentPlayerData.totalPlayTime += Time.deltaTime;
                }
            }
        }
    }
}

