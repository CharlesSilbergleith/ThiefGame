using UnityEngine;
using UnityEngine.InputSystem;


public class ControllerPlayer : Controller
{
    [Header("Input")]
    public InputActionAsset inputActions;
    public Transform cam;
    public float rotationSpeed;
    public PawnAI pawnAI;
    public PawnPlayer playerPawn;
    public bool interact;

    void Start()
    {
        
        cam = Camera.main.transform;
    }
    public override void MakeDecisions()
    {  
        
        Vector2 input = inputActions["Move"].ReadValue<Vector2>();



        if (inputActions["Crouch"].triggered)
        {
            pawn.animator.SetBool("Crouch", !pawn.animator.GetBool("Crouch"));

           
        }
        if (inputActions["Interact"].triggered)
        {
            
            GameManager.Instance.Dimond.Interact();
            

        }
       


        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        // Smooth rotation toward camera
        if (camForward != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(camForward);
            pawn.transform.rotation = Quaternion.Slerp(
                pawn.transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Camera-relative movement
        Vector3 moveDir = (camForward * input.y) + (camRight * input.x);
        Vector2 finalMove = new Vector2(moveDir.x, moveDir.z);

        pawn.Move(input);
      
    }
    







}