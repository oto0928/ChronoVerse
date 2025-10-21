using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.Player
{
    /// <summary>
    /// プレイヤーカメラの制御（3人称視点）
    /// </summary>
    public class PlayerCameraController : MonoBehaviour
    {
        [Header("ターゲット設定")]
        [SerializeField] private Transform target;              // プレイヤーのTransform
        [SerializeField] private Vector3 offset = new Vector3(0, 2, -5);  // カメラのオフセット

        [Header("カメラ設定")]
        [SerializeField] private float mouseSensitivity = 100f;
        [SerializeField] private float smoothSpeed = 10f;
        [SerializeField] private float minVerticalAngle = -30f;
        [SerializeField] private float maxVerticalAngle = 60f;

        [Header("ズーム設定")]
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float minZoomDistance = 3f;
        [SerializeField] private float maxZoomDistance = 10f;
        [SerializeField] private float currentZoomDistance = 5f;

        [Header("障害物回避")]
        [SerializeField] private float collisionOffset = 0.3f;
        [SerializeField] private LayerMask collisionLayers;

        private float horizontalAngle = 0f;
        private float verticalAngle = 0f;
        private Vector3 currentVelocity;

        private void Start()
        {
            // プレイヤーを自動検索
            if (target == null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    target = player.transform;
                }
                else
                {
                    Debug.LogWarning("PlayerCameraController: プレイヤーが見つかりません");
                }
            }

            // 初期角度を設定
            if (target != null)
            {
                Vector3 angles = transform.eulerAngles;
                horizontalAngle = angles.y;
                verticalAngle = angles.x;
            }
        }

        private void LateUpdate()
        {
            if (target == null) return;

            // ゲームが一時停止中はカメラ操作を受け付けない
            if (GameManager.Instance != null && GameManager.Instance.currentGameState != GameState.Playing)
            {
                return;
            }

            HandleCameraRotation();
            HandleCameraZoom();
            UpdateCameraPosition();
        }

        /// <summary>
        /// カメラの回転処理
        /// </summary>
        private void HandleCameraRotation()
        {
            // マウス入力
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

            // 水平回転
            horizontalAngle += mouseX;

            // 垂直回転（制限付き）
            verticalAngle -= mouseY;
            verticalAngle = Mathf.Clamp(verticalAngle, minVerticalAngle, maxVerticalAngle);
        }

        /// <summary>
        /// カメラのズーム処理
        /// </summary>
        private void HandleCameraZoom()
        {
            float scrollInput = Input.GetAxis("Mouse ScrollWheel");
            
            if (scrollInput != 0)
            {
                currentZoomDistance -= scrollInput * zoomSpeed;
                currentZoomDistance = Mathf.Clamp(currentZoomDistance, minZoomDistance, maxZoomDistance);
            }
        }

        /// <summary>
        /// カメラの位置更新
        /// </summary>
        private void UpdateCameraPosition()
        {
            // 回転を適用
            Quaternion rotation = Quaternion.Euler(verticalAngle, horizontalAngle, 0);

            // オフセットにズーム距離を適用
            Vector3 zoomedOffset = offset.normalized * currentZoomDistance;

            // 目標位置を計算
            Vector3 targetPosition = target.position + rotation * zoomedOffset;

            // 障害物との衝突チェック
            Vector3 finalPosition = HandleCameraCollision(target.position, targetPosition);

            // スムーズに移動
            transform.position = Vector3.SmoothDamp(transform.position, finalPosition, ref currentVelocity, 1f / smoothSpeed);

            // カメラをターゲットに向ける
            transform.LookAt(target.position + Vector3.up * 1.5f);
        }

        /// <summary>
        /// カメラと障害物の衝突を処理
        /// </summary>
        private Vector3 HandleCameraCollision(Vector3 targetPos, Vector3 cameraPos)
        {
            Vector3 direction = cameraPos - targetPos;
            float distance = direction.magnitude;

            RaycastHit hit;
            if (Physics.Raycast(targetPos, direction.normalized, out hit, distance, collisionLayers))
            {
                // 障害物がある場合、カメラを手前に移動
                return hit.point - direction.normalized * collisionOffset;
            }

            return cameraPos;
        }

        /// <summary>
        /// カメラの感度を設定
        /// </summary>
        public void SetSensitivity(float sensitivity)
        {
            mouseSensitivity = sensitivity;
        }

        /// <summary>
        /// カメラシェイク効果
        /// </summary>
        public void ShakeCamera(float duration, float magnitude)
        {
            StartCoroutine(CameraShakeCoroutine(duration, magnitude));
        }

        private System.Collections.IEnumerator CameraShakeCoroutine(float duration, float magnitude)
        {
            Vector3 originalPosition = transform.localPosition;
            float elapsed = 0f;

            while (elapsed < duration)
            {
                float x = Random.Range(-1f, 1f) * magnitude;
                float y = Random.Range(-1f, 1f) * magnitude;

                transform.localPosition = originalPosition + new Vector3(x, y, 0);

                elapsed += Time.deltaTime;
                yield return null;
            }

            transform.localPosition = originalPosition;
        }

        private void OnDrawGizmosSelected()
        {
            if (target == null) return;

            // カメラの目標位置を可視化
            Gizmos.color = Color.blue;
            Quaternion rotation = Quaternion.Euler(verticalAngle, horizontalAngle, 0);
            Vector3 zoomedOffset = offset.normalized * currentZoomDistance;
            Vector3 targetPosition = target.position + rotation * zoomedOffset;
            
            Gizmos.DrawWireSphere(targetPosition, 0.5f);
            Gizmos.DrawLine(target.position, targetPosition);
        }
    }
}

