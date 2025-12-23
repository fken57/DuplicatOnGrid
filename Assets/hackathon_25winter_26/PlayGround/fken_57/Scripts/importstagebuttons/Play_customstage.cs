using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Play_customstage : MonoBehaviour
{

    [SerializeField] PuzzleDataSender _soDataSender;
    [SerializeField] TextMeshProUGUI customstagedata;

    void Start()
    {
        
        _soDataSender.customstage = false;
    }

    public void playcustomstage()
    {
        _soDataSender.customstage = true;
        _soDataSender.customstagedata = customstagedata.text;
        Debug.Log(customstagedata.text);
        SceneManager.LoadScene("fken_57_dev");
    }

}
