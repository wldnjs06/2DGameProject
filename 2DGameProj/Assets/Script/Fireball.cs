using UnityEngine;

public class Fireball : MonoBehaviour
{
    [Header("Attack Type Settings")]
    [SerializeField] private AttackType attackType = AttackType.Normal;
    [SerializeField] private float doubleParryTime = 0.5f;

    [Header("Visual Settings")]
    [SerializeField] private Transform fireballSprite;
    [SerializeField] private float rotationOffset = 60f;

    [Header("Projectile Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 5f;
    [SerializeField] private float reflectMultiplier = 1.5f;
    [SerializeField] private int damage = 1;

    [Header("Reflect Color Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float reflectBrightness = 0.45f;

    // 투사체 이미지 및 색상
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    // 투사체 이동 관련
    private Vector2 direction;
    private float currentSpeed;

    // 발사자와 플레이어의 중심점
    private Transform ownerCenterPoint;
    private Transform targetCenterPoint;

    // 위치 변경 공격 관련
    private float changeDistance;
    private float traveledDistance;
    private bool hasChanged = false;

    // 강화 공격 관련
    private bool waitingSecondParry = false;
    private float secondParryDeadline;
    private int lastParryFrame = -1;

    // 피격 여부
    private bool hasHit = false;

    // 반사 여부
    public bool IsReflected { get; private set; }

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }

        currentSpeed = speed;
    }

    void Start()
    {
        // 생존 시간이 지나면 투사체 제거
        Destroy(gameObject, lifeTime);
    }

    // ========================================
    // 투사체 초기화
    // ========================================

    public void Initialize(
        Vector2 newDirection,
        Transform owner,
        Transform target)
    {
        direction = newDirection.normalized;

        ownerCenterPoint = owner;
        targetCenterPoint = target;

        // 프리팹에 설정된 속도 사용
        currentSpeed = speed;

        IsReflected = false;
        hasHit = false;

        // 위치 변경 공격 상태 초기화
        changeDistance = 0f;
        traveledDistance = 0f;
        hasChanged = false;

        // 강화 공격 상태 초기화
        waitingSecondParry = false;
        secondParryDeadline = 0f;
        lastParryFrame = -1;

        SetAttackColor(originalColor);

        // 위치 변경 공격의 순간 이동 지점 계산
        if (attackType == AttackType.Change
            && targetCenterPoint != null)
        {
            changeDistance = Vector2.Distance(
                transform.position,
                targetCenterPoint.position
            ) * 0.5f;
        }

        UpdateRotation();
    }

    void Update()
    {
        if (hasHit)
            return;

        MoveProjectile();
    }

    // ========================================
    // 투사체 이동
    // ========================================

    private void MoveProjectile()
    {
        // 강화 공격의 두 번째 패링 입력 대기
        if (waitingSecondParry)
        {
            // 제한 시간 내에는 투사체 정지
            if (Time.time <= secondParryDeadline)
                return;

            // 제한 시간이 지나면 다시 이동
            waitingSecondParry = false;
        }

        float moveDistance = currentSpeed * Time.deltaTime;

        // 위치 변경 공격의 순간 이동 처리
        if (attackType == AttackType.Change
            && !hasChanged
            && !IsReflected
            && targetCenterPoint != null)
        {
            float remainingDistance =
                changeDistance - traveledDistance;

            // 전체 이동 거리의 중간 지점 도달
            if (moveDistance >= remainingDistance)
            {
                transform.position +=
                    (Vector3)(direction * remainingDistance);

                moveDistance -= remainingDistance;

                traveledDistance = changeDistance;

                // 시계 방향 90도 순간 이동
                ChangeAttackPosition();
            }
            else
            {
                traveledDistance += moveDistance;
            }
        }

        // 투사체 이동
        transform.position +=
            (Vector3)(direction * moveDistance);
    }

    // ========================================
    // 위치 변경 공격
    // ========================================

    private void ChangeAttackPosition()
    {
        if (targetCenterPoint == null)
            return;

        Vector2 playerPosition = targetCenterPoint.position;

        // 플레이어를 기준으로 한 투사체의 상대 위치
        Vector2 offset =
            (Vector2)transform.position - playerPosition;

        // 시계 방향 90도 회전
        Vector2 rotatedOffset = new Vector2(
            offset.y,
            -offset.x
        );

        Vector2 newPosition =
            playerPosition + rotatedOffset;

        // 투사체 순간 이동
        transform.position = new Vector3(
            newPosition.x,
            newPosition.y,
            transform.position.z
        );

        // 변경된 위치에서 플레이어를 향하도록 설정
        direction =
            (playerPosition - newPosition).normalized;

        // 중복 위치 변경 방지
        hasChanged = true;

        UpdateRotation();
    }

    // ========================================
    // 패링한 방향에 위치한 적 탐색
    // ========================================

    private Transform FindEnemyInReflectDirection(
        Vector2 reflectDirection)
    {
        if (targetCenterPoint == null)
            return null;

        // 현재 활성화된 적 탐색
        EnemyAttack[] enemies =
            FindObjectsByType<EnemyAttack>(
                FindObjectsSortMode.None
            );

        Vector2 playerPosition =
            targetCenterPoint.position;

        Transform bestTarget = null;

        float bestAngle = float.PositiveInfinity;
        float bestDistance = float.PositiveInfinity;

        foreach (EnemyAttack enemy in enemies)
        {
            if (!enemy.isActiveAndEnabled)
                continue;

            Transform enemyCenter =
                enemy.GetCenterPoint();

            if (enemyCenter == null)
                continue;

            // 플레이어에서 적을 향하는 방향
            Vector2 offset =
                (Vector2)enemyCenter.position -
                playerPosition;

            if (offset.sqrMagnitude <= 0.0001f)
                continue;

            Vector2 enemyDirection = offset.normalized;

            // 반사 방향과 적의 위치 방향 사이의 각도
            float angle = Vector2.Angle(
                reflectDirection,
                enemyDirection
            );

            float distance = offset.magnitude;

            // 반사 방향 기준 45도 범위 밖의 적은 제외
            if (angle >= 45f)
                continue;

            // 반사 방향과 가장 가까운 적 선택
            if (angle < bestAngle ||
                (Mathf.Approximately(angle, bestAngle)
                && distance < bestDistance))
            {
                bestAngle = angle;
                bestDistance = distance;
                bestTarget = enemyCenter;
            }
        }

        return bestTarget;
    }

    // ========================================
    // 강화 공격의 연속 패링 처리
    // ========================================

    private void TryEnhancedParry()
    {
        // 동일한 프레임에서 중복 패링 방지
        if (lastParryFrame == Time.frameCount)
            return;

        lastParryFrame = Time.frameCount;

        // 두 번째 패링 성공
        if (waitingSecondParry
            && Time.time <= secondParryDeadline)
        {
            waitingSecondParry = false;

            // 투사체를 소멸시키지 않고 반사
            ReflectProjectile();

            Debug.Log("강화 공격 반사 성공!");

            return;
        }

        // 첫 번째 패링 성공
        waitingSecondParry = true;

        // 두 번째 패링 입력 제한 시간 설정
        secondParryDeadline =
            Time.time + doubleParryTime;

        Debug.Log("강화 공격 첫 번째 패링 성공!");
    }

    // ========================================
    // 패링 요청 처리
    // ========================================

    public void Reflect()
    {
        // 이미 반사된 투사체 제외
        if (IsReflected)
            return;

        // 이미 피격된 투사체 제외
        if (hasHit)
            return;

        // 강화 공격은 두 번 패링해야 반사
        if (attackType == AttackType.Enhanced)
        {
            TryEnhancedParry();
            return;
        }

        // 나머지 공격은 즉시 반사
        ReflectProjectile();
    }

    // ========================================
    // 실제 투사체 반사 처리
    // ========================================

    private void ReflectProjectile()
    {
        IsReflected = true;
        // 패링 성공 효과음 재생
        SoundManager.Instance?.PlayParry();
        waitingSecondParry = false;

        // 기본 반사 방향은 기존 이동 방향의 반대
        Vector2 reflectDirection = -direction;

        Transform reflectTarget = ownerCenterPoint;

        // 위치 변경 공격의 반사 대상 변경
        if (attackType == AttackType.Change)
        {
            if (targetCenterPoint != null)
            {
                // 플레이어에서 현재 투사체로 향하는 방향
                Vector2 offset =
                    (Vector2)transform.position -
                    (Vector2)targetCenterPoint.position;

                if (offset.sqrMagnitude > 0.0001f)
                {
                    reflectDirection = offset.normalized;
                }
            }

            // 현재 패링한 방향에 위치한 적 탐색
            reflectTarget =
                FindEnemyInReflectDirection(
                    reflectDirection
                );
        }

        // 반사 대상이 존재하는 경우
        if (reflectTarget != null)
        {
            direction = (
                (Vector2)reflectTarget.position -
                (Vector2)transform.position
            ).normalized;
        }
        else
        {
            // 해당 방향에 적이 없다면 바깥쪽으로 반사
            direction = reflectDirection;
        }

        // 반사 후 이동 속도 증가
        currentSpeed *= reflectMultiplier;

        // 반사 후 명도 감소
        ChangeReflectColor();

        // 변경된 방향에 맞게 이미지 회전
        UpdateRotation();
    }

    // ========================================
    // 충돌 감지 및 피격 판정
    // ========================================

    void OnTriggerEnter2D(Collider2D other)
    {
        // 중복 피격 방지
        if (hasHit)
            return;

        // 반사되지 않은 투사체
        if (!IsReflected)
        {
            PlayerController playerController =
                other.GetComponentInParent<PlayerController>();

            if (playerController == null)
                return;

            Transform targetPoint =
                playerController.GetCenterPoint();

            // 플레이어의 CenterPoint에서만 피격 판정
            if (other.transform != targetPoint)
                return;

            PlayerHealth player =
                other.GetComponentInParent<PlayerHealth>();

            if (player != null)
            {
                hasHit = true;

                player.TakeDamage(damage);

                Destroy(gameObject);
            }
        }

        // 반사된 투사체
        else
        {
            EnemyAttack enemyAttack =
                other.GetComponentInParent<EnemyAttack>();

            if (enemyAttack == null)
                return;

            Transform targetPoint =
                enemyAttack.GetCenterPoint();

            // 적의 CenterPoint에서만 피격 판정
            if (other.transform != targetPoint)
                return;

            EnemyHealth enemy =
                other.GetComponentInParent<EnemyHealth>();

            if (enemy != null)
            {
                hasHit = true;

                // 반사된 공격으로 적에게 데미지 적용
                enemy.TakeDamage(damage);

                Destroy(gameObject);
            }
        }
    }

    // ========================================
    // 투사체 이미지 및 색상 변경
    // ========================================

    private void UpdateRotation()
    {
        if (fireballSprite == null)
            return;

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        fireballSprite.rotation = Quaternion.Euler(
            0,
            0,
            angle + rotationOffset
        );
    }

    private void SetAttackColor(Color color)
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.color = color;
    }

    // 반사 후 투사체 명도 감소
    private void ChangeReflectColor()
    {
        if (spriteRenderer == null)
            return;

        Color currentColor = spriteRenderer.color;

        spriteRenderer.color = new Color(
            currentColor.r * reflectBrightness,
            currentColor.g * reflectBrightness,
            currentColor.b * reflectBrightness,
            currentColor.a
        );
    }
}