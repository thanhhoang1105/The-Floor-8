using System;
using UnityEngine;

/// <summary>
/// Cảm biến vùng bằng BoxCollider.bounds.Contains mỗi frame thay cho OnTriggerEnter/Exit.
/// Tránh lỗi kẹt trạng thái khi CharacterController bị tắt/bật lúc dịch chuyển.
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class ZoneProbe : MonoBehaviour
{
    [Header("Tham chiếu (Để trống sẽ tự tìm Tag 'Player')")]
    [SerializeField] private Transform playerTransform;

    private BoxCollider zoneCollider;

    public bool IsPlayerInside { get; private set; }

    public event Action OnPlayerEntered;
    public event Action OnPlayerExited;

    private void Awake()
    {
        zoneCollider = GetComponent<BoxCollider>();
        zoneCollider.isTrigger = true; // Không cản bước đi của CharacterController
        EnsurePlayerReference();
    }

    private void Start()
    {
        RefreshNow();
    }

    private void Update()
    {
        RefreshNow();
    }

    /// <summary>
    /// Kiểm tra trực tiếp bằng bounds.Contains mỗi frame để không bị kẹt sự kiện khi Teleport.
    /// </summary>
    public void RefreshNow()
    {
        if (!EnsurePlayerReference() || zoneCollider == null)
            return;

        bool insideNow = zoneCollider.bounds.Contains(playerTransform.position);
        if (insideNow == IsPlayerInside)
            return;

        IsPlayerInside = insideNow;
        if (IsPlayerInside)
            OnPlayerEntered?.Invoke();
        else
            OnPlayerExited?.Invoke();
    }

    /// <summary>
    /// Tìm lại Player theo Tag nếu chưa được gán thủ công trong Inspector.
    /// </summary>
    private bool EnsurePlayerReference()
    {
        if (playerTransform != null)
            return true;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            return true;
        }

        return false;
    }
}
