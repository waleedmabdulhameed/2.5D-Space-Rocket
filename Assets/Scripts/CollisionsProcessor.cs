using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionsProcessor : MonoBehaviour
{
    [SerializeField] float delayTime = 1f;
    PlayerMovement playerMovement;
    AudioManager audioManager;
    ParticleSystemsManager myPSM;
    bool isControlable = true;
    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        audioManager = GetComponent<AudioManager>();
        myPSM = GetComponent<ParticleSystemsManager>();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (!isControlable) {return; }
        switch (collision.gameObject.tag)
        {
            case "FriendlyPad":
                break;
            case "FinishPad":
                StartSuccessSequence();
                break;
            default:
                StartCrashSequence();
                break;

        }
    }

    void ReloadScene()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(sceneIndex);
    }

    void ReloadNextLevel()
    {
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (sceneIndex < 2)
        {
            SceneManager.LoadScene(sceneIndex+1);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    void StartCrashSequence()
    {
        myPSM.PlayCrashParticles();
        isControlable = false;
        audioManager.PlayCrashSound();
        playerMovement.DisableControls();
        Invoke("ReloadScene", delayTime);
    }

    void StartSuccessSequence()
    {
        myPSM.PlayFinishParticles();
        isControlable = false;
        audioManager.PlayFinishSound();
        Invoke("ReloadNextLevel", delayTime);
        playerMovement.DisableControls();
    }
}
