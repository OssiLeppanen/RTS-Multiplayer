using UnityEngine;
using UnityEngine.AI;
using Unity.Netcode;
public class UnitMovement : NetworkBehaviour
{
	Camera scenecamera;
	NavMeshAgent agent;

	public LayerMask ground;

	public bool isCommandedToMove;
	private void Awake()
	{
		scenecamera = Camera.main;
		agent = GetComponent<NavMeshAgent>();
	}

	public override void OnNetworkSpawn()
	{
		if(IsClient && IsOwner && scenecamera != null)
		{
			RTSCameraController cameraController = scenecamera.GetComponentInParent<RTSCameraController>();

			if(cameraController != null)
			{
				cameraController.CenterOn(transform.position);
			}
		}
	}

	private void Update()
	{
		if(IsSpawned && !IsOwner)
		{
			return;
		}

		if (Input.GetMouseButtonDown(1))
		{
			RaycastHit hit;
			Ray ray = scenecamera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
			{
				isCommandedToMove = true;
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
		if(agent.hasPath == false || agent.remainingDistance <= agent.stoppingDistance )
		{
			isCommandedToMove=false;
		}
	}

	[Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
	private void RequestMoveRpc(Vector3 destination)
	{
		Debug.Log($"Host received a move order for {name}");
		agent.SetDestination(destination);
	}
}
