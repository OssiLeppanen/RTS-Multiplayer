using Unity.Netcode;
using UnityEngine;

public class PlayerSpawns : MonoBehaviour
{
	[SerializeField] private Transform base1Spawn;
	[SerializeField] private Transform base2Spawn;

	private void Awake()
	{
		NetworkManager manager = GetComponent<NetworkManager>();
		manager.NetworkConfig.ConnectionApproval = true;
		manager.ConnectionApprovalCallback = ApprovePlayer;
	}

	private void ApprovePlayer(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
	{
		Transform spawn;

		if (request.ClientNetworkId == NetworkManager.ServerClientId)
		{
			spawn = base1Spawn;
		}
		else
		{
			spawn = base2Spawn;
		}

		response.Approved = true;
		response.CreatePlayerObject = true;
		response.Position = spawn.position;
		response.Rotation = spawn.rotation;
	}
}
