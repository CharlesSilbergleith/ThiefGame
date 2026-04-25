using UnityEngine;

public enum AIState
{
    Idle,
    Patrol,
    Chase,
    soundAlarm
}

public abstract class ControllerAI : Controller
{
    public GameObject target;
    public float hearingDistance = 1.0f;
    public float visionDistance = 10f;
    public float fovAngle = 60f;
    public Transform[] patrolPoints = new Transform[2];
    public PawnAI pawnAi;
    public float lastStateChange;
    public AIState currentState;
    public int CurrentpatrolPointIndex = 0;
    [HideInInspector] public float TimeTillMove = 0f;
    public float TillMove = 5f;
    public float turnSpeed = 360f;
    public float chaseSpeed = 2f;
    public virtual void Start()
    {
        currentState = AIState.Idle;
        target = GameManager.Instance.player;
        pawnAi = GetComponent<PawnAI>();
        pawn = pawnAi;
    }

    public override void MakeDecisions()
    {
    }

    public void ChangeState(AIState newState)
    {
        currentState = newState;
        lastStateChange = Time.time;
    }

    public void DoIdle()
    {
        if (pawn != null)
        {
            pawn.Move(Vector2.zero);
        }
    }

    public void Seek(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;
        transform.rotation = Quaternion.LookRotation(direction);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, pawnAi.moveSpeed * Time.deltaTime);
        pawn.animator.SetFloat("X", direction.normalized.x);
        pawn.animator.SetFloat("Y", direction.normalized.z);
    }

    public void DoChase()
    {
        if (target == null) return;
        Seek(target.transform.position);
    }

    public void DoPatrol()
    {
        if (pawn == null) return;
        if (patrolPoints == null || patrolPoints.Length == 0) return;
        if (CurrentpatrolPointIndex < 0 || CurrentpatrolPointIndex >= patrolPoints.Length) return;
        if (patrolPoints[CurrentpatrolPointIndex] == null) return;

        Vector3 patrolTarget = patrolPoints[CurrentpatrolPointIndex].position;
        patrolTarget.y = pawn.transform.position.y;

        if (Vector3.Distance(pawn.transform.position, patrolTarget) < 0.5f)
        {
            pawn.Move(Vector2.zero);
            CurrentpatrolPointIndex = (CurrentpatrolPointIndex + 1) % patrolPoints.Length;
        }
        else
        {
            Seek(patrolTarget);
        }
    }

    public void DoSoundAlarm()
    {
        if (pawn == null) return;
        if (GameManager.Instance == null) return;
        if (GameManager.Instance.Alarms == null || GameManager.Instance.Alarms.Length == 0) return;

        GameObject closestAlarm = null;

        for (int i = 0; i < GameManager.Instance.Alarms.Length; i++)
        {
            GameObject alarm = GameManager.Instance.Alarms[i];
            if (alarm == null) continue;

            if (closestAlarm == null)
            {
                closestAlarm = alarm;
            }
            else
            {
                float newDist = Vector3.Distance(pawn.transform.position, alarm.transform.position);
                float oldDist = Vector3.Distance(pawn.transform.position, closestAlarm.transform.position);

                if (newDist < oldDist)
                {
                    closestAlarm = alarm;
                }
            }
        }

        if (closestAlarm != null)
        {
            pawnAi.moveSpeed = chaseSpeed;
            Seek(closestAlarm.transform.position);
        }
    }

    public bool CanSee(GameObject targetObj)
    {

        if (targetObj == null) return false;

        Vector3 direction = targetObj.transform.position - pawn.transform.position;

        if (direction.magnitude > visionDistance) return false;
        float angle = Vector3.Angle(direction, pawn.transform.forward);
        if (angle > fovAngle) return false;

        RaycastHit hit;
        if (Physics.Raycast(pawn.transform.position, direction, out hit, visionDistance))
        {
            return hit.transform.gameObject == targetObj;
        }

        return false;
    }

    public bool CanHear(GameObject targetObj)
    {
        if (targetObj == null) return false;

        NoiseMaker noise = targetObj.GetComponent<NoiseMaker>();
        if (noise == null) return false;
        if (noise.noiseVolume <= 0) return false;

        float distance = Vector3.Distance(targetObj.transform.position, pawn.transform.position);
        return distance <= (noise.noiseVolume + hearingDistance);
    }

}