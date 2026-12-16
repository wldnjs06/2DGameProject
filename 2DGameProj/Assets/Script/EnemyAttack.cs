using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform centerPoint;

    private PlayerController player;

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    // 적의 중심점 반환
    public Transform GetCenterPoint()
    {
        return centerPoint;
    }

    // AttackManager의 명령에 따라 공격
    public GameObject Fire()
    {
        // 공격에 필요한 객체 연결 확인
        if (player == null ||
            projectilePrefab == null ||
            centerPoint == null)
        {
            Debug.LogWarning(name + ": 공격 연결 오류");
            return null;
        }

        // 플레이어의 중심점 가져오기
        Transform target = player.GetCenterPoint();

        if (target == null)
            return null;

        // 공격 방향 계산
        Vector2 direction =
            (target.position - centerPoint.position).normalized;

        // Inspector에 연결된 투사체 프리팹 생성
        GameObject projectile = Instantiate(
            projectilePrefab,
            centerPoint.position,
            Quaternion.identity
        );

        // 투사체의 Fireball 컴포넌트 가져오기
        Fireball fireball = projectile.GetComponent<Fireball>();

        if (fireball == null)
        {
            Debug.LogWarning(name + ": Fireball 컴포넌트 연결 오류");

            Destroy(projectile);
            return null;
        }

        // 투사체 초기화
        // 공격 유형, 속도, 색상은 각 프리팹에 설정된 값을 사용
        fireball.Initialize(
            direction,
            centerPoint,
            target
        );

        // 발사된 투사체 프리팹 이름 출력
        Debug.Log(name + ": " + projectilePrefab.name + " 공격 발사");

        // 생성된 투사체 반환
        return projectile;
    }
}