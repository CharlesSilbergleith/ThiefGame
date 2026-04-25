using UnityEngine;

public class  MoverPlayer : Mover
{
    private Rigidbody rb;
    private Vector3 moveVector;
    public Transform cam;
    public PawnPlayer pawn;
    public CapsuleCollider capsule;
    private float fractionToCrouch;



    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pawn = GetComponent<PawnPlayer>();
        capsule = GetComponent<CapsuleCollider>();
        fractionToCrouch = pawn.fractionToCrouch;

    }

    public override void Move(Vector2 directionToMove, float moveSpeed)
    {
        // Normal movement (X/Z only)
        float speedToMove = moveSpeed;
        moveVector = new Vector3(directionToMove.x, 0, directionToMove.y);
        moveVector = transform.TransformDirection(moveVector);

      
        if (pawn.animator.GetBool("Crouch"))
        {
            //capsule.height = 1.0f; // crouched
            speedToMove = moveSpeed / fractionToCrouch; // slower when crouching
            pawn.noiseMaker.makeNoise(.5f);
        }
        else
        {
           // capsule.height = 2.0f; // standing
            speedToMove = moveSpeed; // normal speed
            pawn.noiseMaker.makeNoise(1f);
        }
        Vector3 newPosition = transform.position + (moveVector * speedToMove * Time.deltaTime);
        rb.MovePosition(newPosition);
    }

}