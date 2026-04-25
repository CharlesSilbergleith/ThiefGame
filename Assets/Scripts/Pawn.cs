using UnityEngine;
public abstract class Pawn : MonoBehaviour
{
    public Controller controller;

    public Mover mover;
    public Animator animator;
    public float moveSpeed;
    public float fractionToCrouch; // How much slower to move when crouching (e.g., 2 means half speed)

    public abstract void  Move(Vector2 directionToMove);
    
    public virtual void Start()

    { 
        mover = GetComponent<Mover>();
        animator = GetComponent<Animator>();
    }
   


}