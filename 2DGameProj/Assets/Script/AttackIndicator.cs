using UnityEngine;

public class AttackIndicator : MonoBehaviour
{
    [SerializeField] private GameObject attackBubble;

    private void Awake()
    {
        HideOrder();
    }

    public void ShowAttack()
    {
        if (attackBubble == null)
        {
            Debug.LogError(name + ": Canvas 연결 안 됨");
            return;
        }

        attackBubble.SetActive(true);

        Debug.Log(name + ": 말풍선 활성화");
    }

    public void HideOrder()
    {
        if (attackBubble != null)
        {
            attackBubble.SetActive(false);
        }
    }
}