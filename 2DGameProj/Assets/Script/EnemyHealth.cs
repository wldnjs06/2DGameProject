using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHP = 3; // 최대 체력

    private int currentHP; // 현재 체력

    private HitEffect hitEffect; 

    void Awake()
    {
        hitEffect = GetComponent<HitEffect>();

        currentHP = maxHP;
    }

    // 적 피격 처리
    public void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;

        // 현재 체력 감소 (최솟값 0)
        currentHP = Mathf.Max(0, currentHP - damage);

        if (hitEffect != null)
        {
            hitEffect.PlayHitEffect();
        }

        Debug.Log("적 피격! HP: " + currentHP);

        // 체력이 0이면 적 제거
        if (currentHP <= 0)
        {
            Die();
        }
    }

    // 적 사망 처리
    void Die()
    {
        Debug.Log("적 처치!");
        Destroy(gameObject);
    }

    // 현재 체력 반환
    public int GetCurrentHP()
    {
        return currentHP;
    }

    // 최대 체력 반환
    public int GetMaxHP()
    {
        return maxHP;
    }
}