using UnityEngine;

public class CharacterAnimation : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private Animator animator;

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
        PlayAnimation("ATTACK");
    }

    // 피격 애니메이션 재생
    [ContextMenu("Test Hit")]
    public void PlayHit()
    {
        PlayAnimation("DAMAGED");
    }

    // 기본 대기 애니메이션 재생
    public void PlayIdle()
    {
        PlayAnimation("IDLE");
    }

    // 애니메이션 직접 재생
    private void PlayAnimation(string stateName)
    {
        if (animator == null)
            return;

        if (!animator.isActiveAndEnabled)
            return;

        int stateHash = Animator.StringToHash(
            "Base Layer." + stateName
        );

        // 애니메이션 상태 존재 여부 확인
        if (!animator.HasState(0, stateHash))
        {
            Debug.LogWarning(
                name + ": " + stateName + " 상태가 없습니다."
            );

            return;
        }

        // 해당 애니메이션을 처음부터 재생
        animator.Play(stateHash, 0, 0f);

        Debug.Log(name + ": " + stateName + " 재생 요청");
    }
}