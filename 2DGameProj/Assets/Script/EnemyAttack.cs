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
        if (player == null ||
            projectilePrefab == null ||
            centerPoint == null)
        {
            Debug.LogWarning(name + ": 공격 연결 오류");
            return null;
        }

        Transform target = player.GetCenterPoint();

        if (target == null)
            return null;

        // 공격 방향 계산
        Vector2 direction =
            (target.position - centerPoint.position).normalized;

        // 투사체 생성
        GameObject projectile = Instantiate(
            projectilePrefab,
            centerPoint.position,
            Quaternion.identity
        );

        Fireball fireball = projectile.GetComponent<Fireball>();

        if (fireball == null)
        {
            Destroy(projectile);
            return null;
        }

        // 투사체 초기화
        fireball.Initialize(direction, centerPoint);

        Debug.Log(name + ": 공격 발사");

        // 생성된 투사체 반환
        return projectile;
    }
}