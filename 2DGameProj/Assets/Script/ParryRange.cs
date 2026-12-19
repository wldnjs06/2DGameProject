using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ParryRange : MonoBehaviour
{
    private AttackManager attackManager;

    [Header("Parry Stun Settings")]
    [SerializeField] private float stunDuration = 0.3f;

    private float stunEndTime;
    private bool stunVisualActive = false;

    private CharacterAnimation stunAnimation;
    private HitEffect playerHitEffect;

    public bool IsStunned => Time.time < stunEndTime;

    [Header("Parry Impact Settings")]
    [SerializeField] private GameObject parryImpactPrefab;

    [Min(0.01f)]
    [SerializeField] private float impactLifeTime = 0.3f;

    [Min(0.01f)]
    [SerializeField] private float impactScale = 1f;

    [Header("Shockwave Effect")]
    [SerializeField] private GameObject shockwavePrefab;

    [Header("Parry Indicator Settings")]
    [SerializeField] private float normalArcWidth = 0.05f;
    [SerializeField] private float activeArcWidth = 0.30f;
    [SerializeField] private float activeArcAngle = 120f;

    // 현재 패링 가능 여부
    private bool canParry = false;

    [Header("Parry Tolerance")]
    [SerializeField] private float radiusTolerance = 0.3f;
    [SerializeField] private float angleTolerance = 10f;

    [Header("Parry Effect Settings")]
    [SerializeField] private float widthMultiplier = 4f;
    [SerializeField] private float effectDuration = 0.2f;

    private float originalWidth;
    private Coroutine parryEffectCoroutine;

    [Header("Line Renderer")]
    [SerializeField] private LineRenderer rangeLine;
    [SerializeField] private LineRenderer directionLine;

    [Header("Collider")]
    [SerializeField] private CircleCollider2D rangeCollider;

    [Header("Parry Settings")]
    [SerializeField] private float radius = 0.8f;
    [SerializeField] private float parryAngle = 80f;
    [SerializeField] private float arcOffset = 0.04f;
    [SerializeField] private int segments = 100;

    // 현재 방어 방향 (초기 방향: 위)
    private float currentAngle = 90f;

    private PlayerController playerController;

    void Start()
    {
        playerController =
            GetComponentInParent<PlayerController>();

        // 경직 애니메이션 컴포넌트 탐색
        stunAnimation =
            GetComponentInParent<CharacterAnimation>();

        // 피격 및 경직 색상 효과 컴포넌트 탐색
        playerHitEffect =
            GetComponentInParent<HitEffect>();

        // 전체 패링 범위 표시
        DrawCircle();

        // 노란색 호의 초기 두께 설정
        directionLine.widthCurve =
            AnimationCurve.Constant(0f, 1f, 1f);

        directionLine.widthMultiplier = normalArcWidth;

        // 현재 방어 방향 표시
        DrawArc();

        // 원형 충돌체 초기 설정
        if (rangeCollider != null)
        {
            rangeCollider.radius = radius;
            rangeCollider.isTrigger = true;
        }

        // 파란색 원의 기존 두께 저장
        originalWidth = rangeLine.widthMultiplier;

        attackManager = FindFirstObjectByType<AttackManager>();
    }

    void Update()
    {
        // 플레이어 사망 시 입력 차단
        PlayerHealth playerHealth =
            GetComponentInParent<PlayerHealth>();

        if (playerHealth != null && playerHealth.IsDead)
        {
            EndStun(false);
            return;
        }

        // 경직 상태에서 입력 차단
        if (IsStunned)
        {
            return;
        }

        // 경직 시간이 끝나면 기존 상태로 복구
        if (stunVisualActive)
        {
            EndStun();
        }

        UpdateDirection();

        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            // 플레이어 공격 애니메이션 실행
            CharacterAnimation characterAnimation =
                GetComponentInParent<CharacterAnimation>();

            if (characterAnimation != null)
            {
                characterAnimation.PlayAttack();
            }

            // 패링 판정
            TryParry();
        }

        // 게임 시작 전 입력 차단
        if (attackManager != null &&
            !attackManager.HasGameStarted)
        {
            return;
        }
    }

    void LateUpdate()
    {
        // 투사체 이동이 반영된 이후 패링 가능 여부 확인
        Physics2D.SyncTransforms();

        // 플레이어 중심점 가져오기
        Vector2 center = GetParryCenter();

        // 패링 가능 여부 및 알림 효과 갱신
        UpdateParryIndicator(center);

        // 변경된 길이와 방향에 따라 노란색 호 갱신
        DrawArc();
    }

    // 플레이어 중심점 반환
    private Vector2 GetParryCenter()
    {
        if (playerController != null)
        {
            Transform centerPoint =
                playerController.GetCenterPoint();

            if (centerPoint != null)
            {
                return centerPoint.position;
            }
        }

        return transform.position;
    }

    // WASD 입력에 따른 방어 방향 전환
    void UpdateDirection()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.wKey.wasPressedThisFrame)
        {
            currentAngle = 90f;
        }
        else if (keyboard.aKey.wasPressedThisFrame)
        {
            currentAngle = 180f;
        }
        else if (keyboard.sKey.wasPressedThisFrame)
        {
            currentAngle = 270f;
        }
        else if (keyboard.dKey.wasPressedThisFrame)
        {
            currentAngle = 0f;
        }
    }

    // 투사체의 패링 가능 여부 판정
    private bool IsParryable(Fireball fireball, Vector2 center)
    {
        // 투사체가 아니거나 이미 반사된 경우 제외
        if (fireball == null || fireball.IsReflected)
            return false;

        // 실제 패링 가능 각도
        float detectionAngle =
            parryAngle / 2f + angleTolerance;

        // 플레이어에서 투사체로 향하는 방향 벡터
        Vector2 direction =
            (Vector2)fireball.transform.position - center;

        // 투사체가 위치한 각도 계산
        float projectileAngle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        // 현재 방어 방향과 투사체 사이의 각도 차이
        float angleDifference = Mathf.Abs(
            Mathf.DeltaAngle(
                currentAngle,
                projectileAngle
            )
        );

        // 실제 패링 가능 각도 안에 있는지 확인
        return angleDifference <= detectionAngle;
    }

    // 패링 가능한 투사체 존재 여부 확인
    private bool HasParryableProjectile(Vector2 center)
    {
        // 실제 패링 판정 반지름
        float detectionRadius =
            radius + radiusTolerance;

        // 패링 범위 내의 Collider 탐색
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            center,
            detectionRadius
        );

        foreach (Collider2D hit in hits)
        {
            Fireball fireball =
                hit.GetComponentInParent<Fireball>();

            if (IsParryable(fireball, center))
            {
                return true;
            }
        }

        return false;
    }

    // 투사체 패링 처리
    void TryParry()
    {
        bool success = false;

        float detectionRadius =
            radius + radiusTolerance;

        Vector2 center = GetParryCenter();

        // Transform 변경 사항을 물리 시스템에 반영
        Physics2D.SyncTransforms();

        // 패링 범위 내의 Collider 탐색
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            center,
            detectionRadius
        );

        foreach (Collider2D hit in hits)
        {
            Fireball fireball =
                hit.GetComponentInParent<Fireball>();

            // 패링 가능 여부 확인
            if (!IsParryable(fireball, center))
                continue;

            // 패링이 발생한 위치 저장
            Vector3 impactPosition =
                fireball.transform.position;

            // 투사체 패링
            fireball.Reflect();

            // 충돌 이펙트 생성
            SpawnParryImpact(impactPosition);

            // 충격파 이펙트 생성
            if (shockwavePrefab != null)
            {
                Instantiate(
                    shockwavePrefab,
                    impactPosition,
                    Quaternion.identity
                );
            }

            // 기존 파란색 링 강조 효과
            if (fireball.IsReflected)
            {
                PlayParryEffect();
            }

            success = true;
        }

        // 패링 결과 처리
        if (success)
        {
            Debug.Log("패링 성공!");
        }
        else
        {
            // 패링 실패 시 경직 시작
            StartStun();

            // 패링 실패 효과음 재생
            SoundManager.Instance?.PlayParryFail();

            Debug.Log("패링 실패! 경직 발생");
        }
    }

    // 경직 시작
    private void StartStun()
    {
        stunEndTime = Time.time + stunDuration;

        // 패링 가능 표시 비활성화
        canParry = false;

        if (stunDuration <= 0f)
            return;

        stunVisualActive = true;

        // 경직 애니메이션 실행
        if (stunAnimation != null)
        {
            stunAnimation.PlayStun(stunDuration);
        }

        // 회색 경직 효과 적용
        if (playerHitEffect != null)
        {
            playerHitEffect.SetStunned(true);
        }
    }

    // 경직 종료
    private void EndStun(bool playIdle = true)
    {
        if (!stunVisualActive)
            return;

        stunVisualActive = false;

        // 애니메이션 복구
        if (stunAnimation != null)
        {
            stunAnimation.EndStun(playIdle);
        }

        // 기존 캐릭터 색상 복구
        if (playerHitEffect != null)
        {
            playerHitEffect.SetStunned(false);
        }
    }

    // 전체 패링 범위를 표시하는 파란색 원
    void DrawCircle()
    {
        rangeLine.useWorldSpace = false;
        rangeLine.loop = true;
        rangeLine.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            // 원을 구성하는 현재 점의 각도
            float angle = 360f * i / segments;

            float rad = angle * Mathf.Deg2Rad;

            // 원 위의 좌표 계산
            float x = Mathf.Cos(rad) * radius;
            float y = Mathf.Sin(rad) * radius;

            rangeLine.SetPosition(
                i,
                new Vector3(x, y, 0)
            );
        }
    }

    // 현재 방어 방향을 표시하는 노란색 호
    void DrawArc()
    {
        directionLine.useWorldSpace = false;
        directionLine.loop = false;
        directionLine.positionCount = segments + 1;

        // 패링 가능 여부에 따라 호의 각도 변경
        float displayAngle = canParry
            ? activeArcAngle
            : parryAngle;

        // 현재 방어 방향을 기준으로 시작 각도 계산
        float startAngle =
            currentAngle - displayAngle / 2f;

        // 파란색 원과 노란색 호의 반지름 차이
        float arcRadius = radius + arcOffset;

        for (int i = 0; i <= segments; i++)
        {
            // 변경된 호의 길이에 따라 각도 계산
            float angle =
                startAngle + displayAngle * i / segments;

            float rad = angle * Mathf.Deg2Rad;

            // 호 위의 좌표 계산
            float x = Mathf.Cos(rad) * arcRadius;
            float y = Mathf.Sin(rad) * arcRadius;

            directionLine.SetPosition(
                i,
                new Vector3(x, y, 0)
            );
        }
    }

    // 패링 가능 여부에 따른 노란색 호 변경
    private void UpdateParryIndicator(Vector2 center)
    {
        PlayerHealth playerHealth =
            GetComponentInParent<PlayerHealth>();

        // 현재 패링 가능 여부 확인
        bool newCanParry =
            (playerHealth == null || !playerHealth.IsDead)
            && !IsStunned
            && HasParryableProjectile(center);

        // 패링 불가능에서 가능 상태로 전환되는 순간
        if (newCanParry && !canParry)
        {
            // 노란색 범위가 커지는 순간 효과음 재생
            SoundManager.Instance?.PlayParryReady();
        }

        // 현재 패링 가능 상태 갱신
        canParry = newCanParry;

        // 패링 가능하면 두께 증가
        float width = canParry
            ? activeArcWidth
            : normalArcWidth;

        directionLine.widthMultiplier = width;
    }

    // 패링 관련 정보 반환
    public float GetCurrentAngle()
    {
        return currentAngle;
    }

    public float GetParryAngle()
    {
        return parryAngle;
    }

    public float GetRadius()
    {
        return radius;
    }

    // 패링 성공 효과
    public void PlayParryEffect()
    {
        // 이전 패링 효과가 실행 중이라면 중단
        if (parryEffectCoroutine != null)
        {
            StopCoroutine(parryEffectCoroutine);
        }

        parryEffectCoroutine =
            StartCoroutine(ParryEffect());
    }

    private IEnumerator ParryEffect()
    {
        float elapsed = 0f;

        // 패링 성공 순간의 최대 두께
        float maxWidth =
            originalWidth * widthMultiplier;

        // 파란색 원의 두께 즉시 증가
        rangeLine.widthMultiplier = maxWidth;

        // 점차 원래 두께로 복구
        while (elapsed < effectDuration)
        {
            float t = elapsed / effectDuration;

            rangeLine.widthMultiplier = Mathf.SmoothStep(
                maxWidth,
                originalWidth,
                t
            );

            elapsed += Time.unscaledDeltaTime;

            yield return null;
        }

        // 원래 두께로 복구
        rangeLine.widthMultiplier = originalWidth;

        parryEffectCoroutine = null;
    }

    // 패링 충돌 이펙트 생성
    private void SpawnParryImpact(Vector3 position)
    {
        if (parryImpactPrefab == null)
            return;

        // 투사체가 패링된 위치에 이펙트 생성
        GameObject impact = Instantiate(
            parryImpactPrefab,
            position,
            Quaternion.identity
        );

        // 이펙트 크기 조절
        impact.transform.localScale *= impactScale;

        // 일정 시간 이후 이펙트 제거
        Destroy(impact, impactLifeTime);
    }

    // 오브젝트 비활성화 시 경직 상태 정리
    private void OnDisable()
    {
        EndStun(false);
        stunEndTime = 0f;
    }
}