using System;
using UnityEngine;
using UnityEngine.AI;
public class UnitAttackState : StateMachineBehaviour
{
    NavMeshAgent agent;
    AttackController attackController;

    public float stopAttackingDistance = 1.2f;

    public float attackRate = 2f;
    public float attackTimer;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        agent = animator.GetComponent<NavMeshAgent>();
        attackController = animator.GetComponent<AttackController>();
		attackController.SetAttackstateMaterial();

	}

	// OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
	override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(attackController.targetToAttack != null && animator.transform.GetComponent<UnitMovement>().isCommandedToMove == false)
        {
            LookAtTarget();

            // Keep moving towards enemy
            agent.SetDestination(attackController.targetToAttack.position);

			// Should unit still attack
			float distancefromTarget = Vector3.Distance(attackController.targetToAttack.position, animator.transform.position);
			agent.SetDestination(animator.transform.position);

			if (distancefromTarget > stopAttackingDistance || attackController.targetToAttack == null)
			{
				agent.SetDestination(animator.transform.position);
				animator.SetBool("isAttacking", false); // Move to Follow state
			}

		}
    }

    //private void Attack()
    //{
    //    int damageToinflict = attackController.unitDamage;

    //    // Actually Attack Unit
    //    attackController.targetToAttack.GetComponent<Unit>().TakeDamage(damageToinflict);

    //    if(attackTimer <= 0)
    //    {
    //        Attack();
    //        attackTimer = 1f / attackRate;
    //    }
    //    else
    //    {
    //        attackTimer -= Time.deltaTime;
    //    }
    //}

	private void LookAtTarget()
	{
		Vector3 direction = attackController.targetToAttack.position - agent.transform.position;
        agent.transform.rotation = Quaternion.LookRotation(direction);

        var yRotation = agent.transform.eulerAngles.y;
        agent.transform.rotation = Quaternion.Euler(0, yRotation, 0);
	}

	// OnStateExit is called when a transition ends and the state machine finishes evaluating this state
	override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

    }

}
