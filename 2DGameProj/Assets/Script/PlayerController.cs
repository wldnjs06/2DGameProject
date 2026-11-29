using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Transform centerPoint;

    public Transform GetCenterPoint()
    {
        return centerPoint;
    }
}