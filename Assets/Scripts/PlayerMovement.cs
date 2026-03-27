using System.Security;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Control Settings:")] 
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction tilting;

    [Header("Control Forces:")]
    [SerializeField] float thrustAmount = 1.0f;
    [SerializeField] float tiltAmount = 1.0f;


    Rigidbody rb;
    AudioManager audioManagerPM;
    ParticleSystemsManager myPSM;
    private void OnEnable()
    {
        thrust.Enable();
        tilting.Enable();
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioManagerPM = GetComponent<AudioManager>();
        myPSM = GetComponent<ParticleSystemsManager>();
    }

    private void FixedUpdate()
    {
        AddThrust();
        AddTilt();
    }

    private void AddThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up* thrustAmount * Time.fixedDeltaTime);
            audioManagerPM.StartEngine();
            myPSM.PlayThrustParticles();
        }
        else
        {
            audioManagerPM.StopEngine();
            myPSM.StopThrustParticles();
        }
    }

    private void AddTilt()
    {
        float tiltingSign = tilting.ReadValue<float>();
        if (tiltingSign < 0)
        {
            ShipRotation(tiltingSign);
        }
        else if (tiltingSign > 0)
        {
            ShipRotation(tiltingSign);
        }
    }

    private void ShipRotation(float tiltingSign)
    {
        rb.freezeRotation = true;
        transform.Rotate(0f, 0f, tiltingSign * tiltAmount * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }

    public void DisableControls()
    {
        thrust.Disable();
        tilting.Disable();
    }
}
