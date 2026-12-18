using UnityEngine;
using System.Collections;

public class CharacterAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animator animator;

    [Header("Stun Animation Settings")]
    [SerializeField] private float stunMotionDuration = 0.2f;

    private bool isStunPlaying = false;
    private float originalAnimatorSpeed = 1f;

    private Coroutine stunCoroutine;

    private void Awake()
    {
        // Animator 자동 탐색
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }

        if (animator == null)
        {
            Debug.LogError(name + ": Animator 연결 오류");
        }
    }

    // 공격 애니메이션 재생
    [ContextMenu("Test Attack")]
    public void PlayAttack()
    {
        if (isStunPlaying)
            return;

        PlayAnimation("ATTACK");
    }

    // 피격 애니메이션 재생
    [ContextMenu("Test Hit")]
    public void PlayHit()
    {
        if (isStunPlaying)
            return;

        PlayAnimation("DAMAGED");
    }

    // 기본 대기 애니메이션 재생
    public void PlayIdle()
    {
        if (isStunPlaying)
            return;

        PlayAnimation("IDLE");
    }

    // 경직 애니메이션 재생
    public void PlayStun(float duration)
    {
        if (animator == null || isStunPlaying || duration <= 0f)
            return;

        // 기존 애니메이션 재생 속도 저장
        originalAnimatorSpeed = animator.speed;

        // DAMAGED 애니메이션 재생
        if (!PlayAnimation("DAMAGED"))
            return;

        isStunPlaying = true;

        // 애니메이션 정지 코루틴 실행
        stunCoroutine = StartCoroutine(
            FreezeStunMotion(duration)
        );
    }

    // 일정 시간 이후 애니메이션 정지
    private IEnumerator FreezeStunMotion(float duration)
    {
        // 설정된 시간 동안 DAMAGED 애니메이션 재생
        float playTime = Mathf.Clamp(
            stunMotionDuration,
            0f,
            duration
        );

        yield return new WaitForSeconds(playTime);

        // 경직 상태가 유지 중이라면 현재 자세에서 정지
        if (isStunPlaying && animator != null)
        {
            animator.speed = 0f;
        }

        stunCoroutine = null;
    }

    // 경직 종료
    public void EndStun(bool playIdle = true)
    {
        if (!isStunPlaying)
            return;

        isStunPlaying = false;

        // 실행 중인 코루틴 종료
        if (stunCoroutine != null)
        {
            StopCoroutine(stunCoroutine);
            stunCoroutine = null;
        }

        // 애니메이션 재생 속도 복구
        if (animator != null)
        {
            animator.speed = originalAnimatorSpeed;
        }

        // 기본 대기 애니메이션 재생
        if (playIdle)
        {
            PlayIdle();
        }
    }

    // 애니메이션 직접 재생
    private bool PlayAnimation(string stateName)
    {
        if (animator == null)
            return false;

        if (!animator.isActiveAndEnabled)
            return false;

        int stateHash = Animator.StringToHash(
            "Base Layer." + stateName
        );

        if (!animator.HasState(0, stateHash))
        {
            Debug.LogWarning(
                name + ": " + stateName + " 상태가 없습니다."
            );

            return false;
        }

        animator.Play(stateHash, 0, 0f);

        return true;
    }

    private void OnDisable()
    {
        EndStun(false);
    }
}