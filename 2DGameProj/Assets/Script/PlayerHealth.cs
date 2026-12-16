using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 10;

    [Header("Health UI")]
    [SerializeField] private Slider healthBar;

    private int currentHealth;

    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        currentHealth = maxHealth;

        UpdateHealthBar();
    }

    // 플레이어 데미지 처리
    public void TakeDamage(int damage)
    {
        if (IsDead)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );
        
        // 피격 애니메이션 실행
        CharacterAnimation characterAnimation =
            GetComponent<CharacterAnimation>();

        if (characterAnimation != null)
        {
            characterAnimation.PlayHit();
        }

        UpdateHealthBar();

        Debug.Log("Player HP: " + currentHealth);

        if (IsDead)
        {
            Die();
        }
    }

    // 플레이어 사망
    private void Die()
    {
        Debug.Log("플레이어 사망");
    }

    // 라운드 시작 시 체력 초기화
    public void ResetHealth()
    {
        currentHealth = maxHealth;

        UpdateHealthBar();
    }

    // 체력바 갱신
    private void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }
}