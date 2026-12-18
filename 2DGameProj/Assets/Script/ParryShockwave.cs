using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ParryShockwave : MonoBehaviour
{
    [Header("Shockwave Settings")]
    [SerializeField] private float startRadius = 0.1f;
    [SerializeField] private float endRadius = 1.2f;
    [SerializeField] private float duration = 0.25f;
    [SerializeField] private float lineWidth = 0.08f;
    [SerializeField] private int segments = 64;
    [SerializeField] private Color shockwaveColor = Color.white;

    private LineRenderer line;
    private float elapsedTime;

    private void Awake()
    {
        line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = segments;

        DrawCircle(startRadius);
    }

    private void Update()
    {
        elapsedTime += Time.unscaledDeltaTime;

        float t = Mathf.Clamp01(elapsedTime / duration);

        // 충격파 반지름 증가
        float radius = Mathf.Lerp(startRadius, endRadius, t);
        DrawCircle(radius);

        // 충격파 투명도 감소
        Color color = shockwaveColor;
        color.a *= 1f - t;

        line.startColor = color;
        line.endColor = color;

        // 충격파 두께 감소
        line.widthMultiplier = lineWidth * (1f - t);

        // 충격파 효과 종료
        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }

    // 원형 충격파 그리기
    private void DrawCircle(float radius)
    {
        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * radius;
            float y = Mathf.Sin(angle) * radius;

            line.SetPosition(i, new Vector3(x, y, 0));
        }
    }
}