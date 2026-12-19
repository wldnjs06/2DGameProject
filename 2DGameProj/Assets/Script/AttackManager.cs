using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class AttackManager : MonoBehaviour
{
    [Header("Game Start UI")]
    [SerializeField] private GameObject startPanel;
    [SerializeField] private GameObject gameStatusPanel;

    private bool hasGameStarted = false;
    private bool isInitialized = false;

    public bool HasGameStarted => hasGameStarted;

    [Header("Round Settings")]
    [SerializeField] private int maxRound = 5;
    [SerializeField] private float roundStartDelay = 2f;
    [SerializeField] private float roundClearDelay = 2f;

    [Min(0f)]
    [SerializeField] private float roundClearSoundDelay = 0.5f;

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

    // 현재 발사된 모든 투사체 관리
    private List<GameObject> activeProjectiles =
        new List<GameObject>();

    // 공격 유형 순환 인덱스
    private int attackTypeIndex = 0;

    // ========================================
    // 게임 상태 반환
    // ========================================

    public int CurrentRound => currentRound;
    public int CurrentPhase => currentPhase;

    public bool IsGameOver => isGameOver;
    public bool IsVictory => isVictory;

    public int MaxRound => maxRound;

    public int TotalEnemies =>
        enemies != null ? enemies.Length : 0;

    // 살아 있는 적의 수 반환
    public int GetRemainingEnemyCount()
    {
        int count = 0;

        if (enemies == null)
            return count;

        foreach (EnemyAttack enemy in enemies)
        {
            if (IsEnemyAlive(enemy))
            {
                count++;
            }
        }

        return count;
    }

    // ========================================
    // 공격 계획 저장 클래스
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

    // ========================================
    // 게임 초기화
    // ========================================

    private void Start()
    {
        // 게임 시작 화면 표시
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }

        // 게임 상태 UI 숨기기
        if (gameStatusPanel != null)
        {
            gameStatusPanel.SetActive(false);
        }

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
                Debug.LogError(
                    "Enemy 또는 EnemyHealth 연결 오류"
                );

                return;
            }
        }

        // 모든 공격 예고 말풍선 숨기기
        HideAllIndicators();

        // 초기화 완료
        isInitialized = true;

        // 시작 버튼을 누르기 전까지 GameLoop 실행하지 않음
    }

    // ========================================
    // 게임 시작 버튼
    // ========================================

    public void StartGame()
    {
        // 초기화 오류 및 중복 시작 방지
        if (!isInitialized ||
            hasGameStarted ||
            isGameOver)
        {
            return;
        }

        hasGameStarted = true;

        // 시작 화면 숨기기
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }

        // 게임 상태 UI 표시
        if (gameStatusPanel != null)
        {
            gameStatusPanel.SetActive(true);
        }

        // 전체 게임 진행 시작
        StartCoroutine(GameLoop());

        Debug.Log("GAME START");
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
            while (!playerHealth.IsDead &&
                   !AreAllEnemiesDead())
            {
                Debug.Log(
                    "ROUND " + currentRound +
                    " / PHASE " + currentPhase
                );

                // 살아 있는 적의 공격 순서 결정
                List<EnemyAttack> attackOrder =
                    CreateAttackOrder();

                // 공격 순서 및 공격 유형 미리 결정
                List<PlannedAttack> attackPlan =
                    CreateAttackPlan(attackOrder);

                // 말풍선을 이용한 공격 예고
                yield return PreviewAttackOrder(attackPlan);

                // 일정 간격으로 공격 실행
                yield return ExecuteAttackOrder(attackPlan);

                // 라운드 종료 조건 확인
                if (playerHealth.IsDead ||
                    AreAllEnemiesDead())
                {
                    break;
                }

                // 다음 페이즈로 전환
                currentPhase++;

                // 다음 페이즈까지 대기
                yield return new WaitForSeconds(cycleInterval);
            }

            // 플레이어 사망 시 게임 오버
            if (playerHealth.IsDead)
            {
                GameOver();
                yield break;
            }

            // 모든 적을 처치한 경우 라운드 클리어
            Debug.Log("ROUND " + currentRound + " CLEAR");

            // 마지막 라운드가 아닌 경우
            if (currentRound < maxRound)
            {
                // 전체 라운드 전환 대기 시간
                float totalDelay = Mathf.Max(
                    0f, roundClearDelay
                );

                // 효과음 지연 시간 제한
                float soundDelay = Mathf.Clamp(
                    roundClearSoundDelay,
                    0f,
                    totalDelay
                );

                // 라운드 클리어 효과음 재생 전 대기
                if (soundDelay > 0f)
                {
                    yield return new WaitForSeconds(
                        soundDelay
                    );
                }

                // 라운드 클리어 효과음 재생
                SoundManager.Instance?.PlayRoundClear();

                // 남은 라운드 전환 대기 시간 계산
                float remainingDelay =
                    totalDelay - soundDelay;

                if (remainingDelay > 0f)
                {
                    yield return new WaitForSeconds(
                        remainingDelay
                    );
                }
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
        // 남아 있는 모든 투사체 제거
        RemoveAllProjectiles();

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

        // Fisher-Yates Shuffle
        // 공격 순서 무작위 결정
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
            if (!IsEnemyAlive(enemy))
                continue;

            // 라운드 및 페이즈에 맞는 공격 유형 선택
            AttackType type = SelectAttackType();

            // 공격 유형에 맞는 프리팹 가져오기
            GameObject prefab = GetProjectilePrefab(type);

            // 공격 계획 저장
            attackPlan.Add(
                new PlannedAttack(enemy, type, prefab)
            );
        }

        return attackPlan;
    }

    // ========================================
    // 공격 순서 및 유형 예고
    // ========================================

    private IEnumerator PreviewAttackOrder(
        List<PlannedAttack> attackPlan)
    {
        // 기존 말풍선 숨기기
        HideAllIndicators();

        foreach (PlannedAttack attack in attackPlan)
        {
            // 플레이어 사망 여부 확인
            if (playerHealth.IsDead)
                break;

            // 사망한 적은 공격 예고에서 제외
            if (!IsEnemyAlive(attack.enemy))
                continue;

            AttackIndicator indicator =
                attack.enemy
                    .GetComponentInChildren<AttackIndicator>(true);

            // 실제 발사할 공격 프리팹의 이미지 표시
            if (indicator != null)
            {
                indicator.ShowAttack(
                    attack.projectilePrefab
                );

                // 말풍선 등장 효과음 재생
                SoundManager.Instance?.PlayAttackPreview();
            }

            // 다음 말풍선 표시까지 대기
            yield return new WaitForSeconds(previewInterval);
        }

        // 모든 공격 예고 후 대기
        yield return new WaitForSeconds(previewEndDelay);

        // 공격 시작 전 모든 말풍선 숨기기
        HideAllIndicators();
    }

    // ========================================
    // 일정 간격으로 공격 실행
    // ========================================

    private IEnumerator ExecuteAttackOrder(
        List<PlannedAttack> attackPlan)
    {
        for (int i = 0; i < attackPlan.Count; i++)
        {
            PlannedAttack attack = attackPlan[i];

            // 게임 또는 라운드 종료 조건 확인
            if (playerHealth.IsDead ||
                AreAllEnemiesDead())
            {
                RemoveAllProjectiles();
                yield break;
            }

            // 사망한 적은 공격하지 않음
            if (!IsEnemyAlive(attack.enemy))
                continue;

            // 공격 프리팹 연결 확인
            if (attack.projectilePrefab == null)
            {
                Debug.LogWarning("공격 프리팹 연결 오류");
                continue;
            }

            // 미리 결정한 공격 발사
            GameObject projectile =
                attack.enemy.Fire(attack.projectilePrefab);

            // 생성된 투사체를 리스트에 저장
            if (projectile != null)
            {
                activeProjectiles.Add(projectile);
            }
            else
            {
                continue;
            }

            Debug.Log(
                "ROUND " + currentRound +
                " / PHASE " + currentPhase +
                " / " + attack.enemy.name +
                " / " + attack.attackType
            );

            // 마지막 공격이 아니라면 일정 시간 대기
            if (i < attackPlan.Count - 1)
            {
                float nextAttackTime =
                    Time.time + Mathf.Max(0f, attackInterval);

                // 이전 투사체 상태와 관계없이
                // 지정된 시간만 대기
                while (Time.time < nextAttackTime)
                {
                    if (playerHealth.IsDead ||
                        AreAllEnemiesDead())
                    {
                        RemoveAllProjectiles();
                        yield break;
                    }

                    yield return null;
                }
            }
        }

        // 모든 공격 발사 이후
        // 남아 있는 투사체가 처리될 때까지 대기
        while (HasActiveProjectiles())
        {
            if (playerHealth.IsDead ||
                AreAllEnemiesDead())
            {
                RemoveAllProjectiles();
                yield break;
            }

            yield return null;
        }

        // 투사체 목록 정리
        RemoveAllProjectiles();
    }

    // ========================================
    // 라운드 및 페이즈별 공격 유형 선택
    // ========================================

    private AttackType SelectAttackType()
    {
        // 첫 번째 페이즈에서는
        // 새로 추가된 공격만 사용
        if (currentPhase == 1)
        {
            switch (currentRound)
            {
                case 1:
                    return AttackType.Normal;

                case 2:
                    return AttackType.Fast;

                case 3:
                    return AttackType.Enhanced;

                case 4:
                    return AttackType.Change;
            }
        }

        // 현재 라운드에서 사용 가능한 공격 유형
        AttackType[] availableTypes;

        switch (currentRound)
        {
            case 1:

                availableTypes = new AttackType[]
                {
                    AttackType.Normal
                };

                break;

            case 2:

                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast
                };

                break;

            case 3:

                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast,
                    AttackType.Enhanced
                };

                break;

            case 4:

                availableTypes = new AttackType[]
                {
                    AttackType.Normal,
                    AttackType.Fast,
                    AttackType.Enhanced,
                    AttackType.Change
                };

                break;

            default:

                // 5라운드부터 모든 공격 유형을
                // 첫 페이즈부터 무작위로 사용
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

        // 1~4라운드에서는 공격 유형 순환
        AttackType selectedType =
            availableTypes[
                attackTypeIndex % availableTypes.Length
            ];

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
        return GetRemainingEnemyCount() == 0;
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
    // 남아 있는 활성 투사체 확인
    // ========================================

    private bool HasActiveProjectiles()
    {
        foreach (GameObject projectile in activeProjectiles)
        {
            if (projectile != null &&
                projectile.activeInHierarchy)
            {
                return true;
            }
        }

        return false;
    }

    // ========================================
    // 남아 있는 모든 투사체 제거
    // ========================================

    private void RemoveAllProjectiles()
    {
        foreach (GameObject projectile in activeProjectiles)
        {
            if (projectile != null)
            {
                Destroy(projectile);
            }
        }

        activeProjectiles.Clear();
    }

    // ========================================
    // 게임 오버
    // ========================================

    private void GameOver()
    {
        // 중복 실행 방지
        if (isGameOver)
            return;

        isGameOver = true;
        isVictory = false;

        // 남아 있는 투사체 및 말풍선 제거
        RemoveAllProjectiles();
        HideAllIndicators();

        // 게임 오버 효과음 재생
        SoundManager.Instance?.PlayGameOver();

        Debug.Log("GAME OVER");
    }

    // ========================================
    // 게임 클리어
    // ========================================

    private void GameClear()
    {
        // 중복 실행 방지
        if (isGameOver)
            return;

        isGameOver = true;
        isVictory = true;

        // 남아 있는 투사체 및 말풍선 제거
        RemoveAllProjectiles();
        HideAllIndicators();

        // 게임 클리어 효과음 재생
        SoundManager.Instance?.PlayGameClear();

        Debug.Log("GAME CLEAR!");
    }
}