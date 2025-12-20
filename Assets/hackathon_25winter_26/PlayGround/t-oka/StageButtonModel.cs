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
    private string _stageTitle;
    private AuthorIcon _authorIcon = AuthorIcon.None;
    [SerializeField] private StageButtonView _view;
    [SerializeField] Button _button;

    public void SetUP(int id)
    {
        _id = id;
        if (_soDataSender != null && _soDataSender.TryGetStageHeader(_id, out string title, out AuthorIcon author))
        {
            _stageTitle = title;
            _authorIcon = author;
        }
        else
        {
            _stageTitle = $"Stage {_id}";
            _authorIcon = AuthorIcon.None;
        }
        _view.SetUP(this);
        _button.onClick.AddListener(() =>
        {
            _soDataSender.SetCurrentLevelIndex(_id);
            // ステージ選択時の処理をここに追加
            Debug.Log($"ステージ {_stageTitle} が選択されました。");
        });
    }

    public string GetStageTitle() => _stageTitle;

    public AuthorIcon GetAuthorIcon() => _authorIcon;

}
