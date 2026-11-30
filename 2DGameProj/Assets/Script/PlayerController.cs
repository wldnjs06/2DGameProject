using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;

    public Transform GetCenterPoint()
    {
        //캐릭터(플레이어, 적)으 기준점
        return centerPoint;
    }
}