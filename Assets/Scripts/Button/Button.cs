using UnityEngine;
using UnityEngine.Audio;

public class Button : MonoBehaviour
{
    public AudioSource audioSource;
    public bool isPressed = false;
    void OnTriggerEnter(Collider other)
    {
        audioSource = GetComponent<AudioSource>();
        PawnAI otherpawn = other.GetComponent<PawnAI>();
        if (otherpawn != null)
        {
            Debug.Log("Button Pressed");
            otherpawn.moveSpeed = 0;
            
            if (audioSource != null)
            {
                audioSource.Play();
            }
            isPressed = true;
        }
        
    }
    void Update()
    {
        if (audioSource != null && !audioSource.isPlaying)
        {
            GameManager.Instance.GameOverDead = true;
        }
    }

}
