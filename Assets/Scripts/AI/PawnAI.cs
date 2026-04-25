using UnityEngine;
using UnityEngine.InputSystem;
public class PawnAI : Pawn
{
    public InputActionAsset inputActions;
    public bool isDead;
    public CapsuleCollider capsule;
    

    public override void Start()
    {
        base.Start();
        controller = GetComponent<ControllerAI>();
        capsule = GetComponent<CapsuleCollider>();

    }
    void Update() 
    {
               
        if(isDead)
        {
            moveSpeed = 0;
           
            animator.SetBool("IsDead", true);
            capsule.center = new Vector3(0f, 1.744888f, 0f);

        }
        


    }
    void OnTriggerEnter(Collider other)
    {
        PawnPlayer otherpawn = other.GetComponent<PawnPlayer>();

        if (otherpawn != null)
        {
            GameManager.Instance.GameOverDead = true;
        }
    }
    void OnTriggerExit(Collider other)
    {
        PawnPlayer otherpawn = other.GetComponent<PawnPlayer>();
        if (otherpawn != null)
        {
            
        }
    }

    public override void Move(Vector2 directionToMove)
    {
        mover.Move(directionToMove, moveSpeed);
        animator.SetFloat("X", directionToMove.x);
        animator.SetFloat("Y", directionToMove.y);
       

    }
    public void Die()
    {
        isDead = true;
    }




}