using UnityEngine;

public class DimondInteract : Interactable
{

    public override void Interact()
    {
        if (isAbleToInteract)
        {

            GameManager.Instance.LotusPos= transform.position;
            
            Destroy(gameObject);
             GameManager.Instance.haveDimond = true;
        }
    }
  public override void  OnTriggerEnter(Collider other)
    {
        Pawn otherpawn = other.GetComponent<Pawn>();
        if (otherpawn != null)
        {
            isAbleToInteract= true;
        }

    }

    public override void  OnTriggerExit(Collider other)
    {
        Pawn otherpawn = other.GetComponent<Pawn>();
        if (otherpawn != null)
        {
            isAbleToInteract = false;
        }

    }
}