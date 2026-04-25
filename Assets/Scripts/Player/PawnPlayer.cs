using UnityEngine;
using UnityEngine.Audio;
public class PawnPlayer : Pawn
{
    
    public NoiseMaker noiseMaker;
    public BoxCollider box;
    public bool canKill;
    public AudioSource audioSource;
    public ControllerPlayer controllerPlayer;
     
    public override void Start()
    {
        base.Start();
        noiseMaker = GetComponent<NoiseMaker>();
        box = GetComponent<BoxCollider>();
        audioSource = GetComponent<AudioSource>();
    }

    public override void Move(Vector2 directionToMove)
    {
        mover.Move(directionToMove, moveSpeed);
        animator.SetFloat("X", directionToMove.x);
        animator.SetFloat("Y", directionToMove.y);
        if (directionToMove != Vector2.zero)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }

    }
    





}