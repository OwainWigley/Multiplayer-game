using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using System;

public class Button : NetworkBehaviour
{
    [SerializeField] private GameObject canvas;

    public static event Action CompletionRewardReceived;

    private bool completionRewardSent;

    private readonly Dictionary<ulong, int> playersInRange = new Dictionary<ulong, int>();

    private readonly NetworkVariable<float> completion = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private readonly NetworkVariable<bool> anyoneInRange = new NetworkVariable<bool>(
        false,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server);

    private CompletionCanvas completionCanvas;
    private int localPlayerColliderCount;

    private void Awake()
    {
        if (canvas != null)
            completionCanvas = canvas.GetComponent<CompletionCanvas>();
    }

    public override void OnNetworkSpawn()
    {
        completion.OnValueChanged += OnCompletionChanged;
        anyoneInRange.OnValueChanged += OnAnyoneInRangeChanged;

        UpdateCompletionDisplay(completion.Value);

        if (canvas != null)
            canvas.SetActive(anyoneInRange.Value);
    }

    public override void OnNetworkDespawn()
    {
        completion.OnValueChanged -= OnCompletionChanged;
        anyoneInRange.OnValueChanged -= OnAnyoneInRangeChanged;
    }

    private void Update()
    {
        if (localPlayerColliderCount > 0 && Input.GetKeyDown(KeyCode.E))
            AddCompletionServerRpc();
    }

    private void OnTriggerEnter(Collider other)
    {
        NetworkObject player = GetPlayerNetworkObject(other);

        if (player == null)
            return;

        if (IsServer)
        {
            playersInRange.TryGetValue(player.OwnerClientId, out int count);
            playersInRange[player.OwnerClientId] = count + 1;
            anyoneInRange.Value = true;
        }

        if (player.IsOwner)
            localPlayerColliderCount++;
    }

    private void OnTriggerExit(Collider other)
    {
        NetworkObject player = GetPlayerNetworkObject(other);

        if (player == null)
            return;

        if (IsServer && playersInRange.TryGetValue(player.OwnerClientId, out int count))
        {
            if (count <= 1)
                playersInRange.Remove(player.OwnerClientId);
            else
                playersInRange[player.OwnerClientId] = count - 1;

            anyoneInRange.Value = playersInRange.Count > 0;
        }

        if (player.IsOwner)
            localPlayerColliderCount = Mathf.Max(0, localPlayerColliderCount - 1);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    public void AddCompletionServerRpc(RpcParams rpcParams = default)
    {
        ulong senderClientId = rpcParams.Receive.SenderClientId;

        if (!playersInRange.ContainsKey(senderClientId) || completionRewardSent)
            return;

        completion.Value = Mathf.Min(100f, completion.Value + 0.005f);

        if (completion.Value >= 100f)
        {
            completionRewardSent = true;
            CompletionRewardRpc();
        }
    }

    [Rpc(SendTo.Everyone)]
    private void CompletionRewardRpc()
    {
        CompletionRewardReceived?.Invoke();
    }

    private void OnCompletionChanged(float previousValue, float newValue)
    {
        UpdateCompletionDisplay(newValue);
    }

    private void OnAnyoneInRangeChanged(bool previousValue, bool newValue)
    {
        if (canvas != null)
            canvas.SetActive(newValue);
    }

    private void UpdateCompletionDisplay(float value)
    {
        if (completionCanvas != null)
            completionCanvas.SetPercentagePoints(value);
    }

    private static NetworkObject GetPlayerNetworkObject(Collider other)
    {
        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (player == null || (!other.CompareTag("Player") && !player.CompareTag("Player")))
            return null;

        return player;
    }
}