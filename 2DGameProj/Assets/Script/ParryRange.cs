using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class ParryRange : MonoBehaviour
{
    [Header("Parry Tolerance")]
    [SerializeField] private float radiusTolerance = 0.3f; // 반지름 판정 허용 범위
    [SerializeField] private float angleTolerance = 10f; // 각도 판정 허용 범위

    [Header("Parry Effect Settings")]
    [SerializeField] private float widthMultiplier = 3f;
    [SerializeField] private float effectDuration = 0.2f;

    private float originalWidth;
    private Coroutine parryEffectCoroutine;

    [Header("Line Renderer")]
    [SerializeField] private LineRenderer rangeLine; // 전체 패링 범위를 표시하는 파란색 원
    [SerializeField] private LineRenderer directionLine; // 현재 방어 방향을 표시하는 노란색 호

    [Header("Collider")]
    [SerializeField] private CircleCollider2D rangeCollider; // 원형 충돌 영역

    [Header("Parry Settings")]
    [SerializeField] private float radius = 0.8f; // 기본 패링 범위의 반지름
    [SerializeField] private float parryAngle = 80f; // 기본 패링 가능 각도
    [SerializeField] private float arcOffset = 0.04f; // 원과 호 사이의 반지름 차이
    [SerializeField] private int segments = 100; // 원과 호를 구성하는 선분의 개수

    private float currentAngle = 90f; // 현재 방어 방향 (초기 방향: 위)

    void Start()
    {
        DrawCircle(); // 전체 패링 범위 표시
        DrawArc(); // 현재 방어 방향 표시

        // 원형 충돌체가 존재하는 경우 초기 설정
        // Inspector에서 CircleCollider2D 컴포넌트가 정상적으로 연결되었는지 확인
        if (rangeCollider != null)
        {
            rangeCollider.radius = radius;

            // 물리적 충돌 반응 없이 충돌 감지가 가능하도록 설정
            rangeCollider.isTrigger = true;
        }

        originalWidth = rangeLine.widthMultiplier;
    }

    void Update()
    {
        UpdateDirection();

        // 현재 사용 중인 키보드 장치 가져오기
        Keyboard keyboard = Keyboard.current;

        // 키보드 장치가 존재하지 않으면 메서드 종료
        if (keyboard == null) return;

        // Space 키가 눌린 프레임에 패링 시도
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            TryParry();
        }
    }

    // WASD 키 입력에 따른 방어 방향 전환
    void UpdateDirection()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null) return;

        // X축의 양의 방향을 기준으로 방어 각도 설정
        if (keyboard.wKey.wasPressedThisFrame)
            currentAngle = 90f; // 위쪽
        else if (keyboard.aKey.wasPressedThisFrame)
            currentAngle = 180f; // 왼쪽
        else if (keyboard.sKey.wasPressedThisFrame)
            currentAngle = 270f; // 아래쪽
        else if (keyboard.dKey.wasPressedThisFrame)
            currentAngle = 0f; // 오른쪽
        else
            return; // 방향 입력이 없으면 기존 방향 유지

        // 변경된 방어 방향에 맞게 노란색 호 갱신
        DrawArc();
    }

    // 투사체의 위치와 각도를 이용한 패링 판정
    void TryParry()
    {
        bool success = false; // 패링 성공 여부

        // 허용 범위를 더하여 실제 패링 판정 범위 확장
        float detectionRadius = radius + radiusTolerance;
        float detectionAngle = parryAngle / 2f + angleTolerance;

        // Transform의 변경 사항을 2D 물리 시스템에 반영
        Physics2D.SyncTransforms();

        // 플레이어 중심의 원형 판정 범위와 겹치는 충돌체 탐색
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position, detectionRadius
        );

        // 탐색된 모든 충돌체에 대해 패링 가능 여부 확인
        foreach (Collider2D hit in hits)
        {
            // 충돌체가 속한 객체 또는 부모 객체에서
            // Fireball 컴포넌트 탐색
            Fireball fireball =
                hit.GetComponentInParent<Fireball>();

            // 투사체가 아닌 객체는 검사 대상에서 제외
            if (fireball == null) continue;

            // 이미 반사된 투사체는 검사 대상에서 제외
            if (fireball.IsReflected) continue;

            // 플레이어 중심에서 투사체로 향하는 방향 벡터 계산
            Vector2 direction =
                fireball.transform.position - transform.position;

            // 방향 벡터와 X축 사이의 각도를 계산하고
            // 라디안 단위에서 degree 단위로 변환
            float targetAngle =
                Mathf.Atan2(direction.y, direction.x)
                * Mathf.Rad2Deg;

            // 현재 방어 방향과 투사체 방향 사이의 최소 각도 차이를 구한 후 절댓값으로 변환
            float angleDifference = Mathf.Abs( Mathf.DeltaAngle(currentAngle, targetAngle)
            );

            // 투사체가 확장된 방어 각도 범위 안에 있으면 반사
            if (angleDifference <= detectionAngle)
            {
                if (!fireball.IsReflected) // 투사체 반사 실행
                {
                    fireball.Reflect();

                    if (fireball.IsReflected)
                    {
                        PlayParryEffect();
                    }
                } 
                success = true; // 패링 성공 상태로 변경
            }
        }

        // 패링 성공 여부를 Console에 출력
        if (success)
            Debug.Log("패링 성공!");
        else
            Debug.Log("패링 실패!");
    }

    // 전체 패링 범위를 나타내는 파란색 원 생성
    void DrawCircle()
    {
        // 월드 좌표가 아닌 객체의 로컬 좌표 사용
        rangeLine.useWorldSpace = false;

        // 마지막 점과 첫 번째 점을 연결하여 닫힌 원 생성
        rangeLine.loop = true;

        // 원을 구성하는 점의 개수 설정
        rangeLine.positionCount = segments;

        // 360도를 일정한 간격으로 나누어 원의 좌표 계산
        for (int i = 0; i < segments; i++)
        {
            // 현재 점의 각도 계산
            float angle = 360f * i / segments;

            // degree 단위에서 라디안 단위로 변환
            float rad = angle * Mathf.Deg2Rad;

            // 삼각함수를 이용하여 원 위의 x, y 좌표 계산
            float x = Mathf.Cos(rad) * radius;
            float y = Mathf.Sin(rad) * radius;

            // 계산된 좌표를 LineRenderer의 i번째 점에 설정
            rangeLine.SetPosition(
                i, new Vector3(x, y, 0)
            );
        }
    }

    // 현재 방어 방향을 나타내는 노란색 호 생성
    void DrawArc()
    {
        // 객체의 로컬 좌표 사용
        directionLine.useWorldSpace = false;

        // 시작점과 끝점을 연결하지 않도록 설정
        directionLine.loop = false;

        // 시작점과 끝점을 포함한 호의 점 개수 설정
        directionLine.positionCount = segments + 1;

        // 현재 방어 방향을 기준으로 호의 시작 각도 계산
        float startAngle =
            currentAngle - parryAngle / 2f;

        // 파란색 원과 겹치지 않도록 호의 반지름 조정
        float arcRadius = radius + arcOffset;

        // 패링 각도를 일정한 간격으로 나누어 호의 좌표 계산
        for (int i = 0; i <= segments; i++)
        {
            // 시작 각도를 기준으로 현재 점의 각도 계산
            float angle =
                startAngle + parryAngle * i / segments;

            // degree 단위에서 라디안 단위로 변환
            float rad = angle * Mathf.Deg2Rad;

            // 삼각함수를 이용하여 호 위의 x, y 좌표 계산
            float x = Mathf.Cos(rad) * arcRadius;
            float y = Mathf.Sin(rad) * arcRadius;

            // 계산된 좌표를 LineRenderer의 i번째 점에 설정
            directionLine.SetPosition(
                i, new Vector3(x, y, 0)
            );
        }
    }

    // 현재 방어 방향의 각도 반환
    public float GetCurrentAngle()
    {
        return currentAngle;
    }

    // 기본 패링 가능 각도 반환
    public float GetParryAngle()
    {
        return parryAngle;
    }

    // 기본 패링 범위의 반지름 반환
    public float GetRadius()
    {
        return radius;
    }

    public void PlayParryEffect()
    {
        // 이전 효과가 실행 중이면 중단
        if (parryEffectCoroutine != null)
        {
            StopCoroutine(parryEffectCoroutine);
        }

        // 패링 효과 실행
        parryEffectCoroutine = StartCoroutine(ParryEffect());
    }
    private IEnumerator ParryEffect()
    {
        float elapsed = 0f;

        // 패링 성공 순간의 최대 두께
        float maxWidth = originalWidth * widthMultiplier;

        // 즉시 두께 증가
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
}