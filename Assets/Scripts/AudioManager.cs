using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Clips")]
    [SerializeField] AudioClip engineSound;
    [SerializeField] AudioClip crashSound;
    [SerializeField] AudioClip finishSound;

    [Header("Sources")]
    [SerializeField] AudioSource engineSource;
    [SerializeField] AudioSource sfxSource;

    void Start()
    {
        engineSource.clip = engineSound;
        engineSource.loop = true;
    }

    public void StartEngine()
    {
        if (!engineSource.isPlaying)
            engineSource.Play();
    }

    public void StopEngine()
    {
        if (engineSource.isPlaying)
            engineSource.Stop();
    }

    public void PlayCrashSound()
    {
        sfxSource.PlayOneShot(crashSound);
    }

    public void PlayFinishSound()
    {
        sfxSource.PlayOneShot(finishSound);
    }
}

