using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine;
using R3;
using UnityEngine.UI;
using System.Collections.Generic;

public class StageButtonView : MonoBehaviour
{
    [SerializeField] Image _authorImage;
    [SerializeField] TextMeshProUGUI _stageText;
    [SerializeField] Button _button;

    [SerializeField] List<Sprite> _authorSprites;

    public void SetUP(StageButtonModel model)
    {
        PuzzleLevelData levelData = model.GetCurrentLevelData();
        var _authorIndex = levelData.authorName;
        _authorImage.sprite = _authorSprites[(int)_authorIndex];
        _stageText.text = levelData.levelName;

        _button.onClick.AddListener(() =>
        {
            // ステージ選択時の処理をここに追加
            Debug.Log($"ステージ {_stageText.text} が選択されました。");
        });
    }
}
