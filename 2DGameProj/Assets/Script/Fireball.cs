using UnityEngine;

public class Fireball : MonoBehaviour
{
    [Header("Visual Settings")]
    [SerializeField] private Transform fireballSprite;
    [SerializeField] private float rotationOffset = 60f;
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 3f; // 투사체 이동 속도
    [SerializeField] private float lifeTime = 5f; // 투사체 생존 시간(초)
    [SerializeField] private float reflectMultiplier = 1.5f; // 반사 후 속도 증가 배율
    [SerializeField] private int damage = 1; // 투사체 데미지
    [Header("Reflect Color Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float reflectBrightness = 0.45f;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private Vector2 direction; // 투사체의 이동 방향
    private Transform ownerCenterPoint; // 투사체를 발사한 적의 중심점
    private bool hasHit = false; // 투사체의 유효한 피격 발생 여부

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
    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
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

        // 이미 피격 판정이 발생한 투사체의 반사 방지
        if (hasHit) return;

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

        // 반사 후 명도 감소
        ChangeReflectColor();

        // 변경된 이동 방향에 맞게 투사체 회전
        UpdateRotation();


    }

    // 투사체의 충돌 감지 및 피격 판정 메서드
    void OnTriggerEnter2D(Collider2D other)
    {
        // 동일한 투사체에 의한 중복 피격 방지
        if (hasHit) return;

        // 투사체가 반사되지 않은 경우
        if (!IsReflected)
        {
            // 충돌한 객체 또는 부모 객체에서 PlayerController 컴포넌트 탐색
            PlayerController playerController =
                other.GetComponentInParent<PlayerController>();

            // 플레이어 객체가 존재하지 않으면 피격 판정 종료
            if (playerController == null) return;

            // 플레이어의 CenterPoint 가져오기
            Transform targetPoint = playerController.GetCenterPoint();

            // CenterPoint에 부착된 Collider와 충돌한 경우에만 피격 판정
            if (other.transform != targetPoint) return;

            // 부모 객체에서 PlayerHealth 컴포넌트 탐색
            PlayerHealth player =
                other.GetComponentInParent<PlayerHealth>();

            // 플레이어와 충돌한 경우
            if (player != null)
            {
                // 투사체의 피격 상태 변경
                hasHit = true;

                // 플레이어에게 데미지 적용
                player.TakeDamage(damage);

                // 피격 판정이 완료된 투사체 제거
                Destroy(gameObject);
            }
        }
        // 투사체가 반사된 경우
        else
        {
            // 충돌한 객체 또는 부모 객체에서 EnemyAttack 컴포넌트 탐색
            EnemyAttack enemyAttack = other.GetComponentInParent<EnemyAttack>();

            // 적 객체가 존재하지 않으면 피격 판정 종료
            if (enemyAttack == null) return;

            // 적의 CenterPoint 가져오기
            Transform targetPoint = enemyAttack.GetCenterPoint();

            // CenterPoint에 부착된 Collider와 충돌한 경우에만 피격 판정
            if (other.transform != targetPoint) return;

            // 부모 객체에서 EnemyHealth 컴포넌트 탐색
            EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();

            // 적과 충돌한 경우
            if (enemy != null)
            {
                // 투사체의 피격 상태 변경
                hasHit = true;

                // 적에게 데미지 적용
                enemy.TakeDamage(damage);

                // 피격 판정이 완료된 투사체 제거
                Destroy(gameObject);
            }
        }
    }

    // 투사체의 이동 방향에 따라 회전 상태 변경
    void UpdateRotation()
    {
        float angle =
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        fireballSprite.rotation = Quaternion.Euler(0, 0, angle + rotationOffset);
    }

    private void ChangeReflectColor()
    {
        if (spriteRenderer == null)
            return;

        spriteRenderer.color = new Color(
            originalColor.r * reflectBrightness,
            originalColor.g * reflectBrightness,
            originalColor.b * reflectBrightness,
            originalColor.a
        );
    }
}