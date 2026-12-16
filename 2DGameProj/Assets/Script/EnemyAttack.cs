using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform centerPoint;

    [Header("Animation Settings")]
    [SerializeField] private CharacterAnimation characterAnimation;

    private PlayerController player;

    private void Awake()
    {
        // 애니메이션 컴포넌트 자동 연결
        if (characterAnimation == null)
        {
            characterAnimation =
                GetComponentInChildren<CharacterAnimation>(true);
        }
    }

    private void Start()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    // 적의 중심점 반환
    public Transform GetCenterPoint()
    {
        return centerPoint;
    }

    // 기본 공격 발사
    public GameObject Fire()
    {
        return Fire(projectilePrefab);
    }

    // AttackManager에서 선택한 공격 발사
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

        // 투사체 생성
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
        // 적 공격 효과음 재생
        SoundManager.Instance?.PlayEnemyAttack();

        // 공격 애니메이션 실행
        if (characterAnimation != null)
        {
            characterAnimation.PlayAttack();
        }

        Debug.Log(name + ": " + selectedPrefab.name + " 발사");

        return projectile;
    }
}