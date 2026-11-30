using UnityEngine;

// 투사체의 이동, 반사 및 생존 시간을 관리하는 클래스
public class Fireball : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 3f; // 투사체 이동 속도
    [SerializeField] private float lifeTime = 5f; // 투사체 생존 시간(초)
    [SerializeField] private float reflectMultiplier = 1.5f; // 반사 후 속도 증가 배율

    private Vector2 direction; // 투사체의 이동 방향
    private Transform ownerCenterPoint; // 투사체를 발사한 적의 중심점

    // 투사체의 반사 여부
    public bool IsReflected { get; private set; }

    void Start()
    {
        // 설정된 생존 시간이 지나면 투사체 객체 제거
        Destroy(gameObject, lifeTime);
    }

    // 투사체의 초기 이동 방향 및 발사자 설정
    public void Initialize(
        Vector2 newDirection,
        Transform owner
    )
    {
        // 이동 방향 벡터 정규화
        direction = newDirection.normalized;

        // 투사체를 발사한 적의 중심점 저장
        ownerCenterPoint = owner;

        // 이동 방향에 맞게 투사체 회전
        UpdateRotation();
    }

    void Update()
    {
        // 이동 방향, 이동 속도, 프레임 간 경과 시간을 이용하여 투사체의 위치 갱신
        transform.position += (Vector3)direction * speed * Time.deltaTime;
    }

    // 투사체 반사 메서드
    public void Reflect()
    {
        // 이미 반사된 투사체의 중복 반사 방지
        if (IsReflected) return;

        // 투사체의 반사 상태 변경
        IsReflected = true;

        // 투사체를 발사한 적의 중심점이 존재하는 경우
        if (ownerCenterPoint != null)
        {
            // 현재 투사체 위치에서 적의 중심점으로 향하는 방향 벡터를 계산한 후 정규화
            direction = (ownerCenterPoint.position - transform.position).normalized;
        }
        else
        {
            // 발사자의 중심점이 존재하지 않으면 기존 이동 방향의 반대 방향으로 설정
            direction = -direction;
        }

        // 반사 후 투사체의 이동 속도 증가
        speed *= reflectMultiplier;

        // 변경된 이동 방향에 맞게 투사체 회전
        UpdateRotation();
    }

    // 투사체의 이동 방향에 따라 회전 상태 변경
    void UpdateRotation()
    {
        // 방향 벡터의 x, y 성분을 이용하여 회전 각도 계산
        // radian 단위를 degree 단위로 변환
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 2D 평면에서 Z축을 기준으로 투사체 회전
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}