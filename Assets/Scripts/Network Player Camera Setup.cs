using Unity.Netcode;
using Unity.Cinemachine;
using UnityEngine;

public class NetworkPlayerCameraSetup : NetworkBehaviour
{
    [SerializeField] private Transform cameraTarget;

    public override void OnNetworkSpawn()
    {
        if (!IsOwner)
        {
            return;
        }

        if (cameraTarget == null)
        {
            Debug.LogError("NetworkPlayerCameraSetup: Camera Target is not assigned.", this);
            return;
        }

        CinemachineCamera virtualCam = FindFirstObjectByType<CinemachineCamera>();

        if (virtualCam == null)
        {
            Debug.LogError("NetworkPlayerCameraSetup: No active CinemachineCamera was found in the scene.", this);
            return;
        }

        virtualCam.Follow = cameraTarget;
        virtualCam.LookAt = cameraTarget;

        Debug.Log($"Assigned {virtualCam.name} to follow {cameraTarget.name}.", virtualCam);
    }
}
