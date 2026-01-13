using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using R3;
using UnityEngine;

public class StageInformationView : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI _stageTitleText;
    [SerializeField] List<Sprite> _authorIconSprites;

    public void SetUP(StageInformationModel model)
    {
        // 2. StageTitleの監視と更新
        model.StageTitleRp
            .Subscribe(title =>
            {
                _stageTitleText.text = title;
            });
    }
}
