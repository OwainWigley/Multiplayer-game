using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class OtherButton : NetworkBehaviour
{
    public static event Action RewardReceived;

    private readonly Dictionary<ulong, int> playersInRange = new Dictionary<ulong, int>();

    private int localPlayerColliderCount;
    private bool buttonUsed;

    private void Update()
    {
        if (localPlayerColliderCount > 0 && Input.GetKeyDown(KeyCode.E))
            PressButtonServerRpc();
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
        }

        if (player.IsOwner)
            localPlayerColliderCount = Mathf.Max(0, localPlayerColliderCount - 1);
    }

    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Everyone)]
    private void PressButtonServerRpc(RpcParams rpcParams = default)
    {
        ulong pressingClientId = rpcParams.Receive.SenderClientId;

        if (buttonUsed || !playersInRange.ContainsKey(pressingClientId))
            return;

        if (NetworkManager.ConnectedClientsIds.Count != 2)
            return;

        bool foundOtherPlayer = false;
        ulong otherClientId = 0;

        foreach (ulong clientId in NetworkManager.ConnectedClientsIds)
        {
            if (clientId == pressingClientId)
                continue;

            otherClientId = clientId;
            foundOtherPlayer = true;
            break;
        }

        if (!foundOtherPlayer)
            return;

        buttonUsed = true;
        RewardPressingPlayerRpc(RpcTarget.Single(pressingClientId, RpcTargetUse.Temp));
        QuitOtherPlayerRpc(RpcTarget.Single(otherClientId, RpcTargetUse.Temp));
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void RewardPressingPlayerRpc(RpcParams rpcParams = default)
    {
        RewardReceived?.Invoke();
    }

    [Rpc(SendTo.SpecifiedInParams)]
    private void QuitOtherPlayerRpc(RpcParams rpcParams = default)
    {
        Application.Quit();
    }

    private static NetworkObject GetPlayerNetworkObject(Collider other)
    {
        NetworkObject player = other.GetComponentInParent<NetworkObject>();

        if (player == null || (!other.CompareTag("Player") && !player.CompareTag("Player")))
            return null;

        return player;
    }
}