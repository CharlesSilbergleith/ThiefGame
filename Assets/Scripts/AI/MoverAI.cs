using UnityEngine;

public class  MoverAI : Mover
{
    private Rigidbody rb;
    private Vector3 moveVector;
    public PawnAI pawn;
    public CapsuleCollider capsule;



    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pawn = GetComponent<PawnAI>();
        capsule = GetComponent<CapsuleCollider>();

    }

    public override void Move(Vector2 directionToMove, float moveSpeed)
    {
        // Normal movement (X/Z only)
        moveVector = new Vector3(directionToMove.x, 0, directionToMove.y);
        moveVector = transform.TransformDirection(moveVector);
        Vector3 newPosition = transform.position + (moveVector * moveSpeed * Time.deltaTime);
        rb.MovePosition(newPosition);
    }

}