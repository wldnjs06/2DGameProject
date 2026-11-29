using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform centerPoint;
    [SerializeField] private float attackInterval = 3f;

    private PlayerController player;
    private float attackTimer;

    void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
        attackTimer = 0f;

        if (player == null)
            Debug.LogError("PlayerController 연결 오류");

        if (centerPoint == null)
            Debug.LogError("Enemy CenterPoint 연결 오류");

        if (projectilePrefab == null)
            Debug.LogError("Projectile Prefab 연결 오류");
    }

    void Update()
    {
        if (player == null) return;

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            Fire();
            attackTimer = 0f;
        }
    }

    void Fire()
    {
        Transform targetPoint = player.GetCenterPoint();

        if (targetPoint == null ||
            centerPoint == null ||
            projectilePrefab == null)
            return;

        // Enemy 중심에서 Player 중심으로 방향 계산
        Vector2 direction =
            (targetPoint.position - centerPoint.position)
            .normalized;

        // Enemy의 CenterPoint에서 투사체 생성
        GameObject projectile = Instantiate(
            projectilePrefab,
            centerPoint.position,
            Quaternion.identity
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
        {
            projectileScript.Initialize(direction);
        }
    }
}