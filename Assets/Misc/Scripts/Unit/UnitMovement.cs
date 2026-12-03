using UnityEngine;
using UnityEngine.AI;

public class UnitMovement : MonoBehaviour
{
	Camera camera;
	NavMeshAgent agent;

	public LayerMask ground;

	private void Start()
	{
		camera = Camera.main;
		agent = GetComponent<NavMeshAgent>();
	}

	private void Update()
	{
		if (Input.GetMouseButtonDown(1))
		{
			RaycastHit hit;
			Ray ray = camera.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
			{
				agent.SetDestination(hit.point);
			}
		}
	}
}
