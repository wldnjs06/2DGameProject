using UnityEngine;
using TMPro;

public class GameResultUI : MonoBehaviour
{
    [Header("Game References")]
    [SerializeField] private AttackManager attackManager;

    [Header("Result UI")]
    [SerializeField] private TMP_Text resultText;

    [Header("Result Color Settings")]
    [SerializeField] private Color gameOverColor =
        new Color(1f, 0.25f, 0.25f);

    [SerializeField] private Color gameClearColor =
        new Color(1f, 0.84f, 0.3f);

    // 결과 중복 출력 방지
    private bool isResultDisplayed = false;

    private void Awake()
    {
        // 게임 시작 시 결과 텍스트 숨기기
        if (resultText != null)
        {
            resultText.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        // AttackManager 자동 탐색
        if (attackManager == null)
        {
            attackManager =
                FindFirstObjectByType<AttackManager>();
        }
    }

    private void LateUpdate()
    {
        if (attackManager == null ||
            resultText == null ||
            isResultDisplayed)
        {
            return;
        }

        // 게임 진행 중에는 결과를 표시하지 않음
        if (!attackManager.IsGameOver)
            return;

        // 게임 종료 결과 확인
        if (attackManager.IsVictory)
        {
            ShowGameClear();
        }
        else
        {
            ShowGameOver();
        }

        isResultDisplayed = true;
    }

    // 게임 오버 출력
    private void ShowGameOver()
    {
        resultText.text = "GAME OVER";
        resultText.color = gameOverColor;

        resultText.gameObject.SetActive(true);
    }

    // 게임 클리어 출력
    private void ShowGameClear()
    {
        resultText.text = "GAME CLEAR";
        resultText.color = gameClearColor;

        resultText.gameObject.SetActive(true);
    }
}