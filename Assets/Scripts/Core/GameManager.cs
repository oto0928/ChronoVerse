using UnityEngine;
using UnityEngine.SceneManagement;
using System;

namespace ChronoVerse.Core
{
    /// <summary>
    /// ゲーム全体を管理するシングルトンクラス
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private static GameManager _instance;
        public static GameManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GameManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("GameManager");
                        _instance = go.AddComponent<GameManager>();
                    }
                }
                return _instance;
            }
        }

        [Header("ゲーム状態")]
        public GameState currentGameState = GameState.MainMenu;
        
        [Header("プレイヤー参照")]
        public GameObject playerPrefab;
        private GameObject currentPlayer;

        [Header("設定")]
        public bool debugMode = true;

        // イベント
        public static event Action<GameState> OnGameStateChanged;
        public static event Action OnGamePaused;
        public static event Action OnGameResumed;

        private void Awake()
        {
            // シングルトンパターンの実装
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            
            _instance = this;
            DontDestroyOnLoad(gameObject);
            
            Initialize();
        }

        private void Initialize()
        {
            Debug.Log("GameManager: 初期化開始");
            
            // 各種マネージャーの初期化
            if (SaveSystem.Instance != null)
            {
                Debug.Log("GameManager: SaveSystem準備完了");
            }
            
            if (AudioManager.Instance != null)
            {
                Debug.Log("GameManager: AudioManager準備完了");
            }
        }

        private void Start()
        {
            // ゲーム開始時の状態設定
            SetGameState(GameState.MainMenu);
        }

        /// <summary>
        /// ゲーム状態を変更
        /// </summary>
        public void SetGameState(GameState newState)
        {
            if (currentGameState == newState) return;

            Debug.Log($"GameManager: ゲーム状態変更 {currentGameState} → {newState}");
            
            currentGameState = newState;
            OnGameStateChanged?.Invoke(newState);

            switch (newState)
            {
                case GameState.MainMenu:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
                    
                case GameState.Playing:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;
                    
                case GameState.Paused:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    OnGamePaused?.Invoke();
                    break;
                    
                case GameState.Cutscene:
                    Time.timeScale = 1f;
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;
                    
                case GameState.GameOver:
                    Time.timeScale = 0f;
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
            }
        }

        /// <summary>
        /// 新しいゲームを開始
        /// </summary>
        public void StartNewGame()
        {
            Debug.Log("GameManager: 新しいゲーム開始");
            
            // プレイヤーデータの初期化
            PlayerData newData = new PlayerData();
            SaveSystem.Instance.SetPlayerData(newData);
            
            // ゲームシーンをロード
            LoadGameScene("GameScenes/Chapter1");
        }

        /// <summary>
        /// ゲームを続ける（セーブデータをロード）
        /// </summary>
        public void ContinueGame()
        {
            Debug.Log("GameManager: ゲーム続行");
            
            if (SaveSystem.Instance.LoadGame())
            {
                PlayerData data = SaveSystem.Instance.GetPlayerData();
                LoadGameScene(data.currentScene);
            }
            else
            {
                Debug.LogWarning("GameManager: セーブデータが見つかりません");
            }
        }

        /// <summary>
        /// ゲームシーンをロード
        /// </summary>
        public void LoadGameScene(string sceneName)
        {
            Debug.Log($"GameManager: シーンロード開始 - {sceneName}");
            SceneManager.LoadScene(sceneName);
            SetGameState(GameState.Playing);
        }

        /// <summary>
        /// ゲームを一時停止
        /// </summary>
        public void PauseGame()
        {
            if (currentGameState == GameState.Playing)
            {
                SetGameState(GameState.Paused);
            }
        }

        /// <summary>
        /// ゲームを再開
        /// </summary>
        public void ResumeGame()
        {
            if (currentGameState == GameState.Paused)
            {
                SetGameState(GameState.Playing);
                OnGameResumed?.Invoke();
            }
        }

        /// <summary>
        /// メインメニューに戻る
        /// </summary>
        public void ReturnToMainMenu()
        {
            Debug.Log("GameManager: メインメニューに戻る");
            SceneManager.LoadScene("MainMenu");
            SetGameState(GameState.MainMenu);
        }

        /// <summary>
        /// ゲームを終了
        /// </summary>
        public void QuitGame()
        {
            Debug.Log("GameManager: ゲーム終了");
            
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }

        private void Update()
        {
            // ESCキーでポーズメニュー切り替え（デバッグ用）
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (currentGameState == GameState.Playing)
                {
                    PauseGame();
                }
                else if (currentGameState == GameState.Paused)
                {
                    ResumeGame();
                }
            }
        }
    }

    /// <summary>
    /// ゲームの状態を定義する列挙型
    /// </summary>
    public enum GameState
    {
        MainMenu,      // メインメニュー
        Playing,       // プレイ中
        Paused,        // ポーズ中
        Cutscene,      // カットシーン再生中
        GameOver       // ゲームオーバー
    }
}

