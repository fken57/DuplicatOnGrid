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
        Destroy(GameObject.FindWithTag("BGMMANAGER"));
        SceneManager.LoadScene("fken_57_dev");
    }
}
