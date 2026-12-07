using UnityEngine;

public class AttackController : MonoBehaviour
{
	public Transform targetToAttack;

	public Material idlestateMat;
	public Material followstateMat;
	public Material attackstateMat;
	public int unitDamage;

	private void OnTriggerEnter(Collider other)
	{
		if(other.CompareTag("Enemy") && targetToAttack == null)
		{
			targetToAttack = other.transform;

		}
	}

	private void OnTriggerExit(Collider other)
	{
		if(other.CompareTag("Enemy") && targetToAttack != null) 
		{
			targetToAttack = null;
		}
	}

	public void SetIdleMaterial()
	{
		GetComponent<MeshRenderer>().sharedMaterial = idlestateMat;

	}

	public void SetFollowStateMaterial()
	{
		GetComponent<MeshRenderer>().sharedMaterial = followstateMat;
	}
		
	public void SetAttackstateMaterial()
	{
		GetComponent<MeshRenderer>().sharedMaterial = attackstateMat;

	}
}
