using UnityEngine;
using UnityEngine.Audio;

public class SfxManager : MonoBehaviour
{
    public static SfxManager Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    public AudioSource audioSources;

    public AudioClip Walking;

    public void PlayWalking()
    {
        audioSources.PlayOneShot(Walking);
    }
    public void Start()
    {
        audioSources = GetComponent<AudioSource>();
    }   


}
