using UnityEngine;

public abstract class Mover : MonoBehaviour
{
  public abstract void Move(Vector2 direction,float moveSpeed);
    
}