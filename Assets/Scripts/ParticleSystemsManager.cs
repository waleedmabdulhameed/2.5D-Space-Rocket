using UnityEngine;

public class ParticleSystemsManager : MonoBehaviour
{
    [SerializeField] ParticleSystem thrustParticles;
    [SerializeField] ParticleSystem crashParticles;
    [SerializeField] ParticleSystem finishParticles;

    public void PlayThrustParticles()
    {
            thrustParticles.Play();
    }

    public void StopThrustParticles()
    {
            thrustParticles.Stop();
    }

    public void PlayCrashParticles ()
    {
        crashParticles.Play();
    }
    public void PlayFinishParticles()
    {
        finishParticles.Play();
    }
}
