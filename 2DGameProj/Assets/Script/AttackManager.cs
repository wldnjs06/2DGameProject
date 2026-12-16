using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackManager : MonoBehaviour
{
    [Header("Round Settings")]
    [SerializeField] private int maxRound = 5;
    [SerializeField] private float roundStartDelay = 2f;
    [SerializeField] private float roundClearDelay = 2f;

    [Header("Player")]
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Enemies")]
    [SerializeField] private EnemyAttack[] enemies;

    [Header("Attack Prefabs")]
    [SerializeField] private GameObject normalFireball;
    [SerializeField] private GameObject fastFireball;
    [SerializeField] private GameObject enhancedFireball;
    [SerializeField] private GameObject changeFireball;

    [Header("Attack Timing")]
    [SerializeField] private float previewInterval = 0.5f;
    [SerializeField] private float previewEndDelay = 0.5f;
    [SerializeField] private float attackInterval = 0.5f;
    [SerializeField] private float cycleInterval = 1f;

    [Header("Game State")]
    [SerializeField] private int currentRound = 1;
    [SerializeField] private int currentPhase = 1;

    private bool isGameOver = false;
    private bool isVictory = false;

    // 현재 발사된 투사체
    private GameObject currentProjectile;

    // 공격 유형 순환 인덱스
    private int attackTypeIndex = 0;

    public int CurrentRound => currentRound;
    public int CurrentPhase => currentPhase;
    public bool IsGameOver => isGameOver;
    public bool IsVictory => isVictory;

    // ========================================
    // 적의 공격 계획을 저장하는 클래스
    // ========================================

    private class PlannedAttack
    {
        public EnemyAttack enemy;
        public AttackType attackType;
        public GameObject projectilePrefab;

        public PlannedAttack(
            EnemyAttack enemy,
            AttackType attackType,
            GameObject projectilePrefab)
        {
            this.enemy = enemy;
            this.attackType = attackType;
            this.projectilePrefab = projectilePrefab;
        }
    }

    private void Start()
    {
        // 필수 객체 및 공격 프리팹 연결 확인
        if (playerHealth == null ||
            enemies == null ||
            enemies.Length == 0 ||
            normalFireball == null ||
            fastFireball == null ||
            enhancedFireball == null ||
            changeFireball == null)
        {
            Debug.LogError("AttackManager 연결 오류");
            return;
        }

        // 적 객체 및 체력 컴포넌트 확인
        foreach (EnemyAttack enemy in enemies)
        {
            if (enemy == null ||
                enemy.GetComponent<EnemyHealth>() == null)
            {
                Debug.LogError("Enemy 또는 EnemyHealth 연결 오류");
                return;
            }
        }

        // 전체 게임 진행 시작
        StartCoroutine(GameLoop());
    }

    // ========================================
    // 전체 게임 진행
    // ========================================

    private IEnumerator GameLoop()
    {
        for (int round = 1; round <= maxRound; round++)
        {
            currentRound = round;

            // 새로운 라운드 초기화
            InitializeRound();

            Debug.Log("ROUND " + currentRound + " START");

            yield return new WaitForSeconds(roundStartDelay);

            // 플레이어와 적이 살아 있는 동안 페이즈 반복
            while (!playerHealth.IsDead && !AreAllEnemiesDead())
            {
                Debug.Log(
                    "ROUND " + currentRound +
                    " / PHASE " + currentPhase
                );

                // 살아 있는 적의 공격 순서 결정
                List<EnemyAttack> attackOrder =
                    CreateAttackOrder();

                // 각 적이 사용할 공격 유형과 프리팹을 미리 결정
                List<PlannedAttack> attackPlan =
                    CreateAttackPlan(attackOrder);

                // 말풍선을 이용한 공격 순서 및 유형 예고
                yield return PreviewAttackOrder(attackPlan);

                // 미리 결정한 공격을 순차적으로 실행
                yield return ExecuteAttackOrder(attackPlan);

                // 라운드 종료 조건 확인
                if (playerHealth.IsDead || AreAllEnemiesDead())
                    break;

                // 다음 페이즈로 전환
                currentPhase++;

                // 다음 페이즈까지 대기
                yield return new WaitForSeconds(cycleInterval);
            }

            // 플레이어가 사망한 경우 게임 오버
            if (playerHealth.IsDead)
            {
                GameOver();
                yield break;
            }

            // 모든 적을 처치한 경우 라운드 클리어
            Debug.Log("ROUND " + currentRound + " CLEAR");

            // 마지막 라운드가 아니라면 다음 라운드 준비
            if (currentRound < maxRound)
            {
                yield return new WaitForSeconds(roundClearDelay);
            }
        }

        // 모든 라운드 클리어
        GameClear();
    }

    // ========================================
    // 라운드 초기화
    // ========================================

    private void InitializeRound()
    {
        // 남아 있는 투사체 제거
        RemoveCurrentProjectile();

        // 페이즈 초기화
        currentPhase = 1;

        // 공격 유형 순환 초기화
        attackTypeIndex = 0;

        // 플레이어 체력 초기화
        playerHealth.ResetHealth();

        // 모든 적의 체력 초기화 및 부활
        foreach (EnemyAttack enemy in enemies)
        {
            if (enemy == null)
                continue;

            EnemyHealth enemyHealth =
                enemy.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.ResetHealth();
            }
        }

        // 모든 공격 예고 말풍선 숨기기
        HideAllIndicators();
    }

    // ========================================
    // 살아 있는 적의 공격 순서 생성
    // ========================================

    private List<EnemyAttack> CreateAttackOrder()
    {
        List<EnemyAttack> attackOrder =
            new List<EnemyAttack>();

        // 살아 있는 적만 공격 순서에 포함
        foreach (EnemyAttack enemy in enemies)
        {
            if (IsEnemyAlive(enemy))
            {
                attackOrder.Add(enemy);
            }
        }

        // Fisher-Yates Shuffle을 이용한 공격 순서 무작위 결정
        for (int i = attackOrder.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            EnemyAttack temp = attackOrder[i];

            attackOrder[i] = attackOrder[randomIndex];
            attackOrder[randomIndex] = temp;
        }

        return attackOrder;
    }

    // ========================================
    // 현재 페이즈의 공격 계획 생성
    // ========================================

    private List<PlannedAttack> CreateAttackPlan(
        List<EnemyAttack> attackOrder)
    {
        List<PlannedAttack> attackPlan =
            new List<PlannedAttack>();

        foreach (EnemyAttack enemy in attackOrder)
        {
            // 사망한 적은 공격 계획에서 제외
            if (!IsEnemyAlive(enemy))
                continue;

            // 현재 라운드와 페이즈에 맞는 공격 유형 선택
            AttackType type = SelectAttackType();

            // 공격 유형에 맞는 프리팹 가져오기
            GameObject prefab = GetProjectilePrefab(type);

            if (prefab == null)
            {
                Debug.LogWarning("공격 프리팹 연결 오류");
                continue;
            }

            // 적, 공격 유형, 공격 프리팹을 함께 저장
            attackPlan.Add(
                new PlannedAttack(enemy, type, prefab)
            );
        }

        return attackPlan;
    }

    // ========================================
    // 적의 공격 순서 및 공격 유형 예고
    // ========================================

    private IEnumerator PreviewAttackOrder(
        List<PlannedAttack> attackPlan)
    {
        // 기존 말풍선 숨기기
        HideAllIndicators();

        foreach (PlannedAttack attack in attackPlan)
        {
            // 사망한 적은 공격 예고에서 제외
            if (!IsEnemyAlive(attack.enemy))
                continue;

            // 적의 AttackIndicator 컴포넌트 가져오기
            AttackIndicator indicator =
                attack.enemy.GetComponentInChildren<AttackIndicator>(true);

            // 공격 예고 말풍선에 해당 공격 프리팹의 이미지 표시
            if (indicator != null)
            {
                indicator.ShowAttack(
                    attack.projectilePrefab
                );
            }

            // 다음 적의 말풍선 표시까지 대기
            yield return new WaitForSeconds(previewInterval);
        }

        // 모든 공격 순서 예고 후 대기
        yield return new WaitForSeconds(previewEndDelay);

        // 공격 시작 전 모든 말풍선 숨기기
        HideAllIndicators();
    }

    // ========================================
    // 공격 계획에 따른 순차 공격 실행
    // ========================================

    private IEnumerator ExecuteAttackOrder(
        List<PlannedAttack> attackPlan)
    {
        foreach (PlannedAttack attack in attackPlan)
        {
            // 게임 종료 또는 라운드 종료 조건 확인
            if (playerHealth.IsDead || AreAllEnemiesDead())
                yield break;

            // 사망한 적은 공격하지 않음
            if (!IsEnemyAlive(attack.enemy))
                continue;

            // 공격 프리팹 연결 확인
            if (attack.projectilePrefab == null)
            {
                Debug.LogWarning("공격 프리팹 연결 오류");
                continue;
            }

            // 말풍선에서 예고했던 공격 프리팹 발사
            currentProjectile = attack.enemy.Fire(
                attack.projectilePrefab
            );

            Debug.Log(
                "ROUND " + currentRound +
                " / PHASE " + currentPhase +
                " / " + attack.enemy.name +
                " / " + attack.attackType
            );

            // 현재 투사체가 사라질 때까지 대기
            // 한 번에 하나의 투사체만 존재하도록 제한
            while (currentProjectile != null &&
                   currentProjectile.activeInHierarchy &&
                   !playerHealth.IsDead)
            {
                yield return null;
            }

            // 플레이어가 사망한 경우 남은 투사체 제거
            if (playerHealth.IsDead)
            {
                RemoveCurrentProjectile();
                yield break;
            }

            currentProjectile = null;

            // 모든 적이 사망한 경우 공격 종료
            if (AreAllEnemiesDead())
                yield break;

            // 다음 적의 공격까지 대기
            yield return new WaitForSeconds(attackInterval);
        }
    }

    // ========================================
    // 라운드 및 페이즈별 공격 유형 선택
    // ========================================

    private AttackType SelectAttackType()
    {
        // 첫 번째 페이즈에서는 새로 추가된 공격만 사용
        if (currentPhase == 1)
        {
            switch (currentRound)
            {
                case 1:
                    // 1라운드: 일반 공격
                    return AttackType.Normal;

                case 2:
                    // 2라운드 첫 페이즈: 빠른 공격
                    return AttackType.Fast;

                case 3:
                    // 3라운드 첫 페이즈: 강화 공격
                    return AttackType.Enhanced;

                case 4:
                    // 4라운드 첫 페이즈: 스위치 공격
                    return AttackType.Change;
            }
        }

        // 현재 라운드에서 사용 가능한 공격 유형
        AttackType[] availableTypes;

        switch (currentRound)
        {
            case 1:

                // 일반 공격만 사용
                availableTypes = new AttackType[]
                {
                    AttackType.Normal
                };

                break;

            case 2:

                // 일반 공격, 빠른 공격
                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast
                };

                break;

            case 3:

                // 일반 공격, 빠른 공격, 강화 공격
                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast,
                    AttackType.Enhanced
                };

                break;

            case 4:

                // 일반 공격, 빠른 공격, 강화 공격, 스위치 공격
                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast,
                    AttackType.Enhanced,
                    AttackType.Change
                };

                break;

            default:

                // 5라운드: 첫 페이즈부터 모든 공격 무작위 선택
                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast,
                    AttackType.Enhanced,
                    AttackType.Change
                };

                return availableTypes[
                    Random.Range(0, availableTypes.Length)
                ];
        }

        // 1~4라운드의 두 번째 페이즈부터 공격 유형 순환
        AttackType selectedType =
            availableTypes[
                attackTypeIndex % availableTypes.Length
            ];

        // 다음 공격 유형으로 이동
        attackTypeIndex++;

        return selectedType;
    }

    // ========================================
    // 공격 유형에 맞는 프리팹 반환
    // ========================================

    private GameObject GetProjectilePrefab(AttackType type)
    {
        switch (type)
        {
            case AttackType.Normal:
                return normalFireball;

            case AttackType.Fast:
                return fastFireball;

            case AttackType.Enhanced:
                return enhancedFireball;

            case AttackType.Change:
                return changeFireball;

            default:
                return normalFireball;
        }
    }

    // ========================================
    // 적의 생존 여부 확인
    // ========================================

    private bool IsEnemyAlive(EnemyAttack enemy)
    {
        if (enemy == null)
            return false;

        // 비활성화된 적은 사망 상태로 판단
        if (!enemy.gameObject.activeInHierarchy)
            return false;

        EnemyHealth enemyHealth =
            enemy.GetComponent<EnemyHealth>();

        if (enemyHealth == null)
            return false;

        return !enemyHealth.IsDead;
    }

    // ========================================
    // 모든 적의 사망 여부 확인
    // ========================================

    private bool AreAllEnemiesDead()
    {
        foreach (EnemyAttack enemy in enemies)
        {
            // 살아 있는 적이 한 마리라도 존재하면 false 반환
            if (IsEnemyAlive(enemy))
            {
                return false;
            }
        }

        return true;
    }

    // ========================================
    // 모든 공격 예고 말풍선 숨기기
    // ========================================

    private void HideAllIndicators()
    {
        foreach (EnemyAttack enemy in enemies)
        {
            if (enemy == null)
                continue;

            AttackIndicator indicator =
                enemy.GetComponentInChildren<AttackIndicator>(true);

            if (indicator != null)
            {
                indicator.HideOrder();
            }
        }
    }

    // ========================================
    // 남아 있는 투사체 제거
    // ========================================

    private void RemoveCurrentProjectile()
    {
        if (currentProjectile != null)
        {
            Destroy(currentProjectile);
        }

        currentProjectile = null;
    }

    // ========================================
    // 게임 오버
    // ========================================

    private void GameOver()
    {
        isGameOver = true;
        isVictory = false;

        // 남아 있는 투사체 및 말풍선 제거
        RemoveCurrentProjectile();
        HideAllIndicators();

        Debug.Log("GAME OVER");
    }

    // ========================================
    // 게임 클리어
    // ========================================

    private void GameClear()
    {
        isGameOver = true;
        isVictory = true;

        // 남아 있는 투사체 및 말풍선 제거
        RemoveCurrentProjectile();
        HideAllIndicators();

        Debug.Log("GAME CLEAR!");
    }
}