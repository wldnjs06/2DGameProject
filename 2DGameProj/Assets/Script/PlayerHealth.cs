using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 10;

    [Header("Health UI")]
    [SerializeField] private Slider healthBar;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;

    [Header("Death Settings")]
    [SerializeField] private Color deadColor = Color.gray;

    // 선택 사항: 무채색 표현용 머티리얼
    [SerializeField] private Material grayscaleMaterial;

    private int currentHealth;

    private CharacterAnimation characterAnimation;
    private HitEffect hitEffect;

    // 플레이어를 구성하는 스프라이트
    private SpriteRenderer[] spriteRenderers;

    // 기존 색상 및 머티리얼 저장
    private Color[] originalColors;
    private Material[] originalMaterials;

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
        // 애니메이션 컴포넌트 탐색
        characterAnimation =
            GetComponent<CharacterAnimation>();

        // 피격 효과 컴포넌트 탐색
        hitEffect = GetComponent<HitEffect>();

        // Animator 자동 탐색
        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>(true);
        }

        // 플레이어의 모든 스프라이트 탐색
        spriteRenderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        originalColors =
            new Color[spriteRenderers.Length];

        originalMaterials =
            new Material[spriteRenderers.Length];

        // 기존 색상 및 머티리얼 저장
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            originalColors[i] =
                spriteRenderers[i].color;

            originalMaterials[i] =
                spriteRenderers[i].sharedMaterial;
        }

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

        // 플레이어 피격 효과음 재생
        SoundManager.Instance?.PlayPlayerHit();

        // 체력바 갱신
        UpdateHealthBar();

        Debug.Log(
            "Player HP: " +
            currentHealth + " / " + maxHealth
        );

        // 체력이 0이면 사망 처리
        if (IsDead)
        {
            Die();
            return;
        }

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
    }

    // ========================================
    // 플레이어 사망 처리
    // ========================================

    private void Die()
    {
        Debug.Log("Player Dead");

        // 기존 빨간색 피격 효과 종료
        // 회색 색상이 원래 색상으로 복구되는 문제 방지
        if (hitEffect != null)
        {
            hitEffect.StopHitEffect();
        }

        // 사망 애니메이션 재생
        PlayDeathAnimation();

        // 플레이어 회색 처리
        ChangeDeadColor();

        // 플레이어 객체는 비활성화하지 않음
        // 사망한 상태로 화면에 유지
    }

    // ========================================
    // 사망 애니메이션 재생
    // ========================================

    private void PlayDeathAnimation()
    {
        if (animator == null)
        {
            Debug.LogWarning(
                "Player Animator 연결 오류"
            );

            return;
        }

        // Animator 활성화
        animator.enabled = true;
        animator.speed = 1f;

        // 기존 Trigger 초기화
        foreach (AnimatorControllerParameter parameter
                 in animator.parameters)
        {
            if (parameter.type ==
                AnimatorControllerParameterType.Trigger)
            {
                animator.ResetTrigger(parameter.nameHash);
            }
        }

        // 이동 및 상태 이상 애니메이션 해제
        animator.SetBool("1_Move", false);
        animator.SetBool("5_Debuff", false);

        // 사망 상태 설정
        animator.SetBool("isDeath", true);

        // SPUM 사망 애니메이션 실행
        animator.SetTrigger("4_Death");

        Debug.Log("Player 사망 애니메이션 재생 요청");
    }

    // ========================================
    // 사망한 플레이어 색상 변경
    // ========================================

    private void ChangeDeadColor()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null)
                continue;

            Color original = originalColors[i];

            if (grayscaleMaterial != null)
            {
                // 무채색 머티리얼 적용
                spriteRenderers[i].sharedMaterial =
                    grayscaleMaterial;

                spriteRenderers[i].color =
                    original;
            }
            else
            {
                // 회색 Tint 적용
                spriteRenderers[i].color = new Color(
                    deadColor.r,
                    deadColor.g,
                    deadColor.b,
                    original.a
                );
            }
        }
    }

    // ========================================
    // 사망 색상 유지
    // ========================================

    private void LateUpdate()
    {
        // Animator가 색상을 변경하더라도
        // 사망 상태에서는 회색 유지
        if (IsDead)
        {
            ChangeDeadColor();
        }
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

        // 기존 색상 및 머티리얼 복구
        RestoreOriginalColor();

        // Animator 초기화
        if (animator != null)
        {
            animator.enabled = true;
            animator.speed = 1f;

            // 사망 상태 해제
            animator.SetBool("isDeath", false);
            animator.SetBool("1_Move", false);
            animator.SetBool("5_Debuff", false);

            // 기존 Trigger 초기화
            foreach (AnimatorControllerParameter parameter
                     in animator.parameters)
            {
                if (parameter.type ==
                    AnimatorControllerParameterType.Trigger)
                {
                    animator.ResetTrigger(parameter.nameHash);
                }
            }
        }

        // 대기 애니메이션 재생
        if (characterAnimation != null)
        {
            characterAnimation.PlayIdle();
        }

        UpdateHealthBar();
    }

    // ========================================
    // 기존 색상 및 머티리얼 복구
    // ========================================

    private void RestoreOriginalColor()
    {
        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i] == null)
                continue;

            spriteRenderers[i].sharedMaterial =
                originalMaterials[i];

            spriteRenderers[i].color =
                originalColors[i];
        }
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