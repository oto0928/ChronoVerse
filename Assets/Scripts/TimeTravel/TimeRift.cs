using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.TimeTravel
{
    /// <summary>
    /// 時空の裂け目（タイムトラベルポイント）
    /// プレイヤーがこのオブジェクトに近づくとタイムトラベルが可能になる
    /// </summary>
    public class TimeRift : MonoBehaviour
    {
        [Header("タイムリフト設定")]
        [SerializeField] private TimeEra targetEra = TimeEra.Future;
        [SerializeField] private bool autoTravel = false;
        [SerializeField] private float interactionDistance = 3f;

        [Header("エフェクト")]
        [SerializeField] private GameObject riftEffectPrefab;
        [SerializeField] private Light riftLight;
        [SerializeField] private ParticleSystem particles;

        [Header("UI")]
        [SerializeField] private GameObject interactionPrompt;
        [SerializeField] private string promptText = "Eキーで時代を移動";

        private GameObject player;
        private bool playerInRange = false;
        private GameObject currentEffect;

        private void Start()
        {
            // プレイヤーを探す
            player = GameObject.FindGameObjectWithTag("Player");

            // エフェクトを生成
            if (riftEffectPrefab != null)
            {
                currentEffect = Instantiate(riftEffectPrefab, transform.position, Quaternion.identity, transform);
            }

            // ライトの色を時代に応じて設定
            if (riftLight != null)
            {
                riftLight.color = (targetEra == TimeEra.Past) ? new Color(1f, 0.8f, 0.4f) : new Color(0.4f, 0.8f, 1f);
            }

            // パーティクルを再生
            if (particles != null)
            {
                particles.Play();
            }

            // UIを非表示
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }

        private void Update()
        {
            if (player == null) return;

            // プレイヤーとの距離をチェック
            float distance = Vector3.Distance(transform.position, player.transform.position);
            playerInRange = distance <= interactionDistance;

            // UIの表示/非表示
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(playerInRange);
            }

            // 自動タイムトラベル
            if (playerInRange && autoTravel)
            {
                TriggerTimeTravel();
            }

            // 手動タイムトラベル（Eキー）
            if (playerInRange && Input.GetKeyDown(KeyCode.E))
            {
                TriggerTimeTravel();
            }
        }

        /// <summary>
        /// タイムトラベルを実行
        /// </summary>
        private void TriggerTimeTravel()
        {
            if (TimeTravelManager.Instance != null)
            {
                if (TimeTravelManager.Instance.CanTimeTravel())
                {
                    TimeTravelManager.Instance.SwitchToEra(targetEra);
                }
            }
        }

        /// <summary>
        /// プレイヤーが範囲に入った時
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                Debug.Log($"TimeRift: プレイヤーが時空の裂け目に接近 (目標時代: {targetEra})");
                
                // エフェクトを強化
                if (particles != null)
                {
                    var emission = particles.emission;
                    emission.rateOverTime = 100f;
                }
            }
        }

        /// <summary>
        /// プレイヤーが範囲から出た時
        /// </summary>
        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                // エフェクトを通常に戻す
                if (particles != null)
                {
                    var emission = particles.emission;
                    emission.rateOverTime = 50f;
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            // インタラクション範囲を可視化
            Gizmos.color = (targetEra == TimeEra.Past) ? Color.yellow : Color.cyan;
            Gizmos.DrawWireSphere(transform.position, interactionDistance);
        }
    }
}

