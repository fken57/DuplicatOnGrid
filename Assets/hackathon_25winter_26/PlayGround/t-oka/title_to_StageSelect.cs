using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class title_to_StageSelect : MonoBehaviour
{

    AudioSource aass;
    public AudioClip movetostage;

    public Image fadein;
    public RectTransform fadeintransform;

    void Start()
    {
        aass = GetComponent<AudioSource>();
    }
    
   public void toSategeSelect()
    {
        StartCoroutine(mts());
    }
    IEnumerator mts()
    {
        aass.Stop();
        aass.PlayOneShot(movetostage);
        GetComponent<Button>().enabled = false;
        fadeintransform.transform.position = new Vector3(0,0,-5f);
        for (int i = 0; i <= 100; i++)
        {
            fadein.color = new Color(0,0,0,i/100f);
            yield return new WaitForSeconds(0.01f);
        }
        yield return new WaitForSeconds(0.1f);
        SceneManager.LoadScene("t-oka_StageSelect");
    }
}
