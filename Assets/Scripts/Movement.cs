using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [Header("Input Actions")]
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;

    [Header("Particle System")]
    [SerializeField] private ParticleSystem vfxMain;
    [SerializeField] private ParticleSystem vfxRight;
    [SerializeField] private ParticleSystem vfxLeft;

    [Header("Component References")]
    private Rigidbody rb;
    private AudioSource audioSource;
    [SerializeField] private AudioClip sfxThrust;

    [Header("Power Values")]
    [SerializeField] private float thrustPower;
    [SerializeField] private float rotationPower;

    public void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        
    }

    private void Update()
    {
        ProcessRotaion();
    }

    private void ProcessRotaion()
    {
        float rotationValue = rotation.ReadValue<float>();
        if(rotationValue != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(rotationValue * Vector3.forward * rotationPower * Time.deltaTime);
            rb.freezeRotation = false;
        }
        else
        {
            vfxRight.Stop();
            vfxLeft.Stop();
        }

        if (rotationValue == 1)
        {
            vfxLeft.Play();
        }
        if(rotationValue == -1)
        {
            vfxRight.Play();
        }

    }
    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(sfxThrust);
            }
            if(!vfxMain.isPlaying)
            {
                vfxMain.Play();
            }
            //Debug.Log("space is pressed");
            rb.AddRelativeForce(Vector3.up * thrustPower * Time.deltaTime);
        }
        else
        {
            audioSource.Stop();
            vfxMain.Stop();
        }
    }




}
