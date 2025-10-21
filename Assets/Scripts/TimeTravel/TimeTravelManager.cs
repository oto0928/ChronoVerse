using UnityEngine;
using UnityEngine.Events;
using ChronoVerse.Core;
using System;
using System.Collections.Generic;

namespace ChronoVerse.TimeTravel
{
    /// <summary>
    /// タイムトラベルシステムの管理
    /// </summary>
    public class TimeTravelManager : MonoBehaviour
    {
        private static TimeTravelManager _instance;
        public static TimeTravelManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<TimeTravelManager>();
                    if (_instance == null)
                    {
                        GameObject go = new GameObject("TimeTravelManager");
                        _instance = go.AddComponent<TimeTravelManager>();
                    }
                }
                return _instance;
            }
        }

        [Header("現在の時代")]
        [SerializeField] private TimeEra currentEra = TimeEra.Past;

        [Header("タイムトラベル設定")]
        [SerializeField] private float timeTravelCooldown = 3f;
        [SerializeField] private float timeTravelManaCost = 20f;
        [SerializeField] private float transitionDuration = 2f;

        [Header("エフェクト")]
        [SerializeField] private GameObject timeTravelEffectPrefab;
        [SerializeField] private AudioClip timeTravelSound;

        private float lastTimeTravelTime = -999f;
        private bool isTransitioning = false;

        // 時代変更イベント
        public static event Action<TimeEra, TimeEra> OnEraChanged; // 変更前、変更後
        public static event Action OnTimeTravelStart;
        public static event Action OnTimeTravelComplete;

        // UnityEvent（Inspector経由で設定可能）
        public UnityEvent onSwitchToPast;
        public UnityEvent onSwitchToFuture;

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
            // SaveSystemから現在の時代を復元
            if (SaveSystem.Instance != null)
            {
                PlayerData data = SaveSystem.Instance.GetPlayerData();
                currentEra = data.currentEra;
            }

            // 初期時代の環境を設定
            ApplyEraEnvironment(currentEra, false);
        }

        private void Update()
        {
            // Tキーでタイムトラベル（デバッグ用）
            if (Input.GetKeyDown(KeyCode.T))
            {
                if (CanTimeTravel())
                {
                    SwitchEra();
                }
            }
        }

        /// <summary>
        /// タイムトラベルが可能かチェック
        /// </summary>
        public bool CanTimeTravel()
        {
            // クールダウン中かチェック
            if (Time.time - lastTimeTravelTime < timeTravelCooldown)
            {
                Debug.Log($"TimeTravelManager: クールダウン中 (残り{timeTravelCooldown - (Time.time - lastTimeTravelTime):F1}秒)");
                return false;
            }

            // トランジション中かチェック
            if (isTransitioning)
            {
                Debug.Log("TimeTravelManager: トランジション中");
                return false;
            }

            // マナが足りるかチェック
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var stats = player.GetComponent<ChronoVerse.Player.PlayerStats>();
                if (stats != null)
                {
                    PlayerData data = stats.GetPlayerData();
                    if (data.currentMana < timeTravelManaCost)
                    {
                        Debug.Log("TimeTravelManager: マナが足りません");
                        return false;
                    }
                }
            }

            return true;
        }

        /// <summary>
        /// 時代を切り替える
        /// </summary>
        public void SwitchEra()
        {
            TimeEra newEra = currentEra == TimeEra.Past ? TimeEra.Future : TimeEra.Past;
            SwitchToEra(newEra);
        }

        /// <summary>
        /// 指定した時代に切り替える
        /// </summary>
        public void SwitchToEra(TimeEra targetEra)
        {
            if (!CanTimeTravel()) return;

            if (currentEra == targetEra)
            {
                Debug.Log("TimeTravelManager: 既に同じ時代にいます");
                return;
            }

            StartCoroutine(PerformTimeTravel(targetEra));
        }

        /// <summary>
        /// タイムトラベルの実行
        /// </summary>
        private System.Collections.IEnumerator PerformTimeTravel(TimeEra targetEra)
        {
            isTransitioning = true;
            TimeEra previousEra = currentEra;
            lastTimeTravelTime = Time.time;

            // イベント発火
            OnTimeTravelStart?.Invoke();

            // マナを消費
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                var stats = player.GetComponent<ChronoVerse.Player.PlayerStats>();
                if (stats != null)
                {
                    stats.UseMana(timeTravelManaCost);
                }
            }

            // タイムトラベルエフェクト再生
            if (timeTravelEffectPrefab != null && player != null)
            {
                GameObject effect = Instantiate(timeTravelEffectPrefab, player.transform.position, Quaternion.identity);
                Destroy(effect, transitionDuration);
            }

            // サウンド再生
            if (AudioManager.Instance != null && timeTravelSound != null)
            {
                AudioManager.Instance.PlaySFX(timeTravelSound);
            }

            // 画面エフェクト（フェード等）
            yield return StartCoroutine(TransitionEffect(transitionDuration));

            // 時代を変更
            currentEra = targetEra;

            // 環境を適用
            ApplyEraEnvironment(currentEra, true);

            // プレイヤーデータに保存
            if (SaveSystem.Instance != null)
            {
                PlayerData data = SaveSystem.Instance.GetPlayerData();
                data.currentEra = currentEra;
                data.timesTimeTraveled++;
            }

            // イベント発火
            OnEraChanged?.Invoke(previousEra, currentEra);
            OnTimeTravelComplete?.Invoke();

            // UnityEvent発火
            if (currentEra == TimeEra.Past)
            {
                onSwitchToPast?.Invoke();
            }
            else
            {
                onSwitchToFuture?.Invoke();
            }

            Debug.Log($"TimeTravelManager: {previousEra} → {currentEra} にタイムトラベルしました");

            isTransitioning = false;
        }

        /// <summary>
        /// トランジションエフェクト
        /// </summary>
        private System.Collections.IEnumerator TransitionEffect(float duration)
        {
            // ここに画面フェードやワープエフェクトを実装
            // 現在は単純な待機
            yield return new WaitForSeconds(duration);
        }

        /// <summary>
        /// 時代に応じた環境を適用
        /// </summary>
        private void ApplyEraEnvironment(TimeEra era, bool animate)
        {
            Debug.Log($"TimeTravelManager: {era}の環境を適用");

            // シーン内の全てのEraObjectを探して状態を変更
            EraObject[] eraObjects = FindObjectsOfType<EraObject>();
            foreach (var obj in eraObjects)
            {
                obj.SetEra(era, animate);
            }

            // ライティングや環境設定を変更
            ApplyEraLighting(era);
            ApplyEraAmbient(era);
        }

        /// <summary>
        /// 時代に応じたライティングを適用
        /// </summary>
        private void ApplyEraLighting(TimeEra era)
        {
            // 環境光の設定
            if (era == TimeEra.Past)
            {
                // 過去：暖かい自然光
                RenderSettings.ambientLight = new Color(0.8f, 0.7f, 0.6f);
                RenderSettings.fogColor = new Color(0.7f, 0.6f, 0.5f);
            }
            else
            {
                // 未来：冷たい人工光
                RenderSettings.ambientLight = new Color(0.5f, 0.6f, 0.8f);
                RenderSettings.fogColor = new Color(0.4f, 0.5f, 0.7f);
            }
        }

        /// <summary>
        /// 時代に応じたアンビエントサウンドを適用
        /// </summary>
        private void ApplyEraAmbient(TimeEra era)
        {
            // アンビエントサウンドの切り替え（実装時にAudioClipを設定）
            // if (AudioManager.Instance != null)
            // {
            //     if (era == TimeEra.Past)
            //     {
            //         AudioManager.Instance.PlayAmbient(pastAmbientSound);
            //     }
            //     else
            //     {
            //         AudioManager.Instance.PlayAmbient(futureAmbientSound);
            //     }
            // }
        }

        /// <summary>
        /// 現在の時代を取得
        /// </summary>
        public TimeEra GetCurrentEra()
        {
            return currentEra;
        }

        /// <summary>
        /// 次にタイムトラベル可能になるまでの時間
        /// </summary>
        public float GetTimeTravelCooldownRemaining()
        {
            float remaining = timeTravelCooldown - (Time.time - lastTimeTravelTime);
            return Mathf.Max(0, remaining);
        }

        /// <summary>
        /// デバッグ用GUI
        /// </summary>
        private void OnGUI()
        {
            if (GameManager.Instance != null && GameManager.Instance.debugMode)
            {
                GUILayout.BeginArea(new Rect(Screen.width - 310, 10, 300, 150));
                GUILayout.Label($"=== タイムトラベル ===");
                GUILayout.Label($"現在の時代: {currentEra}");
                GUILayout.Label($"クールダウン: {GetTimeTravelCooldownRemaining():F1}秒");
                GUILayout.Label($"マナコスト: {timeTravelManaCost}");
                GUILayout.Label($"Tキー: 時代切り替え");
                
                if (isTransitioning)
                {
                    GUILayout.Label("トランジション中...");
                }
                
                GUILayout.EndArea();
            }
        }
    }
}

