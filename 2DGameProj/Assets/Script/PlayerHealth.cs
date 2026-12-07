using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHP = 5; // 최대 체력

    private int currentHP; // 현재 체력
    private HitEffect hitEffect; 

    void Awake()
    {
        hitEffect = GetComponent<HitEffect>();

        currentHP = maxHP;
    }

    // 플레이어 피격 처리
    public void TakeDamage(int damage)
    {
        if (currentHP <= 0) return;

        // 현재 체력 감소 (최솟값 0)
        currentHP = Mathf.Max(0, currentHP - damage);

        if (hitEffect != null)
        {
            hitEffect.PlayHitEffect();
        }

        Debug.Log("플레이어 피격! HP: " + currentHP);

        // 체력이 0이면 게임 오버 처리
        if (currentHP <= 0)
        {
            Die();
        }
    }

    // 플레이어 사망 처리
    void Die()
    {
        Debug.Log("Game Over");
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