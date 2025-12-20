using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using R3;       

public class GridSpritesView : MonoBehaviour
{
    [SerializeField] Image _gridSprite;
    [SerializeField] List<Sprite> _gridSprites;

    public void SetUP(GridSpritesModel model)
    {
        GridString type = model.GetGridString();
        _gridSprite.sprite = _gridSprites[(int)type];
    }
}
