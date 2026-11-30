using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject projectilePrefab; // 투사체 프리팹
    [SerializeField] private Transform centerPoint; // 적의 공격 발사 기준점
    [SerializeField] private float attackInterval = 3f; // 공격 간격(초)

    private PlayerController player; // 플레이어의 PlayerController 컴포넌트
    private float attackTimer; // 마지막 타이머 초기화 이후 경과 시간

    //기준점 설정
    public Transform GetCenterPoint()
    {
        return centerPoint;
    }

    void Start()
    {
        // PlayerController 컴포넌트 탐색
        player = FindFirstObjectByType<PlayerController>();
        
        attackTimer = 0f;

        // 공격에 필요한 객체의 연결 상태 확인
        if (player == null)
            Debug.LogError("PlayerController 연결 오류");

        if (centerPoint == null)
            Debug.LogError("Enemy CenterPoint 연결 오류");

        if (projectilePrefab == null)
            Debug.LogError("Projectile Prefab 연결 오류");
    }

    void Update()
    {
        // 플레이어가 존재하지 않으면 메서드 종료
        if (player == null) return;

        // 프레임 간 경과 시간을 누적
        attackTimer += Time.deltaTime;

        // 설정된 공격 간격에 도달하면 공격 실행
        if (attackTimer >= attackInterval)
        {
            Fire();
            attackTimer = 0f; // 공격 타이머 초기화
        }
    }


    // 투사체 발사 메서드
    void Fire()
    {
        // 공격 대상인 플레이어의 중심점 가져오기
        Transform targetPoint = player.GetCenterPoint();

        // 투사체 발사에 필요한 객체의 존재 여부 확인
        if (targetPoint == null || centerPoint == null || projectilePrefab == null)
            return;

        // 적의 중심점에서 플레이어의 중심점으로 향하는
        // 방향 벡터를 계산한 후 정규화
        Vector2 direction = (targetPoint.position - centerPoint.position).normalized;

        // 적의 중심점에 투사체 객체 생성
        GameObject projectile = Instantiate(
            projectilePrefab,     // 복제할 투사체 프리팹
            centerPoint.position, // 투사체가 생성될 월드 좌표
            Quaternion.identity   // 기본 회전 상태
        );

        // 생성된 투사체의 Fireball 컴포넌트 가져오기
        Fireball fireball = projectile.GetComponent<Fireball>();

        // Fireball 컴포넌트가 존재하면 투사체 초기화
        if (fireball != null)
        {
            // 투사체에 이동 방향과 발사자의 중심점 정보 전달
            fireball.Initialize(direction, centerPoint);
        }
    }
}