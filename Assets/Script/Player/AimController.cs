using UnityEngine;

public class AimController : MonoBehaviour
{
    [SerializeField] private Transform _cameraPivot;
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private float _sensitivity = 0.1f;
    [SerializeField] private float _minPitch = -15f;
    [SerializeField] private float _maxPitch = 65f;
    private Vector2 _lookInput;
    private float _pitch;

    public Vector3 AimDirection => _cameraTransform != null
        ? _cameraTransform.forward
        : _cameraPivot != null ? _cameraPivot.forward : transform.forward;

    private void Awake()
    {
        if (_cameraTransform == null && Camera.main != null)
            _cameraTransform = Camera.main.transform;

        if (_cameraPivot == null)
        {
            var pivotObject = new GameObject("CameraPivot");
            _cameraPivot = pivotObject.transform;
            _cameraPivot.SetParent(transform, false);

            // Derive the view pivot from the character's configured collider dimensions.
            var characterController = GetComponent<CharacterController>();
            if (characterController != null)
                _cameraPivot.localPosition = characterController.center +
                    Vector3.up * (characterController.height * 0.5f);
        }

        if (_cameraTransform != null && _cameraTransform != _cameraPivot &&
            !_cameraTransform.IsChildOf(_cameraPivot))
        {
            Vector3 cameraPosition = _cameraTransform.position;
            Quaternion cameraRotation = _cameraTransform.rotation;
            _cameraTransform.SetParent(_cameraPivot, true);
            _cameraTransform.SetPositionAndRotation(cameraPosition, cameraRotation);
        }
    }

    public void SetLookInput(Vector2 input)
    {
        // Mouse delta is a per-event value; accumulate it until Update consumes it.
        _lookInput += input;
    }

    private void LateUpdate()
    {
        RotateCamera();
    }

    private void RotateCamera()
    {
        float mouseX = _lookInput.x * _sensitivity;
        float mouseY = _lookInput.y * _sensitivity;
        _lookInput = Vector2.zero;

        // Invert the horizontal input so dragging right turns the view right
        // with the current Input System mouse-delta binding.
        transform.Rotate(Vector3.up * -mouseX);

        // Positive mouse Y looks up; clamp the accumulated pitch.
        _pitch = Mathf.Clamp(_pitch - mouseY, _minPitch, _maxPitch);
        if (_cameraPivot != null)
            _cameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
    }
}
