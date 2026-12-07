using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class HitEffect : MonoBehaviour
{
    [Header("Hit Color Settings")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float effectDuration = 0.08f;

    private List<SpriteRenderer> spriteRenderers = new();
    private List<Color> originalColors = new();

    private Coroutine hitCoroutine;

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

    public void PlayHitEffect()
    {
        if (hitCoroutine != null)
        {
            StopCoroutine(hitCoroutine);
        }

        hitCoroutine = StartCoroutine(HitFlash());
    }

    private IEnumerator HitFlash()
    {
        // 캐릭터 색상을 빨간색으로 변경
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            spriteRenderers[i].color = new Color(
                hitColor.r,
                hitColor.g,
                hitColor.b,
                originalColors[i].a
            );
        }

        // 짧은 시간 동안 빨간색 유지
        yield return new WaitForSecondsRealtime(effectDuration);

        // 기존 색상으로 복구
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            spriteRenderers[i].color = originalColors[i];
        }

        hitCoroutine = null;
    }
}