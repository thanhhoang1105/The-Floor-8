using System;
using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Điều khiển chung cho cả 2 thang máy (NORMAL và ANOMALY) từ cùng 1 Prefab:
/// trượt 2 cánh cửa, bật/tắt tường chặn lối ra, theo dõi vùng cabin/ExitLine và cập nhật màn hình LED.
/// </summary>
public class ElevatorController : MonoBehaviour
{
    [Header("Loại thang máy")]
    [SerializeField] private bool isAnomalyElevator = true;

    [Header("Biển màu trên cửa")]
    [SerializeField] private Renderer signRenderer;
    [SerializeField] private Material redMaterial;
    [SerializeField] private Material greenMaterial;

    [Header("Cửa & Chặn lối ra")]
    [SerializeField] private Transform doorLeft;
    [SerializeField] private Transform doorRight;
    [SerializeField] private Collider doorBlocker;
    [SerializeField] private float doorOpenOffsetX = 0.7f;
    [SerializeField] private float doorSpeed = 0.5f;
    [SerializeField] private bool openOnStart = true;

    [Header("Vùng kiểm tra & Spawn")]
    [SerializeField] private ZoneProbe triggerZone;
    [SerializeField] private ZoneProbe exitLine;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private TMP_Text ledText;

    [Header("Test độc lập (khi chưa có GameManager)")]
    [SerializeField] private float standaloneTravelTime = 1.5f;

    private Vector3 doorLeftClosedPos;
    private Vector3 doorRightClosedPos;
    private Coroutine activeRoutine;
    private int standaloneTestFloor = 0;

    public bool IsAnomalyElevator => isAnomalyElevator;
    public bool IsBusy { get; private set; }
    public bool HasLeftElevator { get; private set; } = true;
    public bool IsPlayerInsideCabin => triggerZone != null && triggerZone.IsPlayerInside;
    public Transform SpawnPoint => spawnPoint;

    /// <summary>
    /// Bước 3 GameManager sẽ gắn vào 2 sự kiện/hàm kiểm tra này.
    /// </summary>
    public Func<ElevatorController, bool> CanSubmitOverride { get; set; }
    public event Action<ElevatorController> OnSubmitRequested;

    // Tự đổi màu biển hiệu ngay trong Editor khi tích/bỏ tích Is Anomaly Elevator
    private void OnValidate()
    {
        ApplySignMaterial();
    }

    private void Awake()
    {
        // Lưu tọa độ đóng cửa chuẩn từ Prefab để tính vị trí mở cửa chính xác
        if (doorLeft != null) doorLeftClosedPos = doorLeft.localPosition;
        if (doorRight != null) doorRightClosedPos = doorRight.localPosition;
        ApplySignMaterial();
    }

    private void OnEnable()
    {
        if (exitLine != null)
            exitLine.OnPlayerEntered += HandleExitLineCrossed;
    }

    private void OnDisable()
    {
        if (exitLine != null)
            exitLine.OnPlayerEntered -= HandleExitLineCrossed;
    }

    private void Start()
    {
        SetDoorsInstant(openOnStart);
        UpdateLedDefault();
    }

    /// <summary>
    /// Cập nhật Material cho biển màu trên cửa theo loại thang (Đỏ = ANOMALY, Xanh = NORMAL).
    /// </summary>
    public void ApplySignMaterial()
    {
        if (signRenderer == null) return;
        Material targetMat = isAnomalyElevator ? redMaterial : greenMaterial;
        if (targetMat != null)
            signRenderer.sharedMaterial = targetMat;
    }

    /// <summary>
    /// Kiểm tra nhanh nút có hợp lệ để bấm ở thời điểm hiện tại hay không.
    /// </summary>
    public bool CanPressButton()
    {
        if (IsBusy) return false;
        if (!IsPlayerInsideCabin) return false;

        if (CanSubmitOverride != null)
            return CanSubmitOverride.Invoke(this);

        return HasLeftElevator;
    }

    /// <summary>
    /// Xử lý khi người chơi bấm nút: kiểm tra điều kiện cabin/luật game, rồi chạy chuyển tầng hoặc ủy quyền cho GameManager.
    /// </summary>
    public bool OnButtonPressed()
    {
        if (IsBusy) return false;

        if (!IsPlayerInsideCabin)
        {
            SetLedText("STEP INSIDE");
            return false;
        }

        if (CanSubmitOverride != null)
        {
            if (!CanSubmitOverride.Invoke(this))
                return false;

            OnSubmitRequested?.Invoke(this);
            return true;
        }

        if (!HasLeftElevator)
        {
            SetLedText("STEP OUT FIRST");
            return false;
        }

        // Chạy chu trình đóng/mở test ngay ở Bước 2 khi chưa có GameManager
        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(StandaloneCycleRoutine());
        return true;
    }

    /// <summary>
    /// Bật Collider chặn cửa ngay lập tức rồi trượt 2 cánh cửa khép kín để che quá trình reset tầng.
    /// </summary>
    public IEnumerator CloseDoorsRoutine()
    {
        IsBusy = true;
        if (doorBlocker != null)
            doorBlocker.enabled = true;

        yield return MoveDoorsRoutine(doorLeftClosedPos, doorRightClosedPos);
    }

    /// <summary>
    /// Trượt mở 2 cánh cửa, tắt Collider chặn lối ra và áp dụng khóa chống bấm lặp nếu cần.
    /// </summary>
    public IEnumerator OpenDoorsRoutine(bool requireStepOut = true)
    {
        Vector3 leftOpen = doorLeftClosedPos + Vector3.left * doorOpenOffsetX;
        Vector3 rightOpen = doorRightClosedPos + Vector3.right * doorOpenOffsetX;

        yield return MoveDoorsRoutine(leftOpen, rightOpen);

        if (doorBlocker != null)
            doorBlocker.enabled = false;

        HasLeftElevator = !requireStepOut;
        IsBusy = false;
        UpdateLedDefault();
    }

    /// <summary>
    /// Đặt ngay trạng thái mở/đóng cửa không qua animation (dùng khi khởi tạo hoặc ResetGame).
    /// </summary>
    public void SetDoorsInstant(bool open)
    {
        if (doorLeft != null)
        {
            doorLeft.localPosition = open
                ? doorLeftClosedPos + Vector3.left * doorOpenOffsetX
                : doorLeftClosedPos;
        }

        if (doorRight != null)
        {
            doorRight.localPosition = open
                ? doorRightClosedPos + Vector3.right * doorOpenOffsetX
                : doorRightClosedPos;
        }

        if (doorBlocker != null)
            doorBlocker.enabled = !open;
    }

    public void SetHasLeftElevator(bool value)
    {
        HasLeftElevator = value;
        UpdateLedDefault();
    }

    public void SetLedText(string message)
    {
        if (ledText != null)
            ledText.text = message;
    }

    /// <summary>
    /// Chu trình đóng/mở thử nghiệm khi chưa gắn GameManager ở Bước 2.
    /// </summary>
    private IEnumerator StandaloneCycleRoutine()
    {
        SetLedText("MOVING...");
        yield return CloseDoorsRoutine();

        standaloneTestFloor++;
        yield return new WaitForSeconds(standaloneTravelTime);

        yield return OpenDoorsRoutine(requireStepOut: true);
        activeRoutine = null;
    }

    /// <summary>
    /// Di chuyển mượt 2 cánh cửa trượt về vị trí đích theo tốc độ đều mỗi frame.
    /// </summary>
    private IEnumerator MoveDoorsRoutine(Vector3 targetLeft, Vector3 targetRight)
    {
        if (doorLeft == null || doorRight == null)
            yield break;

        while (Vector3.Distance(doorLeft.localPosition, targetLeft) > 0.001f ||
               Vector3.Distance(doorRight.localPosition, targetRight) > 0.001f)
        {
            float step = doorSpeed * Time.deltaTime;
            doorLeft.localPosition = Vector3.MoveTowards(doorLeft.localPosition, targetLeft, step);
            doorRight.localPosition = Vector3.MoveTowards(doorRight.localPosition, targetRight, step);
            yield return null;
        }

        doorLeft.localPosition = targetLeft;
        doorRight.localPosition = targetRight;
    }

    /// <summary>
    /// Mở khóa lại nút thang khi người chơi bước qua vạch ExitLine 1 m ra ngoài hành lang.
    /// </summary>
    private void HandleExitLineCrossed()
    {
        // Người chơi vừa đi qua vạch ExitLine (từ trong ra ngoài hành lang)
        if (!HasLeftElevator && !IsPlayerInsideCabin)
        {
            HasLeftElevator = true;
            UpdateLedDefault();
        }
    }

    private void UpdateLedDefault()
    {
        if (OnSubmitRequested != null) return;

        string label = isAnomalyElevator ? "ANOMALY" : "NORMAL";
        if (!HasLeftElevator)
            SetLedText($"FLOOR {standaloneTestFloor}\nSTEP OUT FIRST");
        else
            SetLedText($"FLOOR {standaloneTestFloor}\n[{label}] READY");
    }
}
