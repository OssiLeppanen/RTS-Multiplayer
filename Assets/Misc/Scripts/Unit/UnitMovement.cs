using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
public class UnitMovement : NetworkBehaviour
{
	Camera scenecamera;
	NavMeshAgent agent;

	public LayerMask ground;

	private void Start()
	{
		scenecamera = Camera.main;
		agent = GetComponent<NavMeshAgent>();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(1))
		{
			RaycastHit hit;
			Ray ray = scenecamera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
			{
				if (IsSpawned)
				{
					RequestMoveRpc(hit.point);

				}
				else
				{
					agent.SetDestination(hit.point);

				}
			}
		}

	}

	[Rpc(SendTo.Server)]
	private void RequestMoveRpc(Vector3 destination)
	{
		Debug.Log($"Host received a move order for {name}");
		agent.SetDestination(destination);
	}
}
