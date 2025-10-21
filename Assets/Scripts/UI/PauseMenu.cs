using UnityEngine;
using UnityEngine.UI;
using TMPro;
using ChronoVerse.Core;

namespace ChronoVerse.UI
{
    /// <summary>
    /// ポーズメニューの管理
    /// </summary>
    public class PauseMenu : MonoBehaviour
    {
        [Header("UI参照")]
        [SerializeField] private GameObject pauseMenuPanel;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button saveButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button mainMenuButton;
        [SerializeField] private Button quitButton;

        [Header("設定パネル")]
        [SerializeField] private GameObject settingsPanel;
        [SerializeField] private Slider volumeSlider;
        [SerializeField] private Slider sensitivitySlider;

        private void Start()
        {
            // ボタンイベントの設定
            if (resumeButton != null)
            {
                resumeButton.onClick.AddListener(Resume);
            }

            if (saveButton != null)
            {
                saveButton.onClick.AddListener(SaveGame);
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.AddListener(OpenSettings);
            }

            if (mainMenuButton != null)
            {
                mainMenuButton.onClick.AddListener(ReturnToMainMenu);
            }

            if (quitButton != null)
            {
                quitButton.onClick.AddListener(QuitGame);
            }

            // スライダーの設定
            if (volumeSlider != null)
            {
                volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
                volumeSlider.value = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : 1f;
            }

            if (sensitivitySlider != null)
            {
                sensitivitySlider.onValueChanged.AddListener(OnSensitivityChanged);
                sensitivitySlider.value = 100f; // デフォルト値
            }

            // 初期状態は非表示
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }

            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }

            // ゲームマネージャーのイベント購読
            GameManager.OnGamePaused += OnGamePaused;
            GameManager.OnGameResumed += OnGameResumed;
        }

        private void OnDestroy()
        {
            GameManager.OnGamePaused -= OnGamePaused;
            GameManager.OnGameResumed -= OnGameResumed;
        }

        private void Update()
        {
            // ESCキーでポーズ切り替え
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (GameManager.Instance != null)
                {
                    if (GameManager.Instance.currentGameState == GameState.Playing)
                    {
                        GameManager.Instance.PauseGame();
                    }
                    else if (GameManager.Instance.currentGameState == GameState.Paused)
                    {
                        GameManager.Instance.ResumeGame();
                    }
                }
            }
        }

        /// <summary>
        /// ゲームがポーズされた時
        /// </summary>
        private void OnGamePaused()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(true);
            }
        }

        /// <summary>
        /// ゲームが再開された時
        /// </summary>
        private void OnGameResumed()
        {
            if (pauseMenuPanel != null)
            {
                pauseMenuPanel.SetActive(false);
            }

            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }

        /// <summary>
        /// ゲームを再開
        /// </summary>
        public void Resume()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ResumeGame();
            }
        }

        /// <summary>
        /// ゲームをセーブ
        /// </summary>
        public void SaveGame()
        {
            if (SaveSystem.Instance != null)
            {
                bool success = SaveSystem.Instance.SaveGame();
                if (success)
                {
                    Debug.Log("ゲームをセーブしました");
                    // セーブ成功のメッセージを表示（実装時）
                }
            }
        }

        /// <summary>
        /// 設定パネルを開く
        /// </summary>
        public void OpenSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(true);
            }
        }

        /// <summary>
        /// 設定パネルを閉じる
        /// </summary>
        public void CloseSettings()
        {
            if (settingsPanel != null)
            {
                settingsPanel.SetActive(false);
            }
        }

        /// <summary>
        /// メインメニューに戻る
        /// </summary>
        public void ReturnToMainMenu()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToMainMenu();
            }
        }

        /// <summary>
        /// ゲームを終了
        /// </summary>
        public void QuitGame()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.QuitGame();
            }
        }

        /// <summary>
        /// ボリューム変更時
        /// </summary>
        private void OnVolumeChanged(float value)
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.SetMasterVolume(value);
            }
        }

        /// <summary>
        /// 感度変更時
        /// </summary>
        private void OnSensitivityChanged(float value)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var cameraController = FindObjectOfType<Player.PlayerCameraController>();
                if (cameraController != null)
                {
                    cameraController.SetSensitivity(value);
                }
            }
        }
    }
}

