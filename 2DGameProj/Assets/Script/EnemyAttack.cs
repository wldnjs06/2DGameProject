using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject projectilePrefab; // 투사체 프리팹
    [SerializeField] private Transform centerPoint; // 캐릭터 기준점(캐릭터 중앙)
    [SerializeField] private float attackInterval = 3f; // 공격 간격

    private PlayerController player; // 플레이어의 PlayerController 컴포넌트
    private float attackTimer; // 마지막 타이머 초기화 이후 경과 시간

    void Start()
    {
        
        player = FindFirstObjectByType<PlayerController>(); //PlayerController 컴포넌트 반환
        attackTimer = 0f; //공격 타이머 초기화

        if (player == null)
            Debug.LogError("PlayerController 연결 오류");

        if (centerPoint == null)
            Debug.LogError("Enemy CenterPoint 연결 오류");

        if (projectilePrefab == null)
            Debug.LogError("Projectile Prefab 연결 오류");
    }

    void Update()
    {
        //플레이어 존재 확인
        if (player == null) return;
        //프레임 간 경과 시간 누적
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            Fire(); // 공격 실행
            attackTimer = 0f; // 타이머 초기화
        }
    }

     // 투사체 발사 메서드
    void Fire()
    {
        //타겟(플레이어)의 중심 정보 저장
        Transform targetPoint = player.GetCenterPoint();

        if (targetPoint == null || centerPoint == null || projectilePrefab == null)
            return;

        //적의 중심점에서 플레이어의 중심점으로 향하는 단위 벡터 계산
        //적과 플레이어 사이의 거리가 투사체의 이동 속도에 영향을 주지 않도록 방향 벡터를 정규화
        Vector2 direction = (targetPoint.position - centerPoint.position).normalized;

        //투사체 객체 생성
        GameObject projectile = Instantiate(
            projectilePrefab, //투사체 프리펩
            centerPoint.position, // 투사체가 생성될 월드 좌표
            Quaternion.identity // 기본 회전 상태
        );

        // 생성된 투사체의 Fireball 컴포넌트 가져오기
        Fireball fireball = projectile.GetComponent<Fireball>();

        //투사체 초기화
        if (fireball != null)
        {
            //투사체에 이동 방향과 발사자의 중심점 정보 전달
            fireball.Initialize(direction, centerPoint);
        }
    }
}