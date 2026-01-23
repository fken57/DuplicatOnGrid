using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

public class StageButtonModel : MonoBehaviour
{
    [SerializeField] int _id;
    [SerializeField] PuzzleDataSender _soDataSender;
    private string _stageTitle;
    private AuthorIcon _authorIcon = AuthorIcon.None;
    [SerializeField] private StageButtonView _view;
    [SerializeField] Button _button;
    [SerializeField] long stage_difficulty;

    private List<Color> diffcolor = new List<Color>(){new Color(0.5f,0.5f,0.5f,1.0f), new Color(120f/256f,60f/256f,15f/256f,1f), new Color(0,195/256f,14/256f,1.0f), new Color(0,1,1,1), Color.blue, new Color(214/256f, 214/256f, 0, 1f), new Color(1f,0.5f,0f,1f), Color.red, new Color(255/256f, 0, 191/256f, 1f), new Color(149/256f, 0f, 256/256f, 1f), Color.black};

    public void SetUP(int id)
    {
        _id = id;
        if (_soDataSender != null && _soDataSender.TryGetStageHeader(_id, out string title, out long difficulty_atcoder))
        {
            _stageTitle = title;
            stage_difficulty = difficulty_atcoder;
        }
        else
        {
            _stageTitle = $"Stage {_id}";
            stage_difficulty = 1321;
        }

        GameObject circle = gameObject.transform.GetChild(2).gameObject.transform.GetChild(0).gameObject;
        GameObject height = gameObject.transform.GetChild(1).gameObject.transform.GetChild(0).gameObject;

        long coloridx = Math.Min(stage_difficulty/400, diffcolor.Count-1);
        long propotion = (stage_difficulty%400)/4;

        circle.GetComponent<Image>().color = diffcolor[(int)coloridx];
        height.GetComponent<Image>().color = diffcolor[(int)coloridx];
        height.transform.localPosition = new Vector3(0,propotion-100, 0);

        gameObject.transform.GetChild(3).GetComponent<DifficultyDisplayer>().InitDisplayer(stage_difficulty);

        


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
