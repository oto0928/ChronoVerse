using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.Player
{
    /// <summary>
    /// プレイヤーキャラクターの移動と基本操作を制御
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("移動設定")]
        [SerializeField] private float walkSpeed = 5f;
        [SerializeField] private float sprintSpeed = 8f;
        [SerializeField] private float crouchSpeed = 2.5f;
        [SerializeField] private float rotationSpeed = 10f;

        [Header("ジャンプ設定")]
        [SerializeField] private float jumpHeight = 2f;
        [SerializeField] private float gravity = -15f;

        [Header("地面判定")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private float groundDistance = 0.4f;
        [SerializeField] private LayerMask groundMask;

        // コンポーネント参照
        private CharacterController characterController;
        private PlayerAnimationController animationController;
        private PlayerStats playerStats;

        // 状態
        private Vector3 velocity;
        private bool isGrounded;
        private bool isSprinting;
        private bool isCrouching;

        // 入力
        private Vector2 moveInput;
        private bool jumpInput;
        private bool sprintInput;
        private bool crouchInput;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            animationController = GetComponent<PlayerAnimationController>();
            playerStats = GetComponent<PlayerStats>();
        }

        private void Start()
        {
            // カーソルを画面中央にロック
            if (GameManager.Instance != null && GameManager.Instance.currentGameState == GameState.Playing)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }

        private void Update()
        {
            // ゲームが一時停止中は操作を受け付けない
            if (GameManager.Instance != null && GameManager.Instance.currentGameState != GameState.Playing)
            {
                return;
            }

            HandleInput();
            HandleGroundCheck();
            HandleMovement();
            HandleJump();
            HandleGravity();
        }

        /// <summary>
        /// 入力処理
        /// </summary>
        private void HandleInput()
        {
            // 移動入力
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            moveInput = new Vector2(horizontal, vertical).normalized;

            // ジャンプ入力
            jumpInput = Input.GetButtonDown("Jump");

            // スプリント入力
            sprintInput = Input.GetKey(KeyCode.LeftShift);

            // しゃがみ入力
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                isCrouching = !isCrouching;
            }
        }

        /// <summary>
        /// 地面判定
        /// </summary>
        private void HandleGroundCheck()
        {
            if (groundCheck != null)
            {
                isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
            }
            else
            {
                isGrounded = characterController.isGrounded;
            }

            // 地面に接地したら垂直速度をリセット
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }

        /// <summary>
        /// 移動処理
        /// </summary>
        private void HandleMovement()
        {
            // 移動速度の決定
            float currentSpeed = walkSpeed;
            
            if (isCrouching)
            {
                currentSpeed = crouchSpeed;
                isSprinting = false;
            }
            else if (sprintInput && moveInput.y > 0) // 前進時のみスプリント可能
            {
                currentSpeed = sprintSpeed;
                isSprinting = true;
            }
            else
            {
                isSprinting = false;
            }

            // カメラの向きを基準にした移動方向を計算
            Vector3 forward = Camera.main.transform.forward;
            Vector3 right = Camera.main.transform.right;
            
            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 moveDirection = forward * moveInput.y + right * moveInput.x;

            // キャラクターを移動
            if (moveDirection.magnitude > 0.1f)
            {
                characterController.Move(moveDirection * currentSpeed * Time.deltaTime);

                // キャラクターを移動方向に回転
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }

            // アニメーションの更新
            if (animationController != null)
            {
                animationController.SetMovementState(moveInput.magnitude, isSprinting, isCrouching);
            }
        }

        /// <summary>
        /// ジャンプ処理
        /// </summary>
        private void HandleJump()
        {
            if (jumpInput && isGrounded && !isCrouching)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                
                if (animationController != null)
                {
                    animationController.TriggerJump();
                }
            }
        }

        /// <summary>
        /// 重力処理
        /// </summary>
        private void HandleGravity()
        {
            velocity.y += gravity * Time.deltaTime;
            characterController.Move(velocity * Time.deltaTime);
        }

        /// <summary>
        /// ノックバック効果
        /// </summary>
        public void ApplyKnockback(Vector3 direction, float force)
        {
            velocity += direction.normalized * force;
        }

        /// <summary>
        /// テレポート
        /// </summary>
        public void Teleport(Vector3 position)
        {
            characterController.enabled = false;
            transform.position = position;
            characterController.enabled = true;
            velocity = Vector3.zero;
        }

        /// <summary>
        /// 移動を一時的に無効化
        /// </summary>
        public void SetMovementEnabled(bool enabled)
        {
            this.enabled = enabled;
        }

        private void OnDrawGizmosSelected()
        {
            // 地面判定の可視化
            if (groundCheck != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(groundCheck.position, groundDistance);
            }
        }
    }
}

