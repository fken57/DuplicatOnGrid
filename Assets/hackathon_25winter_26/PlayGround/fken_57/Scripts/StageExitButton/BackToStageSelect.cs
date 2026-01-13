using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class BackToStageSelect : MonoBehaviour
{
    [SerializeField] Button _button;
    [SerializeField] GameObject BGMmanager;
    [SerializeField] AudioClip clicksound;

    AudioSource aass;

    void Start()
    {
        aass = GetComponent<AudioSource>();
        _button.onClick.AddListener(() => Destroy(BGMmanager));
        _button.onClick.AddListener(() => StartCoroutine(temp()));
    }
    IEnumerator temp()
    {
        aass.PlayOneShot(clicksound);
        yield return new WaitForSeconds(0.22f);
        SceneManager.LoadScene("t-oka_StageSelect");
    }
}
