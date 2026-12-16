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

    // 기존 발사 방식 유지
    public GameObject Fire()
    {
        return Fire(projectilePrefab);
    }

    // AttackManager가 전달한 공격 프리팹 발사
    public GameObject Fire(GameObject selectedPrefab)
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerController>();
        }

        if (player == null ||
            selectedPrefab == null ||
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

        // 선택된 공격 프리팹 생성
        GameObject projectile = Instantiate(
            selectedPrefab,
            centerPoint.position,
            Quaternion.identity
        );

        Fireball fireball =
            projectile.GetComponent<Fireball>();

        if (fireball == null)
        {
            Destroy(projectile);
            return null;
        }

        // 투사체 초기화
        fireball.Initialize(
            direction,
            centerPoint,
            target
        );

        Debug.Log(name + ": " + selectedPrefab.name + " 발사");

        return projectile;
    }
}