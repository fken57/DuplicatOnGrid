using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System.Collections.Generic;
using R3;
using System;

public class GridBlackHoleID : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI BlackHoleID;

    private readonly CompositeDisposable _disposables = new();

    public void SetUP(GridCellModel model)
    {
        _disposables.Clear();

        Observable.CombineLatest(
            model.GridStringRp, 
            model.IdRp,
            (type,id)=>(type,id)
        )
        .Subscribe(state =>
        {
            UpdateBlackHoleID(state.type,state.id);
        })
        .AddTo(_disposables);
    }

    private void UpdateBlackHoleID(GridString type,int id)
    {
        if (type == GridString.WWW)
        {
            if (id > 0)
            {
                BlackHoleID.text = $"{id}";
                BlackHoleID.color = new Color(1.0f, 1.0f, 1.0f, 1.0f);//白色に変更
            }
            else
            {
                BlackHoleID.text =  $"{-id}";   
                BlackHoleID.color = new Color(0.0f, 0.0f, 0.0f, 1.0f);//黒色に変更
            }
        }
        else
        {
            BlackHoleID.text = "";
        }
    }

    void OnDestroy()
    {
        _disposables.Dispose();
    }
}
