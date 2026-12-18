using UnityEngine;
using UnityEngine.UI;

public class AttackIndicator : MonoBehaviour
{
    [Header("Attack Indicator UI")]
    [SerializeField] private GameObject bubbleRoot;
    [SerializeField] private Image attackImage;

    private void Awake()
    {
        // 게임 시작 시 말풍선과 공격 이미지 숨기기
        HideOrder();
    }

    // 공격 유형에 맞는 말풍선 표시
    public void ShowAttack(GameObject projectilePrefab)
    {
        if (projectilePrefab == null ||
            attackImage == null ||
            bubbleRoot == null)
        {
            return;
        }

        // 공격 프리팹 내부의 SpriteRenderer 탐색
        SpriteRenderer projectileRenderer =
            projectilePrefab.GetComponentInChildren<SpriteRenderer>(true);

        if (projectileRenderer == null ||
            projectileRenderer.sprite == null)
        {
            Debug.LogWarning("공격 프리팹의 이미지가 없습니다.");

            HideOrder();
            return;
        }

        // 공격 이미지, 색상 및 Material 설정
        attackImage.sprite = projectileRenderer.sprite;
        attackImage.color = projectileRenderer.color;
        attackImage.material = projectileRenderer.sharedMaterial;

        // 원본 이미지 비율 유지
        attackImage.preserveAspect = true;
        attackImage.enabled = true;

        // 말풍선 표시
        bubbleRoot.SetActive(true);

        // 공격 이미지 표시
        attackImage.gameObject.SetActive(true);
    }

    // 말풍선과 공격 이미지 숨기기
    public void HideOrder()
    {
        if (bubbleRoot != null)
        {
            bubbleRoot.SetActive(false);
        }

        if (attackImage != null)
        {
            attackImage.gameObject.SetActive(false);
        }
    }
}