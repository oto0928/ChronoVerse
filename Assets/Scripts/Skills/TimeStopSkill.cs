using UnityEngine;
using ChronoVerse.Core;

namespace ChronoVerse.Skills
{
    /// <summary>
    /// 時間停止スキル
    /// </summary>
    public class TimeStopSkill : SkillBase
    {
        [Header("時間停止設定")]
        [SerializeField] private float duration = 3f;
        [SerializeField] private float slowdownFactor = 0.1f;
        [SerializeField] private float radius = 15f;

        private bool isTimeStopActive = false;

        protected override void PerformSkill()
        {
            StartCoroutine(PerformTimeStop());
        }

        private System.Collections.IEnumerator PerformTimeStop()
        {
            isTimeStopActive = true;
            
            Debug.Log($"時間停止発動！ (継続時間: {duration}秒)");

            // エフェクト生成
            SpawnEffect(transform.position, Quaternion.identity);

            // 範囲内の敵を遅くする
            Collider[] enemies = Physics.OverlapSphere(transform.position, radius);
            System.Collections.Generic.List<ChronoVerse.Enemy.EnemyBase> affectedEnemies = 
                new System.Collections.Generic.List<ChronoVerse.Enemy.EnemyBase>();

            foreach (var collider in enemies)
            {
                var enemy = collider.GetComponent<ChronoVerse.Enemy.EnemyBase>();
                if (enemy != null)
                {
                    enemy.ApplyTimeSlow(slowdownFactor);
                    affectedEnemies.Add(enemy);
                }
            }

            // 画面エフェクト（オプション）
            // PostProcessingで時間停止エフェクトを追加

            // 継続時間待機
            yield return new WaitForSeconds(duration);

            // 時間停止解除
            foreach (var enemy in affectedEnemies)
            {
                if (enemy != null)
                {
                    enemy.RemoveTimeSlow();
                }
            }

            isTimeStopActive = false;
            isActive = false;
            
            Debug.Log("時間停止解除");
        }

        protected override void OnLevelUp()
        {
            base.OnLevelUp();
            
            // レベルに応じて継続時間と範囲を強化
            duration += 0.5f;
            radius += 2f;
        }

        private void OnDrawGizmosSelected()
        {
            // 効果範囲を可視化
            Gizmos.color = new Color(0.5f, 0.5f, 1f, 0.3f);
            Gizmos.DrawSphere(transform.position, radius);
        }
    }
}

