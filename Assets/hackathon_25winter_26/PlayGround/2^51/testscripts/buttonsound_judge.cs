using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class buttonsound_judge : MonoBehaviour
{
    AudioSource audio;
    public AudioClip clicksound;

    public string nextscene;
    void Start()
    {
        audio = GetComponent<AudioSource>();
    }

    public void click()
    {
        StartCoroutine(sound_delay());
    }

    IEnumerator sound_delay()
    {
        audio.PlayOneShot(clicksound);
        yield return new WaitForSeconds(0.3f);
        if (nextscene == "none"){yield break;}
        if (nextscene == "t-oka_StageSelect")
        {
            Destroy(GameObject.FindWithTag("BGMMANAGER"));
        }
        SceneManager.LoadScene(nextscene);
    }

}
