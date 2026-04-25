using UnityEngine;
using TMPro;

public class getTHeJewel : MonoBehaviour
{
    public TMP_Text text;
    public virtual void Start()
    {
        text.gameObject.SetActive(false);

    }


    public virtual void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance.haveDimond )
        {
            text.SetText("Press E to Leave");
            
        }
        Pawn otherpawn = other.GetComponent<Pawn>();
            if (otherpawn != null)
            {
                text.gameObject.SetActive(true);
            }   

    }

    public virtual void OnTriggerExit(Collider other)
    {
        Pawn otherpawn = other.GetComponent<Pawn>();
        if (otherpawn != null)
        {
            text.gameObject.SetActive(false);
        }

    }
}

        