using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using R3;
using UnityEngine;

public class StageInformationView : MonoBehaviour
{
    [SerializeField] Image _authorIconImage;
    [SerializeField] TextMeshProUGUI _stageTitleText;
    [SerializeField] List<Sprite> _authorIconSprites;

    public void SetUP(StageInformationModel model)
    {
        // 1. AuthorIconの監視と更新
        model.AuthorIconRp
            .Subscribe(authorIcon =>
            {
                if (_authorIconSprites != null && (int)authorIcon >= 0 && (int)authorIcon < _authorIconSprites.Count)
                {
                    _authorIconImage.sprite = _authorIconSprites[(int)authorIcon];
                    _authorIconImage.enabled = true;
                }
                else
                {
                    _authorIconImage.enabled = false;
                }
            });

        // 2. StageTitleの監視と更新
        model.StageTitleRp
            .Subscribe(title =>
            {
                _stageTitleText.text = title;
            });
    }
}
