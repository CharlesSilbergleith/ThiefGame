using UnityEngine;
using TMPro;

public class visableWithin : MonoBehaviour
{
  
    public TMP_Text text;
    public virtual void Start()
    {
        text.gameObject.SetActive(false);
        
    }


    public virtual void OnTriggerEnter(Collider other)
    {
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
