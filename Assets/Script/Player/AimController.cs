using UnityEngine;

public class AimController : MonoBehaviour
{
    [SerializeField] private Transform _cameraTransform;

    public Vector3 AimDirection => _cameraTransform.forward;
}
