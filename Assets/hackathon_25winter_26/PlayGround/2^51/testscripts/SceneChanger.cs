using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{

    AudioSource aass;
    public AudioClip buttonclicked;
    void Start()
    {
        aass = GetComponent<AudioSource>();
    }
    public void BackToMaker()
    {
        aass.PlayOneShot(buttonclicked);
        SceneManager.LoadScene("fken_57_dev");
    }
}
