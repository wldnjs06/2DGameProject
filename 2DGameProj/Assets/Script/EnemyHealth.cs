using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 5;

    [Header("Health UI")]
    [SerializeField] private Slider healthBar;
    [SerializeField] private GameObject healthCanvas;

    [Header("Health Bar Settings")]
    [SerializeField] private float displayDuration = 2f;

    [Header("Animation Settings")]
    [SerializeField] private Animator animator;
    [SerializeField] private CharacterAnimation characterAnimation;

    [Header("Death Settings")]
    [SerializeField] private Color deadColor = Color.gray;

    // 선택 사항: 무채색 표현용 머티리얼
    [SerializeField] private Material grayscaleMaterial;

    private int currentHealth;

    private Coroutine hideHealthBarCoroutine;

    // 빨간색 피격 효과
    private HitEffect hitEffect;

    // 적의 공격 컴포넌트
    private EnemyAttack enemyAttack;
    private bool originalAttackEnabled;

    // 캐릭터를 구성하는 스프라이트
    private SpriteRenderer[] spriteRenderers;

    // 기존 색상 및 머티리얼 저장
    private Color[] originalColors;
    private Material[] originalMaterials;

    // 적의 충돌체
    private Collider2D[] enemyColliders;
    private bool[] originalColliderStates;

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
        FindHealthUI();

        // Animator 자동 탐색
        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>(true);
        }

        // 애니메이션 컴포넌트 탐색
        if (characterAnimation == null)
        {
            characterAnimation =
                GetComponentInChildren<CharacterAnimation>(true);
        }

        // 피격 효과 컴포넌트 탐색
        hitEffect = GetComponent<HitEffect>();

        // 공격 컴포넌트 탐색
        enemyAttack = GetComponent<EnemyAttack>();

        if (enemyAttack != null)
        {
            originalAttackEnabled = enemyAttack.enabled;
        }

        // 캐릭터를 구성하는 스프라이트 탐색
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

        // 적의 모든 Collider 탐색
        enemyColliders =
            GetComponentsInChildren<Collider2D>(true);

        originalColliderStates =
            new bool[enemyColliders.Length];

        // 기존 Collider 활성화 상태 저장
        for (int i = 0; i < enemyColliders.Length; i++)
        {
            originalColliderStates[i] =
                enemyColliders[i].enabled;
        }

        // 체력 초기화
        currentHealth = maxHealth;

        UpdateHealthBar();
        HideHealthBar();
    }

    // ========================================
    // 체력바 자동 탐색
    // ========================================

    private void FindHealthUI()
    {
        if (healthCanvas == null)
        {
            Transform canvasTransform =
                transform.Find("HealthCanvas");

            if (canvasTransform != null)
            {
                healthCanvas = canvasTransform.gameObject;
            }
        }

        if (healthBar == null && healthCanvas != null)
        {
            healthBar =
                healthCanvas.GetComponentInChildren<Slider>(true);
        }

        if (healthCanvas == null && healthBar != null)
        {
            Canvas canvas =
                healthBar.GetComponentInParent<Canvas>(true);

            if (canvas != null)
            {
                healthCanvas = canvas.gameObject;
            }
        }

        // 잘못된 객체 연결 방지
        if (healthCanvas != null &&
            (healthCanvas == gameObject ||
             !healthCanvas.transform.IsChildOf(transform)))
        {
            Debug.LogError(
                name + ": HealthCanvas 연결 오류"
            );

            healthCanvas = null;
        }

        if (healthCanvas == null || healthBar == null)
        {
            Debug.LogWarning(
                name + ": 체력바 연결 오류"
            );
        }
    }

    // ========================================
    // 적 피격 처리
    // ========================================

    public void TakeDamage(int damage)
    {
        // 사망한 적은 추가 피격 불가능
        if (IsDead || damage <= 0)
            return;

        // 체력 감소
        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );
        
        // 적 피격 효과음 재생
        SoundManager.Instance?.PlayEnemyHit();

        UpdateHealthBar();

        Debug.Log(
            name + " HP: " +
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

        // 피격 시 체력바 표시
        ShowHealthBar();
    }

    // ========================================
    // 적 사망 처리
    // ========================================

    private void Die()
    {
        Debug.Log(name + " 사망");

        // 기존 피격 효과 종료
        // 사망 색상이 원래 색상으로 복구되는 문제 방지
        if (hitEffect != null)
        {
            hitEffect.StopHitEffect();
        }

        // 체력바 숨기기
        HideHealthBar();

        // 공격 예고 말풍선 숨기기
        AttackIndicator indicator =
            GetComponentInChildren<AttackIndicator>(true);

        if (indicator != null)
        {
            indicator.HideOrder();
        }

        // 적의 공격 기능 비활성화
        if (enemyAttack != null)
        {
            enemyAttack.enabled = false;
        }

        // 사망한 적의 충돌 판정 비활성화
        foreach (Collider2D enemyCollider in enemyColliders)
        {
            if (enemyCollider != null)
            {
                enemyCollider.enabled = false;
            }
        }

        // 사망 애니메이션 재생
        PlayDeathAnimation();

        // 캐릭터 회색 처리
        ChangeDeadColor();

        // 객체 자체는 비활성화하지 않음
        // 다음 라운드까지 화면에 유지
    }

    // ========================================
    // 사망 애니메이션 재생
    // ========================================

    private void PlayDeathAnimation()
    {
        if (animator == null)
        {
            Debug.LogWarning(
                name + ": Animator 연결 오류"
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

        Debug.Log(
            name + ": 사망 애니메이션 실행 요청"
        );
    }

    // ========================================
    // 사망한 캐릭터 색상 변경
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
    // 라운드 시작 시 체력 초기화 및 부활
    // ========================================

    public void ResetHealth()
    {
        // 남아 있는 피격 효과 제거
        if (hitEffect != null)
        {
            hitEffect.StopHitEffect();
        }

        // 적 객체 활성화
        gameObject.SetActive(true);

        // 체력 초기화
        currentHealth = maxHealth;

        // 기존 색상 및 머티리얼 복구
        RestoreOriginalColor();

        // 공격 기능 복구
        if (enemyAttack != null)
        {
            enemyAttack.enabled =
                originalAttackEnabled;
        }

        // 기존 충돌 판정 상태 복구
        for (int i = 0; i < enemyColliders.Length; i++)
        {
            if (enemyColliders[i] != null)
            {
                enemyColliders[i].enabled =
                    originalColliderStates[i];
            }
        }

        // 사망 상태 해제 및 대기 애니메이션 재생
        if (animator != null)
        {
            animator.enabled = true;
            animator.speed = 1f;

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

            // 대기 애니메이션 재생
            animator.Play(
                "Base Layer.IDLE",
                0,
                0f
            );
        }

        // 체력바 초기화
        UpdateHealthBar();

        // 새로운 라운드에서는 체력바 숨기기
        HideHealthBar();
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
    // 체력바 수치 갱신
    // ========================================

    private void UpdateHealthBar()
    {
        if (healthBar == null)
            return;

        healthBar.minValue = 0;
        healthBar.maxValue = maxHealth;
        healthBar.value = currentHealth;
    }

    // ========================================
    // 체력바 표시
    // ========================================

    private void ShowHealthBar()
    {
        if (healthCanvas == null)
            return;

        // 기존 체력바 숨기기 코루틴 종료
        if (hideHealthBarCoroutine != null)
        {
            StopCoroutine(hideHealthBarCoroutine);

            hideHealthBarCoroutine = null;
        }

        // 체력바 활성화
        healthCanvas.SetActive(true);

        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(true);
        }

        UpdateHealthBar();

        // 일정 시간 후 체력바 숨기기
        hideHealthBarCoroutine =
            StartCoroutine(HideHealthBarAfterDelay());
    }

    // ========================================
    // 체력바 숨기기
    // ========================================

    private void HideHealthBar()
    {
        if (hideHealthBarCoroutine != null)
        {
            StopCoroutine(hideHealthBarCoroutine);

            hideHealthBarCoroutine = null;
        }

        if (healthCanvas != null)
        {
            healthCanvas.SetActive(false);
        }
    }

    // ========================================
    // 일정 시간 이후 체력바 숨기기
    // ========================================

    private IEnumerator HideHealthBarAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);

        hideHealthBarCoroutine = null;

        HideHealthBar();
    }

    private void OnDisable()
    {
        HideHealthBar();
    }
}