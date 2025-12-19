using UnityEngine;
using UnityEngine.UI;


public class PuzzleDataButton : MonoBehaviour
{
    [SerializeField] private PuzzleDataSenderToSlover _puzzleDataSenderToSlover;
    [SerializeField] Button _button;

    void Start()
    {
        _button.onClick.AddListener(() =>
        {
            _puzzleDataSenderToSlover.SettingDataToSolver();
        });
    }
}
