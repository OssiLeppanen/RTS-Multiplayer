using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class PlayerSpawns : MonoBehaviour
{
	[SerializeField] private Transform base1Spawn;
	[SerializeField] private Transform base2Spawn;

	private NetworkManager manager;

	private void Awake()
	{
		manager = GetComponent<NetworkManager>();
		manager.NetworkConfig.ConnectionApproval = true;
		manager.ConnectionApprovalCallback = ApprovePlayer;
	}

	private void ApprovePlayer(NetworkManager.ConnectionApprovalRequest request, NetworkManager.ConnectionApprovalResponse response)
	{
		if(manager.ConnectedClientsIds.Count >= 2)
		{
			response.Reason = "The match already has two players.";
			return;
		}

		Transform spawn = GetSpawnPoint(request.ClientNetworkId);
		response.Approved = true;
		response.CreatePlayerObject = true;
		response.Position = spawn.position;
		response.Rotation = spawn.rotation;
	}

	public void SpawnBonusUnit(ulong clientId)
	{
		Transform spawn = GetSpawnPoint(clientId);
		Vector3 position = spawn.position + spawn.right * 1.5f;
		if(NavMesh.SamplePosition(position, out NavMeshHit hit, 1f, NavMesh.AllAreas))
		{
			position = hit.position;
		}
		else
		{
			position = spawn.position;
		}

		GameObject unit = Instantiate(manager.NetworkConfig.PlayerPrefab, position, spawn.rotation);
		unit.GetComponent<NetworkObject>().SpawnWithOwnership(clientId, destroyWithScene: true);
	}

	private Transform GetSpawnPoint(ulong clientId)
	{
		if(clientId == NetworkManager.ServerClientId)
		{
			return base1Spawn;
		}

		return base2Spawn;
	}
}
