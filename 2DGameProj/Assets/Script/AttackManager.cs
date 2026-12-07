using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackManager : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private EnemyAttack[] enemies;

    [Header("Attack Timing Settings")]
    [SerializeField] private float previewInterval = 0.5f;
    [SerializeField] private float previewHoldTime = 0.5f;
    [SerializeField] private float beforeAttackDelay = 0.5f;
    [SerializeField] private float attackInterval = 0.3f;
    [SerializeField] private float cycleDelay = 2f;

    private List<EnemyAttack> attackOrder = new();

    private IEnumerator Start()
    {
        // 모든 적의 초기화가 끝날 때까지 대기
        yield return null;

        yield return StartCoroutine(AttackLoop());
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            HideAllIndicators();

            // 공격 순서 결정
            CreateAttackOrder();

            // 모든 적이 사망했다면 종료
            if (attackOrder.Count == 0)
                yield break;

            // 공격 순서 예고
            yield return StartCoroutine(PreviewAttackOrder());

            // 말풍선 숨기기
            HideAllIndicators();

            // 공격 시작 전 대기
            yield return new WaitForSeconds(beforeAttackDelay);

            // 순차적으로 공격
            yield return StartCoroutine(ExecuteAttackOrder());

            // 다음 공격 사이클까지 대기
            yield return new WaitForSeconds(cycleDelay);
        }
    }

    // 공격 순서를 랜덤으로 결정
    private void CreateAttackOrder()
    {
        attackOrder.Clear();

        foreach (EnemyAttack enemy in enemies)
        {
            if (enemy != null &&
                enemy.isActiveAndEnabled &&
                !attackOrder.Contains(enemy))
            {
                attackOrder.Add(enemy);
            }
        }

        // Fisher-Yates Shuffle
        for (int i = attackOrder.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            EnemyAttack temp = attackOrder[i];

            attackOrder[i] = attackOrder[randomIndex];
            attackOrder[randomIndex] = temp;
        }
    }

    // 공격 이미지 순서대로 표시
    private IEnumerator PreviewAttackOrder()
    {
        foreach (EnemyAttack enemy in attackOrder)
        {
            if (enemy == null || !enemy.isActiveAndEnabled)
                continue;

            AttackIndicator indicator =
                enemy.GetComponent<AttackIndicator>();

            if (indicator != null)
            {
                indicator.ShowAttack();
            }
            else
            {
                Debug.LogWarning(
                    enemy.name + ": AttackIndicator 없음"
                );
            }

            yield return new WaitForSeconds(previewInterval);
        }

        yield return new WaitForSeconds(previewHoldTime);
    }

    // 모든 말풍선 숨기기
    private void HideAllIndicators()
    {
        foreach (EnemyAttack enemy in enemies)
        {
            if (enemy == null)
                continue;

            AttackIndicator indicator =
                enemy.GetComponent<AttackIndicator>();

            if (indicator != null)
            {
                indicator.HideOrder();
            }
        }
    }

    // 결정된 순서대로 공격
    private IEnumerator ExecuteAttackOrder()
    {
        foreach (EnemyAttack enemy in attackOrder)
        {
            if (enemy == null || !enemy.isActiveAndEnabled)
                continue;

            // 투사체 생성 및 반환
            GameObject projectile = enemy.Fire();

            // 투사체가 사라질 때까지 대기
            while (projectile != null &&
                   projectile.activeInHierarchy)
            {
                yield return null;
            }

            // 다음 공격 전 짧은 대기
            yield return new WaitForSeconds(attackInterval);
        }
    }
}