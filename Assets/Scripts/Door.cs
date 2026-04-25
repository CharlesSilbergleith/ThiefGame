using UnityEngine;

public class Door : Interactable
{
    public override void Interact()
    {
        if (isAbleToInteract)
        {
           GameManager.Instance.GameOverAlive= true;
        }
    }
    public override void OnTriggerEnter(Collider other)
    {
        Pawn otherpawn = other.GetComponent<Pawn>();
        if (otherpawn != null)
        {
            isAbleToInteract = true;
        }

    }

    public override void OnTriggerExit(Collider other)
    {
        Pawn otherpawn = other.GetComponent<Pawn>();
        if (otherpawn != null)
        {
            isAbleToInteract = false;
        }

    }
}
