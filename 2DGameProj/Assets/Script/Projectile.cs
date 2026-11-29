using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float speed = 3f;
    [SerializeField] private float lifeTime = 5f;

    private Vector2 direction;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    public void Initialize(Vector2 newDirection)
    {
        direction = newDirection.normalized;

        // 투사체 이미지 회전
        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        transform.rotation =
            Quaternion.Euler(0, 0, angle);
    }

    void Update()
    {
        transform.position +=
            (Vector3)direction * speed * Time.deltaTime;
    }
}