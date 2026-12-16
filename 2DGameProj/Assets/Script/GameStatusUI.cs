using UnityEngine;
using TMPro;

public class GameStatusUI : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private AttackManager attackManager;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Status Text")]
    [SerializeField] private TMP_Text roundText;
    [SerializeField] private TMP_Text phaseText;
    [SerializeField] private TMP_Text enemyText;
    [SerializeField] private TMP_Text healthText;

    [Header("Health Color Settings")]
    [SerializeField] private Color normalHealthColor =
        new Color(0.44f, 0.88f, 0.5f);

    [SerializeField] private Color warningHealthColor =
        Color.yellow;

    [SerializeField] private Color dangerHealthColor =
        Color.red;

    private void Start()
    {
        // 객체가 연결되지 않은 경우 자동 탐색
        if (attackManager == null)
        {
            attackManager =
                FindFirstObjectByType<AttackManager>();
        }

        if (playerHealth == null)
        {
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();
        }

        UpdateStatusUI();
    }

    private void LateUpdate()
    {
        // 게임 진행 상태를 UI에 반영
        UpdateStatusUI();
    }

    // 전체 상태 UI 갱신
    private void UpdateStatusUI()
    {
        UpdateRoundText();
        UpdatePhaseText();
        UpdateEnemyText();
        UpdateHealthText();
    }

    // 현재 라운드 표시
    private void UpdateRoundText()
    {
        if (attackManager == null || roundText == null)
            return;

        roundText.text =
            $"ROUND {attackManager.CurrentRound:D2} / " +
            $"{attackManager.MaxRound:D2}";
    }

    // 현재 페이즈 표시
    private void UpdatePhaseText()
    {
        if (attackManager == null || phaseText == null)
            return;

        phaseText.text =
            $"PHASE {attackManager.CurrentPhase:D2}";
    }

    // 남은 적의 수 표시
    private void UpdateEnemyText()
    {
        if (attackManager == null || enemyText == null)
            return;

        int remainingEnemies =
            attackManager.GetRemainingEnemyCount();

        int totalEnemies =
            attackManager.TotalEnemies;

        enemyText.text =
            $"ENEMY {remainingEnemies:D2} / {totalEnemies:D2}";
    }

    // 플레이어의 남은 체력 표시
    private void UpdateHealthText()
    {
        if (playerHealth == null || healthText == null)
            return;

        int currentHealth = playerHealth.CurrentHealth;
        int maxHealth = playerHealth.MaxHealth;

        healthText.text =
            $"HP {currentHealth:D2} / {maxHealth:D2}";

        // 남은 체력 비율 계산
        float healthRatio = maxHealth > 0
            ? (float)currentHealth / maxHealth
            : 0f;

        // 체력에 따른 텍스트 색상 변경
        if (healthRatio <= 0.3f)
        {
            healthText.color = dangerHealthColor;
        }
        else if (healthRatio <= 0.6f)
        {
            healthText.color = warningHealthColor;
        }
        else
        {
            healthText.color = normalHealthColor;
        }
    }
}