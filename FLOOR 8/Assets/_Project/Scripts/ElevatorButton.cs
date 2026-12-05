using System.Collections;
using UnityEngine;

/// <summary>
/// Xử lý hiệu ứng nhìn vào nút (sáng lên) và bấm nút (lún nhẹ), sau đó báo về ElevatorController.
/// Dùng MaterialPropertyBlock để đổi màu riêng nút này mà không nhân bản Material tốn RAM.
/// </summary>
public class ElevatorButton : MonoBehaviour
{
    [Header("Tham chiếu (Tự tìm nếu để trống)")]
    [SerializeField] private ElevatorController elevator;
    [SerializeField] private Renderer buttonRenderer;

    [Header("Hiệu ứng Highlight & Bấm nút")]
    [SerializeField] private Color normalTint = Color.white;
    [SerializeField] private Color highlightTint = new Color(1.4f, 1.4f, 1.4f, 1f);
    [SerializeField] private float pressDepth = 0.025f;
    [SerializeField] private float pressDuration = 0.12f;

    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private MaterialPropertyBlock propBlock;
    private Color baseMaterialColor = Color.white;
    private Vector3 initialLocalPos;
    private Coroutine pressRoutine;
    private bool isHighlighted;

    private void Awake()
    {
        if (elevator == null)
            elevator = GetComponentInParent<ElevatorController>();

        if (buttonRenderer == null)
            buttonRenderer = GetComponent<Renderer>();

        initialLocalPos = transform.localPosition;
        propBlock = new MaterialPropertyBlock();

        // Đọc màu gốc hỗ trợ cả URP Lit (_BaseColor) lẫn shader cũ (_Color)
        if (buttonRenderer != null && buttonRenderer.sharedMaterial != null)
        {
            if (buttonRenderer.sharedMaterial.HasProperty(BaseColorId))
                baseMaterialColor = buttonRenderer.sharedMaterial.GetColor(BaseColorId);
            else if (buttonRenderer.sharedMaterial.HasProperty(ColorId))
                baseMaterialColor = buttonRenderer.sharedMaterial.GetColor(ColorId);
        }

        ApplyTint(normalTint);
    }

    /// <summary>
    /// Bật/tắt viền sáng khi tia Raycast của Player lia trúng hoặc rời khỏi nút.
    /// </summary>
    public void SetHighlighted(bool highlighted)
    {
        if (isHighlighted == highlighted) return;
        isHighlighted = highlighted;
        ApplyTint(highlighted ? highlightTint : normalTint);
    }

    /// <summary>
    /// Chạy hiệu ứng lún nút và gửi yêu cầu bấm tới ElevatorController.
    /// </summary>
    public void Press()
    {
        if (pressRoutine != null)
            StopCoroutine(pressRoutine);
        pressRoutine = StartCoroutine(PressAnimationRoutine());

        if (elevator != null)
            elevator.OnButtonPressed();
    }

    /// <summary>
    /// Áp dụng hệ số màu lên Renderer thông qua MaterialPropertyBlock.
    /// </summary>
    private void ApplyTint(Color multiplier)
    {
        if (buttonRenderer == null || propBlock == null) return;

        Color finalColor = baseMaterialColor * multiplier;
        buttonRenderer.GetPropertyBlock(propBlock);
        propBlock.SetColor(BaseColorId, finalColor);
        propBlock.SetColor(ColorId, finalColor);
        buttonRenderer.SetPropertyBlock(propBlock);
    }

    /// <summary>
    /// Đẩy nút lún vào tường theo trục +X trong thời gian ngắn rồi trả về vị trí ban đầu.
    /// </summary>
    private IEnumerator PressAnimationRoutine()
    {
        Vector3 pressedPos = initialLocalPos + Vector3.right * pressDepth;
        transform.localPosition = pressedPos;
        yield return new WaitForSeconds(pressDuration);
        transform.localPosition = initialLocalPos;
        pressRoutine = null;
    }
}
