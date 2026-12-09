using UnityEngine;

public class CharacterMotor : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _jumpHeight = 2f;
    [SerializeField] private float _gravity = -20f;

    private CharacterController _characterController;

    private Vector2 _moveInput;
    private float _verticalVelocity;
    private bool _jumpRequested;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void SetMoveInput(Vector2 input)
    {
        _moveInput = Vector2.ClampMagnitude(input, 1f);
    }

    public void Jump()
    {
        _jumpRequested = true;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        if (_characterController.isGrounded)
        {
            if (_verticalVelocity < 0f)
            {
                _verticalVelocity = -2f;
            }

            if (_jumpRequested)
            {
                _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
            }
        }

        _jumpRequested = false;

        _verticalVelocity += _gravity * Time.deltaTime;

        Vector3 moveDirection = transform.right * _moveInput.x + transform.forward * _moveInput.y;

        Vector3 velocity = moveDirection * _moveSpeed + Vector3.up * _verticalVelocity;
        _characterController.Move(velocity * Time.deltaTime);
    }
}
