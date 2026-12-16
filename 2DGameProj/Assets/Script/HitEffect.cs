using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(1000)]
public class HitEffect : MonoBehaviour
{
    [Header("Hit Color Settings")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float effectDuration = 0.08f;

    private List<SpriteRenderer> spriteRenderers = new();
    private List<Color> originalColors = new();

    private bool isFlashing = false;
    private float effectEndTime;

    private void Awake()
    {
        SpriteRenderer[] allRenderers =
            GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer sr in allRenderers)
        {
            // 그림자는 색상 변경 대상에서 제외
            if (sr.gameObject.name.ToLower().Contains("shadow"))
                continue;

            spriteRenderers.Add(sr);
            originalColors.Add(sr.color);
        }
    }

    // 피격 효과 시작
    public void PlayHitEffect()
    {
        // 효과 시작 전 기존 색상 저장
        if (!isFlashing)
        {
            for (int i = 0; i < spriteRenderers.Count; i++)
            {
                if (spriteRenderers[i] != null)
                {
                    originalColors[i] =
                        spriteRenderers[i].color;
                }
            }
        }

        isFlashing = true;

        // 연속 피격 시 효과 지속 시간 갱신
        effectEndTime =
            Time.unscaledTime + effectDuration;

        ApplyHitColor();
    }

    // Animator 갱신 이후 색상 적용
    private void LateUpdate()
    {
        if (!isFlashing)
            return;

        // 효과 지속 시간이 끝나면 색상 복구
        if (Time.unscaledTime >= effectEndTime)
        {
            StopHitEffect();
            return;
        }

        // 피격 효과가 지속되는 동안 빨간색 유지
        ApplyHitColor();
    }

    // 피격 색상 적용
    private void ApplyHitColor()
    {
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            if (spriteRenderers[i] == null)
                continue;

            spriteRenderers[i].color = new Color(
                hitColor.r,
                hitColor.g,
                hitColor.b,
                originalColors[i].a
            );
        }
    }

    // 피격 효과 종료 및 기존 색상 복구
    public void StopHitEffect()
    {
        if (!isFlashing)
            return;

        isFlashing = false;

        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color =
                    originalColors[i];
            }
        }
    }

    private void OnDisable()
    {
        StopHitEffect();
    }
}