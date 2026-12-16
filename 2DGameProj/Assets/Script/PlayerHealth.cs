using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 10;

    [Header("Health UI")]
    [SerializeField] private Slider healthBar;

    private int currentHealth;

    private CharacterAnimation characterAnimation;
    private HitEffect hitEffect;

    // ========================================
    // 체력 상태 반환
    // ========================================

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => currentHealth <= 0;

    // ========================================
    // 초기화
    // ========================================

    private void Awake()
    {
        // 애니메이션 및 피격 효과 컴포넌트 탐색
        characterAnimation = GetComponent<CharacterAnimation>();
        hitEffect = GetComponent<HitEffect>();

        // 체력 초기화
        currentHealth = maxHealth;

        UpdateHealthBar();
    }

    // ========================================
    // 플레이어 피격 처리
    // ========================================

    public void TakeDamage(int damage)
    {
        // 사망 상태 또는 잘못된 데미지 무시
        if (IsDead || damage <= 0)
            return;

        // 체력 감소
        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        // 피격 애니메이션 재생
        if (characterAnimation != null)
        {
            characterAnimation.PlayHit();
        }

        // 빨간색 피격 효과 재생
        if (hitEffect != null)
        {
            hitEffect.PlayHitEffect();
        }

        // 체력바 갱신
        UpdateHealthBar();

        Debug.Log(
            "Player HP: " +
            currentHealth + " / " + maxHealth
        );

        // 사망 여부 확인
        if (IsDead)
        {
            Die();
        }
    }

    // ========================================
    // 플레이어 사망 처리
    // ========================================

    private void Die()
    {
        Debug.Log("Player Dead");
    }

    // ========================================
    // 새로운 라운드 시작 시 체력 초기화
    // ========================================

    public void ResetHealth()
    {
        // 남아 있는 피격 효과 제거
        if (hitEffect != null)
        {
            hitEffect.StopHitEffect();
        }

        // 체력 초기화
        currentHealth = maxHealth;

        // 대기 애니메이션 재생
        if (characterAnimation != null)
        {
            characterAnimation.PlayIdle();
        }

        UpdateHealthBar();
    }

    // ========================================
    // 체력바 갱신
    // ========================================

    private void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }
}