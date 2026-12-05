using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Điều khiển di chuyển góc nhìn thứ nhất (FPS) bằng CharacterController và New Input System.
/// Không dùng Jump/Sprint/Crouch để giữ nhịp quan sát ổn định theo GDD.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Tham chiếu (Kéo thả trong Inspector)")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Transform cameraTransform;

    [Header("Thông số di chuyển & chuột")]
    [SerializeField] private float moveSpeed = 3.2f;          // Tốc độ đi bộ (m/s) theo GDD v1.4
    [SerializeField] private float mouseSensitivity = 0.15f;  // Độ nhạy chuột cho New Input System
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float maxPitchAngle = 80f;       // Giới hạn ngẩng/cúi đầu

    private CharacterController controller;
    private InputAction moveAction;
    private InputAction lookAction;

    private float pitch = 0f;       // Góc nhìn lên/xuống của camera
    private float verticalVelocity; // Vận tốc rơi để luôn bám sàn

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        // Lấy Action Map "Player" từ file InputSystem_Actions
        InputActionMap playerMap = inputActions.FindActionMap("Player", true);
        moveAction = playerMap.FindAction("Move", true);
        lookAction = playerMap.FindAction("Look", true);
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        lookAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        lookAction?.Disable();
    }

    private void Start()
    {
        SetCursorLocked(true);
    }

    private void Update()
    {
        HandleLook();
        HandleMove();
    }

    /// <summary>
    /// Xoay ngang thân nhân vật và xoay dọc Camera trong giới hạn pitch để tránh lộn cổ.
    /// </summary>
    private void HandleLook()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // Pointer delta đã là độ lệch mỗi frame, KHÔNG nhân Time.deltaTime
        Vector2 lookInput = lookAction.ReadValue<Vector2>();
        float mouseX = lookInput.x * mouseSensitivity;
        float mouseY = lookInput.y * mouseSensitivity;

        // Xoay ngang: xoay cả thân Player
        transform.Rotate(Vector3.up * mouseX);

        // Xoay dọc: chỉ xoay Camera và kẹp trong [-80, +80] độ
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -maxPitchAngle, maxPitchAngle);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    /// <summary>
    /// Đọc input WASD để di chuyển ngang và áp dụng trọng lực giữ nhân vật bám sàn.
    /// </summary>
    private void HandleMove()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        // Di chuyển theo hướng Player đang nhìn
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        if (move.sqrMagnitude > 1f)
            move.Normalize(); // Tránh đi chéo bị nhanh hơn đi thẳng

        // Trọng lực để nhân vật luôn bám mặt sàn
        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;
        else
            verticalVelocity += gravity * Time.deltaTime;

        Vector3 velocity = move * moveSpeed + Vector3.up * verticalVelocity;
        controller.Move(velocity * Time.deltaTime);
    }

    /// <summary>
    /// Khóa con trỏ chuột khi chơi và mở khóa khi vào Menu hoặc Pause.
    /// </summary>
    public void SetCursorLocked(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    /// <summary>
    /// Cập nhật độ nhạy chuột từ thanh trượt Settings.
    /// </summary>
    public void SetMouseSensitivity(float value)
    {
        mouseSensitivity = value;
    }

    /// <summary>
    /// Dịch chuyển tức thời (rớt về Tầng 0 hoặc ResetGame).
    /// Bắt buộc tắt CharacterController trước khi đổi transform vì Unity sẽ ghi đè vị trí nếu để bật.
    /// </summary>
    public void Teleport(Transform targetSpawn)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(targetSpawn.position, targetSpawn.rotation);
        pitch = 0f;
        verticalVelocity = 0f;
        cameraTransform.localRotation = Quaternion.identity;
        controller.enabled = true;
    }
}