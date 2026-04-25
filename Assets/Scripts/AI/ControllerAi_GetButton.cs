using UnityEngine;

public class ControllerAi_GetButton : ControllerAI
{
    private AIState beforeChase;
    public override void MakeDecisions()
    {
        base.MakeDecisions();
       
        switch (currentState) { 
            case AIState.Idle:
                DoIdle();
                if (CanSee(target))
                {
                    ChangeState(AIState.soundAlarm);
                }
                if (Time.time >= TimeTillMove)
                {
                    ChangeState(AIState.Patrol);
                   
                }

                break;
            case AIState.soundAlarm:
                DoSoundAlarm();
                    
               
                break;

            case AIState.Patrol:
                DoPatrol();

                if (CanSee(target) )
                {
                   
                    ChangeState(AIState.soundAlarm);
                }
                if (Vector3.Distance(pawn.transform.position, patrolPoints[CurrentpatrolPointIndex].position) < 0.5f) { 
                    ChangeState(AIState.Idle);
                }

                break;


        }

    }

}
