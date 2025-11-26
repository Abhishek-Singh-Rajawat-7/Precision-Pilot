using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] private AudioClip sfxCrash;
    [SerializeField] private AudioClip sfxFinish;
    [SerializeField] private ParticleSystem vfxCrash;
    [SerializeField] private ParticleSystem vfxFinish;

    private AudioSource audioSource;

    [SerializeField] float delaytime = 2f;

    bool isControllable = false;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Update()
    {
        CheckDebugKeys();
        CheckForQuit();

    }

    private static void CheckForQuit()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }

    private void CheckDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log("Load next level");
            LoadNextLevel();
        }
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isControllable = !isControllable;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isControllable)
        {
            return;
        }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log("Friendly object" + collision.gameObject.name);
                //other code
                break;
            case "Fuel":
                Debug.Log("Fuel object");
                //other code
                break;
            case "Finish":
                Debug.Log("Level Complete");
                StartFinishSequence();
                break;
            default:
                Debug.Log("Explode");
                StartCrashSequence();
                break;
        }
    }


    private void StartFinishSequence()
    {
        isControllable = false;
        vfxFinish.Play(); 
        audioSource.Stop();
        audioSource.PlayOneShot(sfxFinish);
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", delaytime);
    }

    private void StartCrashSequence()
    {
        isControllable = true;
        vfxCrash.Play();
        audioSource.PlayOneShot(sfxCrash);
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", delaytime);
    }
    private void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (currentIndex == SceneManager.sceneCountInBuildSettings - 1)
        {
            nextIndex = 0;
        }
        SceneManager.LoadScene(nextIndex);
    }

    private void ReloadScene()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }
}
