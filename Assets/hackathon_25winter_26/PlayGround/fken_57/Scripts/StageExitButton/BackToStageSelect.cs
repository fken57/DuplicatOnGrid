using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BackToStageSelect : MonoBehaviour
{
    [SerializeField] Button _button;

    void Start()
    {
        _button.onClick.AddListener(() => SceneManager.LoadScene("t-oka_StageSelect"));
    }
}
