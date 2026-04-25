using UnityEngine;

public class ControllerAi_GetPlayer : ControllerAI
{
    public override void MakeDecisions()
    {
        base.MakeDecisions();
        

        switch (currentState)
        {
            case AIState.Idle:
                DoIdle();

                if (CanSee(target) || CanHear(target))
                {
                    ChangeState(AIState.Chase);
                }
                else if (Time.time >= TimeTillMove)
                {
                    ChangeState(AIState.Patrol);
                }
                break;

            case AIState.Patrol:
                DoPatrol();

                if (target == null)
                {
                    return;
                }

                bool canSee = CanSee(target);

                bool canHear = CanHear(target);

                if (canSee || canHear)
                {
                    ChangeState(AIState.Chase);
                }

                if (Vector3.Distance(transform.position, patrolPoints[CurrentpatrolPointIndex].position) < 0.5f)
                {
                    TimeTillMove = TillMove + Time.time;
                    ChangeState(AIState.Idle);
                }

                break;
                case AIState.Chase:
                DoChase();
                if(!CanSee(target) && !CanHear(target))
                {
                    
                    ChangeState(AIState.Patrol);
                }
                break;



        }
    }
}