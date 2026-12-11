using StarterAssets;
using Unity.Netcode;
using UnityEngine;

public class Teleporter : NetworkBehaviour
{
    [SerializeField] private Transform teleportLocation;
    [SerializeField] private int uiIndex;

    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer || !other.CompareTag("Player") || teleportLocation == null)
            return;

        ThirdPersonController player = other.GetComponentInParent<ThirdPersonController>();

        if (player == null)
            return;

        player.TeleportOwnerClientRpc(
            teleportLocation.position,
            new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new[] { player.OwnerClientId }
                }
            });

        player.ShowInteractionUIClientRpc(
            uiIndex,
            new ClientRpcParams
            {
                Send = new ClientRpcSendParams
                {
                    TargetClientIds = new[] { player.OwnerClientId }
                }
            });

        if (NetworkObject.IsSpawned)
            NetworkObject.Despawn(true);
    }
}