using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class NextStageButton : MonoBehaviour
{

    public int StageIdx = -1;
    [SerializeField] PuzzleDataSender PDS;
    [SerializeField] AudioClip clicksound;
    [SerializeField] int MAX_STAGE = 38;
    AudioSource audioo;
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StageIdx = PDS._currentLevelIndex;
        audioo = GetComponent<AudioSource>();
        MAX_STAGE = PDS.stageTextAssets.Count;
    }

    public void NextStage()
    {
        PDS._currentLevelIndex = (StageIdx+1)%MAX_STAGE;
        StartCoroutine(sound_delay());
    }

    IEnumerator sound_delay()
    {
        audioo.PlayOneShot(clicksound);
        yield return new WaitForSeconds(0.3f);
        Destroy(GameObject.FindWithTag("BGMMANAGER"));
        SceneManager.LoadScene("fken_57_dev");
    }
}
