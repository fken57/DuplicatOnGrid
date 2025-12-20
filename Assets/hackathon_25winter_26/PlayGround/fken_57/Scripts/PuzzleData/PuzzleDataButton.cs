using UnityEngine;
using R3;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;
using UnityEditor.SearchService;
using UnityEngine.SceneManagement;

public class PuzzleDataButton : MonoBehaviour
{
    [SerializeField] private PuzzleDataSenderToSlover _puzzleDataSenderToSlover;
    [SerializeField] Button _button;

    void Start()
    {
        _button.onClick.AddListener(() =>
        {
            _puzzleDataSenderToSlover.SettingDataToSolver();
            SceneManager.LoadScene("solver_test");
        });
    }
}
