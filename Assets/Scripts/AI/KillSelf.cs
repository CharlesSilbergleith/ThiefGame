using UnityEngine;

public class KillSelf : Interactable
{
    public PawnAI pawn;
    

    void Start()
    {
        pawn = GetComponent<PawnAI>();
    }
    public override void Interact()
    {
        if (isAbleToInteract)
        {
            pawn.Die();

        }
    }
    public override void OnTriggerEnter(Collider other)
    {
        PawnPlayer otherpawn = other.GetComponent<PawnPlayer>();
        if (otherpawn != null)
        {
            isAbleToInteract = true;
        }

    }

    public override void OnTriggerExit(Collider other)
    {
        PawnPlayer otherpawn = other.GetComponent<PawnPlayer>();
        if (otherpawn != null)
        {
            isAbleToInteract = false;
        }

    }
}
