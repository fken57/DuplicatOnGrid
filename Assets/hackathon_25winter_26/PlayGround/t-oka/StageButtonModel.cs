using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using R3;
using Unity.VisualScripting;
using UnityEngine.UI;
using System;
using UnityEditor.SearchService;
using UnityEngine.SceneManagement;

public class StageButtonModel : MonoBehaviour
{
    [SerializeField] int _id;
    [SerializeField] PuzzleDataSender _soDataSender;
    private PuzzleLevelData _currentLevelData;
    [SerializeField] private StageButtonView _view;
    [SerializeField] Button _button;

    public void SetUP(int id)
    {
        _id = id;
        _currentLevelData = _soDataSender.levels[_id];
        _view.SetUP(this);
        _button.onClick.AddListener(() =>
        {
            _soDataSender.SetCurrentLevelIndex(_id);
            _currentLevelData = _soDataSender.levels[_id];
            // ステージ選択時の処理をここに追加
            Debug.Log($"ステージ {_currentLevelData.levelName} が選択されました。");
        });
    }

    public PuzzleLevelData GetCurrentLevelData()
    {
        return _currentLevelData;
    }

}
