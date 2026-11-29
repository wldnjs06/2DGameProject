using UnityEngine;
using UnityEngine.InputSystem;

public class ParryRange : MonoBehaviour
{
    [Header("Line Renderer")]
    [SerializeField] private LineRenderer rangeLine;
    [SerializeField] private LineRenderer directionLine;

    [Header("Collider")]
    [SerializeField] private CircleCollider2D rangeCollider;

    [Header("Parry Settings")]
    [SerializeField] private float radius = 0.8f;
    [SerializeField] private float parryAngle = 80f;
    [SerializeField] private float arcOffset = 0.04f;
    [SerializeField] private int segments = 100;

    private float currentAngle = 90f;

    void Start()
    {
        DrawCircle();
        DrawArc();

        if (rangeCollider != null)
        {
            rangeCollider.radius = radius;
            rangeCollider.isTrigger = true;
        }
    }

    void Update()
    {
        UpdateDirection();
    }

    // WASD 4방향 입력 처리
    void UpdateDirection()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null) return;

        if (keyboard.wKey.wasPressedThisFrame)
            currentAngle = 90f;

        else if (keyboard.aKey.wasPressedThisFrame)
            currentAngle = 180f;

        else if (keyboard.sKey.wasPressedThisFrame)
            currentAngle = 270f;

        else if (keyboard.dKey.wasPressedThisFrame)
            currentAngle = 0f;

        else return;

        DrawArc();
    }

    // 파란색 원 생성
    void DrawCircle()
    {
        rangeLine.useWorldSpace = false;
        rangeLine.loop = true;
        rangeLine.positionCount = segments;

        for (int i = 0; i < segments; i++)
        {
            float angle = 360f * i / segments;
            float rad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(rad) * radius;
            float y = Mathf.Sin(rad) * radius;

            rangeLine.SetPosition(
                i, new Vector3(x, y, 0)
            );
        }
    }

    // 노란색 호 생성
    void DrawArc()
    {
        directionLine.useWorldSpace = false;
        directionLine.loop = false;
        directionLine.positionCount = segments + 1;

        float startAngle = currentAngle - parryAngle / 2f;
        float arcRadius = radius + arcOffset;

        for (int i = 0; i <= segments; i++)
        {
            float angle =
                startAngle + parryAngle * i / segments;

            float rad = angle * Mathf.Deg2Rad;

            float x = Mathf.Cos(rad) * arcRadius;
            float y = Mathf.Sin(rad) * arcRadius;

            directionLine.SetPosition(
                i, new Vector3(x, y, 0)
            );
        }
    }

    public float GetCurrentAngle()
    {
        return currentAngle;
    }

    public float GetParryAngle()
    {
        return parryAngle;
    }

    public float GetRadius()
    {
        return radius;
    }
}