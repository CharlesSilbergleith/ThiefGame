using UnityEngine;

public abstract class Controller : MonoBehaviour
{
    public Pawn pawn;
   
    void Update()
    {
        MakeDecisions();
    }
    public abstract void MakeDecisions();

}