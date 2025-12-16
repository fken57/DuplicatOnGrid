using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic; // 画像リスト用
using R3;

public class GridCellView : MonoBehaviour
{
    [SerializeField] Image _inventoryImage;
    [SerializeField] Button _button;

    [Header("設定")]
    [SerializeField] private List<Sprite> _typeSprites; 

    private readonly CompositeDisposable _disposables = new();

    public void SetUP(GridCellModel model)
    {
        _disposables.Clear();

        model.gridStringRb
            .Subscribe(type =>
            {
                int index = (int) type;
                _button.interactable = type == GridString.NAN;
                if(index >= 0 && index < _typeSprites.Count)
                {
                    _inventoryImage.sprite = _typeSprites[index];
                    _inventoryImage.enabled=true;
                }
                else
                {
                    _inventoryImage.enabled = false;
                }
            })
            .AddTo(_disposables);
        
        _button.onClick.AsObservable()
              .Subscribe(_ =>
              {
                  Debug.Log("ボタンを押したね（笑）");
                  if(OperationManager.Instance.FirstClickedString != GridString.None)
                  {
                    model.SetGridString(OperationManager.Instance.FirstClickedString);
                    var _inventModel = OperationManager.Instance.inventCellModel;
                    _inventModel.DecreaseCount();
                    OperationManager.Instance.InitFirstClickedString();
                    var x=model.X;
                    var y=model.Y;
                    var _type=model.GetGridString();
                    DataHub.Instance.SetGridType(x,y,_type);
                  }
              })
              .AddTo(_disposables);
    }

    void OnDestroy()
    {
        _disposables.Dispose();
    }
}
