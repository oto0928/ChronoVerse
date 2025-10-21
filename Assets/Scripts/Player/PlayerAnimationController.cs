using UnityEngine;

namespace ChronoVerse.Player
{
    /// <summary>
    /// プレイヤーのアニメーションを制御
    /// </summary>
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimationController : MonoBehaviour
    {
        private Animator animator;

        // アニメーションパラメータ名
        private readonly string PARAM_SPEED = "Speed";
        private readonly string PARAM_IS_GROUNDED = "IsGrounded";
        private readonly string PARAM_IS_SPRINTING = "IsSprinting";
        private readonly string PARAM_IS_CROUCHING = "IsCrouching";
        private readonly string PARAM_JUMP = "Jump";
        private readonly string PARAM_ATTACK = "Attack";
        private readonly string PARAM_ATTACK_TYPE = "AttackType";
        private readonly string PARAM_HIT = "Hit";
        private readonly string PARAM_DEATH = "Death";
        private readonly string PARAM_USE_SKILL = "UseSkill";

        private void Awake()
        {
            animator = GetComponent<Animator>();
            
            if (animator == null)
            {
                Debug.LogWarning("PlayerAnimationController: Animatorコンポーネントが見つかりません");
            }
        }

        /// <summary>
        /// 移動状態を設定
        /// </summary>
        public void SetMovementState(float speed, bool isSprinting, bool isCrouching)
        {
            if (animator == null) return;

            animator.SetFloat(PARAM_SPEED, speed);
            animator.SetBool(PARAM_IS_SPRINTING, isSprinting);
            animator.SetBool(PARAM_IS_CROUCHING, isCrouching);
        }

        /// <summary>
        /// 接地状態を設定
        /// </summary>
        public void SetGrounded(bool isGrounded)
        {
            if (animator == null) return;
            animator.SetBool(PARAM_IS_GROUNDED, isGrounded);
        }

        /// <summary>
        /// ジャンプアニメーションをトリガー
        /// </summary>
        public void TriggerJump()
        {
            if (animator == null) return;
            animator.SetTrigger(PARAM_JUMP);
        }

        /// <summary>
        /// 攻撃アニメーションをトリガー
        /// </summary>
        public void TriggerAttack(int attackType = 0)
        {
            if (animator == null) return;
            
            animator.SetInteger(PARAM_ATTACK_TYPE, attackType);
            animator.SetTrigger(PARAM_ATTACK);
        }

        /// <summary>
        /// スキル使用アニメーションをトリガー
        /// </summary>
        public void TriggerSkillUse()
        {
            if (animator == null) return;
            animator.SetTrigger(PARAM_USE_SKILL);
        }

        /// <summary>
        /// 被ダメージアニメーションをトリガー
        /// </summary>
        public void TriggerHit()
        {
            if (animator == null) return;
            animator.SetTrigger(PARAM_HIT);
        }

        /// <summary>
        /// 死亡アニメーションをトリガー
        /// </summary>
        public void TriggerDeath()
        {
            if (animator == null) return;
            animator.SetTrigger(PARAM_DEATH);
        }

        /// <summary>
        /// アニメーションの再生速度を設定
        /// </summary>
        public void SetAnimationSpeed(float speed)
        {
            if (animator == null) return;
            animator.speed = speed;
        }

        /// <summary>
        /// 特定のアニメーションステートかどうかを確認
        /// </summary>
        public bool IsInState(string stateName, int layer = 0)
        {
            if (animator == null) return false;
            return animator.GetCurrentAnimatorStateInfo(layer).IsName(stateName);
        }

        /// <summary>
        /// アニメーションイベント: 攻撃判定開始
        /// </summary>
        public void OnAttackStart()
        {
            // PlayerCombatシステムに通知（実装時）
            Debug.Log("Animation Event: 攻撃開始");
        }

        /// <summary>
        /// アニメーションイベント: 攻撃判定終了
        /// </summary>
        public void OnAttackEnd()
        {
            Debug.Log("Animation Event: 攻撃終了");
        }

        /// <summary>
        /// アニメーションイベント: 足音
        /// </summary>
        public void OnFootstep()
        {
            // 足音SEを再生（実装時）
            // AudioManager.Instance.PlaySFX(footstepSound);
        }
    }
}

