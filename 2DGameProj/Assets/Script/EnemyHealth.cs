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

    private int currentHealth;
    private Coroutine hideHealthBarCoroutine;

    public int CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0;

    private void Awake()
    {
        // 체력바 자동 연결
        FindHealthUI();

        // 체력 초기화
        currentHealth = maxHealth;

        UpdateHealthBar();

        // 게임 시작 시 체력바 숨기기
        HideHealthBar();
    }

    // ========================================
    // 체력바 객체 자동 탐색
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

        // 비활성화된 체력바도 탐색
        if (healthBar == null && healthCanvas != null)
        {
            healthBar =
                healthCanvas.GetComponentInChildren<Slider>(true);
        }

        // Slider를 통해 HealthCanvas 탐색
        if (healthCanvas == null && healthBar != null)
        {
            Canvas canvas =
                healthBar.GetComponentInParent<Canvas>(true);

            if (canvas != null)
            {
                healthCanvas = canvas.gameObject;
            }
        }

        // 체력바 연결 오류 확인
        if (healthCanvas == null || healthBar == null)
        {
            Debug.LogWarning(name + ": 체력바 연결 오류");
        }

        // 적 객체 전체를 비활성화하는 실수 방지
        if (healthCanvas == gameObject)
        {
            Debug.LogError(name + ": HealthCanvas 연결 오류");
            healthCanvas = null;
        }
    }

    // ========================================
    // 피격 처리
    // ========================================

    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0)
            return;

        currentHealth = Mathf.Max(
            0,
            currentHealth - damage
        );

        // 체력바 수치 갱신
        UpdateHealthBar();

        Debug.Log(name + " HP: " + currentHealth);

        // 사망 처리
        if (IsDead)
        {
            Die();
            return;
        }

        // 피격당했을 때만 체력바 표시
        ShowHealthBar();
    }

    // ========================================
    // 적 사망 처리
    // ========================================

    private void Die()
    {
        Debug.Log(name + " 사망");

        // 체력바 숨기기
        HideHealthBar();

        // 다음 라운드에서 재사용할 수 있도록 비활성화
        gameObject.SetActive(false);
    }

    // ========================================
    // 라운드 시작 시 체력 초기화
    // ========================================

    public void ResetHealth()
    {
        FindHealthUI();

        currentHealth = maxHealth;

        // 적 부활
        gameObject.SetActive(true);

        // 체력바 수치 초기화
        UpdateHealthBar();

        // 라운드 시작 시 체력바 숨기기
        HideHealthBar();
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

        // 기존 숨김 타이머 중단
        if (hideHealthBarCoroutine != null)
        {
            StopCoroutine(hideHealthBarCoroutine);
            hideHealthBarCoroutine = null;
        }

        // 체력바 활성화
        healthCanvas.SetActive(true);

        // Slider 활성화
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
    // 일정 시간 후 체력바 숨기기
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