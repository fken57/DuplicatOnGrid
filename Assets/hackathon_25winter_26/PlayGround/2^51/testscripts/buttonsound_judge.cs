using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class buttonsound_judge : MonoBehaviour
{
    AudioSource audioo;
    public AudioClip clicksound;

    public string nextscene;
    void Start()
    {
        audioo = GetComponent<AudioSource>();
    }

    public void click()
    {
        StartCoroutine(sound_delay());
    }

    IEnumerator sound_delay()
    {
        audioo.PlayOneShot(clicksound);
        yield return new WaitForSeconds(0.3f);
        if (nextscene == "none"){yield break;}
        Destroy(GameObject.FindWithTag("BGMMANAGER"));
        SceneManager.LoadScene(nextscene);
    }

}
