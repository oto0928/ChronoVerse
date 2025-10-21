using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.TimeTravel
{
    /// <summary>
    /// 時代によって表示/非表示が切り替わるオブジェクト
    /// </summary>
    public class EraObject : MonoBehaviour
    {
        [Header("時代設定")]
        [SerializeField] private TimeEra activeEra = TimeEra.Past;
        [SerializeField] private EraObjectMode mode = EraObjectMode.ToggleActive;

        [Header("アニメーション設定")]
        [SerializeField] private bool useAnimation = true;
        [SerializeField] private float transitionDuration = 1f;

        [Header("過去バージョン")]
        [SerializeField] private GameObject pastVersion;

        [Header("未来バージョン")]
        [SerializeField] private GameObject futureVersion;

        [Header("マテリアル切り替え")]
        [SerializeField] private Material pastMaterial;
        [SerializeField] private Material futureMaterial;

        private Renderer objectRenderer;
        private Vector3 originalScale;

        private void Awake()
        {
            objectRenderer = GetComponent<Renderer>();
            originalScale = transform.localScale;
        }

        private void Start()
        {
            // 初期状態を設定
            if (TimeTravelManager.Instance != null)
            {
                SetEra(TimeTravelManager.Instance.GetCurrentEra(), false);
            }
            else
            {
                SetEra(activeEra, false);
            }
        }

        /// <summary>
        /// 時代に応じた状態を設定
        /// </summary>
        public void SetEra(TimeEra era, bool animate)
        {
            bool shouldBeActive = (era == activeEra);

            switch (mode)
            {
                case EraObjectMode.ToggleActive:
                    HandleToggleActive(shouldBeActive, animate);
                    break;

                case EraObjectMode.SwapVersion:
                    HandleSwapVersion(era, animate);
                    break;

                case EraObjectMode.ChangeMaterial:
                    HandleChangeMaterial(era);
                    break;

                case EraObjectMode.ChangeAppearance:
                    HandleChangeAppearance(shouldBeActive, animate);
                    break;
            }
        }

        /// <summary>
        /// アクティブ/非アクティブを切り替え
        /// </summary>
        private void HandleToggleActive(bool active, bool animate)
        {
            if (animate && useAnimation)
            {
                if (active)
                {
                    StartCoroutine(FadeIn());
                }
                else
                {
                    StartCoroutine(FadeOut());
                }
            }
            else
            {
                gameObject.SetActive(active);
            }
        }

        /// <summary>
        /// 過去版と未来版を入れ替え
        /// </summary>
        private void HandleSwapVersion(TimeEra era, bool animate)
        {
            if (pastVersion != null && futureVersion != null)
            {
                bool isPast = (era == TimeEra.Past);
                
                if (animate && useAnimation)
                {
                    StartCoroutine(SwapVersionsAnimated(isPast));
                }
                else
                {
                    pastVersion.SetActive(isPast);
                    futureVersion.SetActive(!isPast);
                }
            }
        }

        /// <summary>
        /// マテリアルを変更
        /// </summary>
        private void HandleChangeMaterial(TimeEra era)
        {
            if (objectRenderer != null)
            {
                Material targetMaterial = (era == TimeEra.Past) ? pastMaterial : futureMaterial;
                if (targetMaterial != null)
                {
                    objectRenderer.material = targetMaterial;
                }
            }
        }

        /// <summary>
        /// 見た目を変更（透明度等）
        /// </summary>
        private void HandleChangeAppearance(bool visible, bool animate)
        {
            if (objectRenderer != null && animate && useAnimation)
            {
                StartCoroutine(ChangeOpacity(visible ? 1f : 0.3f));
            }
        }

        /// <summary>
        /// フェードイン
        /// </summary>
        private System.Collections.IEnumerator FadeIn()
        {
            gameObject.SetActive(true);
            transform.localScale = Vector3.zero;

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / transitionDuration;
                transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, t);
                yield return null;
            }

            transform.localScale = originalScale;
        }

        /// <summary>
        /// フェードアウト
        /// </summary>
        private System.Collections.IEnumerator FadeOut()
        {
            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / transitionDuration;
                transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
                yield return null;
            }

            gameObject.SetActive(false);
            transform.localScale = originalScale;
        }

        /// <summary>
        /// バージョンをアニメーション付きで入れ替え
        /// </summary>
        private System.Collections.IEnumerator SwapVersionsAnimated(bool showPast)
        {
            GameObject hideObj = showPast ? futureVersion : pastVersion;
            GameObject showObj = showPast ? pastVersion : futureVersion;

            // 現在のオブジェクトをフェードアウト
            if (hideObj != null && hideObj.activeSelf)
            {
                float elapsed = 0f;
                Vector3 hideScale = hideObj.transform.localScale;
                
                while (elapsed < transitionDuration / 2f)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / (transitionDuration / 2f);
                    hideObj.transform.localScale = Vector3.Lerp(hideScale, Vector3.zero, t);
                    yield return null;
                }
                
                hideObj.SetActive(false);
                hideObj.transform.localScale = hideScale;
            }

            // 新しいオブジェクトをフェードイン
            if (showObj != null)
            {
                showObj.SetActive(true);
                Vector3 showScale = showObj.transform.localScale;
                showObj.transform.localScale = Vector3.zero;

                float elapsed = 0f;
                while (elapsed < transitionDuration / 2f)
                {
                    elapsed += Time.deltaTime;
                    float t = elapsed / (transitionDuration / 2f);
                    showObj.transform.localScale = Vector3.Lerp(Vector3.zero, showScale, t);
                    yield return null;
                }
                
                showObj.transform.localScale = showScale;
            }
        }

        /// <summary>
        /// 透明度を変更
        /// </summary>
        private System.Collections.IEnumerator ChangeOpacity(float targetOpacity)
        {
            if (objectRenderer == null) yield break;

            Material mat = objectRenderer.material;
            Color startColor = mat.color;
            Color targetColor = new Color(startColor.r, startColor.g, startColor.b, targetOpacity);

            float elapsed = 0f;
            while (elapsed < transitionDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / transitionDuration;
                mat.color = Color.Lerp(startColor, targetColor, t);
                yield return null;
            }

            mat.color = targetColor;
        }

        private void OnDrawGizmos()
        {
            // エディタ上で時代を可視化
            Gizmos.color = (activeEra == TimeEra.Past) ? Color.yellow : Color.cyan;
            Gizmos.DrawWireCube(transform.position, transform.localScale);
        }
    }

    /// <summary>
    /// EraObjectの動作モード
    /// </summary>
    public enum EraObjectMode
    {
        ToggleActive,       // オブジェクトのアクティブ/非アクティブを切り替え
        SwapVersion,        // 過去版と未来版のオブジェクトを入れ替え
        ChangeMaterial,     // マテリアルを変更
        ChangeAppearance    // 見た目を変更（透明度等）
    }
}

