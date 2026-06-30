using UnityEngine;

/// <summary>
/// Handles the prototype player's basic movement lock state, keyboard movement, and mouse look using Unity's Old Input API.
/// </summary>
public class UE_PlayerController : MonoBehaviour
{
    private const float FullCircleAngle = 360f;
    private const float HalfCircleAngle = 180f;

    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private float _moveSpeed = 4f;
    [SerializeField] private float _lookSensitivity = 2f;
    [SerializeField] private float _minPitch = -70f;
    [SerializeField] private float _maxPitch = 70f;
    [SerializeField] private bool _attachCameraToPlayerOnStart = true;
    [SerializeField] private Vector3 _cameraLocalPosition = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private bool _usePerspectiveCameraOnStart = true;
    [SerializeField] private float _cameraFieldOfView = 65f;
    [SerializeField] private bool _lockCursorOnPlay = true;
    [SerializeField] private float _jumpHeight = 1.2f;
    [SerializeField] private float _gravity = -18f;
    [SerializeField] private float _groundedStickForce = -2f;

    private bool _isMovementEnabled = true;
    private float _cameraPitch;
    private float _verticalVelocity;

    /// <summary>
    /// Initializes camera pitch from the assigned camera so mouse look starts from the current scene rotation.
    /// </summary>
    private void Start()
    {
        if (_cameraTransform == null && Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
        }

        if (_characterController == null)
        {
            _characterController = GetComponent<CharacterController>();
        }

        if (_cameraTransform != null)
        {
            if (_attachCameraToPlayerOnStart)
            {
                _cameraTransform.SetParent(transform, false);
                _cameraTransform.localPosition = _cameraLocalPosition;
                _cameraTransform.localRotation = Quaternion.identity;
            }

            Camera playerCamera = _cameraTransform.GetComponent<Camera>();
            if (_usePerspectiveCameraOnStart && playerCamera != null)
            {
                playerCamera.orthographic = false;
                playerCamera.fieldOfView = _cameraFieldOfView;
            }

            _cameraPitch = NormalizePitch(_cameraTransform.localEulerAngles.x);
        }

        if (_lockCursorOnPlay)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    /// <summary>
    /// Processes per-frame movement and look input only when player movement is enabled.
    /// </summary>
    private void Update()
    {
        if (!_isMovementEnabled)
        {
            return;
        }

        HandleLookInput();
        HandleMoveInput();
    }

    /// <summary>
    /// Enables or disables player movement and camera look without consuming or changing unrelated UI input.
    /// </summary>
    public void SetMovementEnabled(bool isEnabled)
    {
        _isMovementEnabled = isEnabled;
    }

    /// <summary>
    /// Rotates the player yaw and camera pitch from mouse delta values supplied by the Old Input axes.
    /// </summary>
    private void HandleLookInput()
    {
        if (_cameraTransform == null)
        {
            return;
        }

        float mouseX = Input.GetAxis("Mouse X") * _lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _lookSensitivity;

        transform.Rotate(Vector3.up, mouseX, Space.Self);

        _cameraPitch = Mathf.Clamp(_cameraPitch - mouseY, _minPitch, _maxPitch);
        _cameraTransform.localRotation = Quaternion.Euler(_cameraPitch, 0f, 0f);
    }

    /// <summary>
    /// Moves the player from raw Horizontal and Vertical axes so input-free frames stop immediately without sliding.
    /// </summary>
    private void HandleMoveInput()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");
        float verticalInput = Input.GetAxisRaw("Vertical");
        horizontalInput += GetKeyboardAxis(KeyCode.A, KeyCode.D);
        verticalInput += GetKeyboardAxis(KeyCode.S, KeyCode.W);
        Vector3 moveInput = new Vector3(horizontalInput, 0f, verticalInput);

        if (moveInput.sqrMagnitude > 1f)
        {
            moveInput.Normalize();
        }

        Vector3 worldMove = transform.TransformDirection(moveInput) * _moveSpeed * Time.deltaTime;

        if (_characterController != null)
        {
            UpdateVerticalVelocity();
            worldMove.y = _verticalVelocity * Time.deltaTime;
            _characterController.Move(worldMove);
            return;
        }

        transform.position += worldMove;
    }

    /// <summary>
    /// Applies gravity and spacebar jump velocity for CharacterController movement.
    /// </summary>
    private void UpdateVerticalVelocity()
    {
        if (_characterController.isGrounded && _verticalVelocity < 0f)
        {
            _verticalVelocity = _groundedStickForce;
        }

        if (_characterController.isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            _verticalVelocity = Mathf.Sqrt(_jumpHeight * -2f * _gravity);
        }

        _verticalVelocity += _gravity * Time.deltaTime;
    }

    /// <summary>
    /// Reads direct WASD key state as an Old Input fallback when axis values are not updating in the Game view.
    /// </summary>
    private float GetKeyboardAxis(KeyCode negativeKey, KeyCode positiveKey)
    {
        float axis = 0f;

        if (Input.GetKey(negativeKey))
        {
            axis -= 1f;
        }

        if (Input.GetKey(positiveKey))
        {
            axis += 1f;
        }

        return axis;
    }

    /// <summary>
    /// Converts Unity's unsigned Euler pitch into a signed angle for clamped mouse look calculations.
    /// </summary>
    private float NormalizePitch(float pitch)
    {
        if (pitch > HalfCircleAngle)
        {
            return pitch - FullCircleAngle;
        }

        return pitch;
    }
}
