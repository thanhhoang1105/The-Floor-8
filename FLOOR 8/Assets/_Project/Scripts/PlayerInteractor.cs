using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Bắn Physics.Raycast từ tâm Camera theo LayerMask để nhận diện nút thang máy,
/// phóng to Crosshair, hiện gợi ý [E] / Click và lắng nghe thao tác Interact.
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    [Header("Tham chiếu (Kéo thả trong Inspector)")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private RectTransform crosshairRect;
    [SerializeField] private GameObject promptObject;

    [Header("Thông số Raycast & Crosshair")]
    [SerializeField] private float interactDistance = 2.0f;
    [SerializeField] private LayerMask interactableLayer;
    [SerializeField] private float normalCrosshairScale = 1.0f;
    [SerializeField] private float hoverCrosshairScale = 1.3f;

    private InputAction interactAction;
    private ElevatorButton currentButton;

    public bool CanInteract { get; set; } = true;

    private void Awake()
    {
        InputActionMap playerMap = inputActions.FindActionMap("Player", true);
        interactAction = playerMap.FindAction("Interact", true);
    }

    private void OnEnable()
    {
        if (interactAction != null)
        {
            interactAction.Enable();
            interactAction.performed += OnInteractPerformed;
        }
    }

    private void OnDisable()
    {
        if (interactAction != null)
        {
            interactAction.performed -= OnInteractPerformed;
            interactAction.Disable();
        }

        ClearHover();
    }

    private void Start()
    {
        SetHoverVisual(false);
    }

    private void Update()
    {
        if (!CanInteract || Cursor.lockState != CursorLockMode.Locked || cameraTransform == null)
        {
            ClearHover();
            return;
        }

        ElevatorButton hitButton = null;
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactableLayer))
            hitButton = hit.collider.GetComponent<ElevatorButton>();

        if (hitButton != currentButton)
        {
            if (currentButton != null)
                currentButton.SetHighlighted(false);

            currentButton = hitButton;

            if (currentButton != null)
                currentButton.SetHighlighted(true);

            SetHoverVisual(currentButton != null);
        }
    }

    /// <summary>
    /// Kích hoạt bấm nút hiện tại khi người chơi nhấn E hoặc Click chuột trái.
    /// </summary>
    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (!CanInteract || Cursor.lockState != CursorLockMode.Locked)
            return;

        if (currentButton != null)
            currentButton.Press();
    }

    /// <summary>
    /// Tắt trạng thái highlight nút và khôi phục Crosshair khi không nhìn vào nút hoặc bị khóa tương tác.
    /// </summary>
    private void ClearHover()
    {
        if (currentButton != null)
        {
            currentButton.SetHighlighted(false);
            currentButton = null;
        }

        SetHoverVisual(false);
    }

    /// <summary>
    /// Phóng to/thu nhỏ Crosshair và ẩn/hiện dòng gợi ý tương tác.
    /// </summary>
    private void SetHoverVisual(bool hovering)
    {
        if (crosshairRect != null)
        {
            float s = hovering ? hoverCrosshairScale : normalCrosshairScale;
            crosshairRect.localScale = new Vector3(s, s, 1f);
        }

        if (promptObject != null)
            promptObject.SetActive(hovering);
    }
}
