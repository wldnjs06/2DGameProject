using UnityEngine;
using System.Collections.Generic;

[DefaultExecutionOrder(1000)]
public class HitEffect : MonoBehaviour
{
    [Header("Hit Visual Effect")]
    [SerializeField] private GameObject hitEffectPrefab;
    [SerializeField] private Transform effectPoint;
    [SerializeField] private float effectLifeTime = 0.5f;

    [Header("Hit Color Settings")]
    [SerializeField] private Color hitColor = Color.red;
    [SerializeField] private float effectDuration = 0.08f;

    [Header("Stun Color Settings")]
    [SerializeField] private Color stunColor = Color.gray;

    private List<SpriteRenderer> spriteRenderers = new();
    private List<Color> originalColors = new();

    private bool isFlashing = false;
    private bool isStunned = false;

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

    // 기존 색상 저장
    private void SaveOriginalColors()
    {
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            if (spriteRenderers[i] != null)
            {
                originalColors[i] = spriteRenderers[i].color;
            }
        }
    }

    // 피격 효과 시작
    public void PlayHitEffect()
    {
        if (!isFlashing && !isStunned)
        {
            SaveOriginalColors();
        }

        isFlashing = true;

        effectEndTime =
            Time.unscaledTime + effectDuration;

        ApplyColor(hitColor);

        SpawnHitEffect();
    }

    // 경직 상태 설정
    public void SetStunned(bool stunned)
    {
        if (isStunned == stunned)
            return;

        if (stunned && !isFlashing)
        {
            SaveOriginalColors();
        }

        isStunned = stunned;

        if (!isFlashing)
        {
            if (isStunned)
            {
                ApplyColor(stunColor);
            }
            else
            {
                RestoreColors();
            }
        }
    }

    // Animator 갱신 이후 색상 적용
    private void LateUpdate()
    {
        if (isFlashing)
        {
            if (Time.unscaledTime >= effectEndTime)
            {
                StopHitEffect();
            }
            else
            {
                ApplyColor(hitColor);
            }
        }
        else if (isStunned)
        {
            ApplyColor(stunColor);
        }
    }

    // 색상 적용
    private void ApplyColor(Color color)
    {
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            if (spriteRenderers[i] == null)
                continue;

            spriteRenderers[i].color = new Color(
                color.r,
                color.g,
                color.b,
                originalColors[i].a
            );
        }
    }

    // 원래 색상 복구
    private void RestoreColors()
    {
        for (int i = 0; i < spriteRenderers.Count; i++)
        {
            if (spriteRenderers[i] != null)
            {
                spriteRenderers[i].color = originalColors[i];
            }
        }
    }

    // 피격 효과 종료
    public void StopHitEffect()
    {
        if (!isFlashing)
            return;

        isFlashing = false;

        // 경직 중이면 다시 경직 색상 적용
        if (isStunned)
        {
            ApplyColor(stunColor);
        }
        else
        {
            RestoreColors();
        }
    }

    // 피격 이펙트 생성
    private void SpawnHitEffect()
    {
        if (hitEffectPrefab == null)
            return;

        Vector3 position = effectPoint != null
            ? effectPoint.position
            : transform.position;

        GameObject effect = Instantiate(
            hitEffectPrefab,
            position,
            Quaternion.identity
        );

        Destroy(effect, effectLifeTime);
    }

    private void OnDisable()
    {
        if (isFlashing || isStunned)
        {
            isFlashing = false;
            isStunned = false;

            RestoreColors();
        }
    }
}