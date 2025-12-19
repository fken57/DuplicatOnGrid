using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System.Collections.Generic;
using R3;
using Unity.VisualScripting;

public class GridCellView : MonoBehaviour
{
    [SerializeField] Image _inventoryImage;
    [SerializeField] Button _button;

    // ★追加: IDや条件を表示するためのUI
    [SerializeField] TextMeshProUGUI _infoText; // IDや重みを出す用
    [SerializeField] Image _conditionImage;     // 条件アイコン用

    [Header("設定")]
    [SerializeField] private List<Sprite> _typeSprites;
    [SerializeField] private List<Sprite> _conditionSprites; // 条件用画像リスト
    [SerializeField] private ForbiddenArea _forbiddenArea;
    private readonly CompositeDisposable _disposables = new();

    public void SetUP(GridCellModel model)
    {
        _disposables.Clear();

        // 1. メイン画像の更新
        model.GridStringRp
            .Subscribe(type =>
            {
                int index = (int)type;
                _button.interactable = (type == GridString.NAN); // NANなら置ける

                if (_typeSprites != null && index >= 0 && index < _typeSprites.Count)
                {
                    _inventoryImage.sprite = _typeSprites[index];
                    _inventoryImage.enabled = true;
                }
                else
                {
                    _inventoryImage.enabled = false;
                }
            })
            .AddTo(_disposables);

        // 2. 詳細情報 (ID, 重み) のテキスト表示
        Observable.CombineLatest(
            model.GridStringRp, 
            model.IdRp, 
            model.ThresholdRp, 
            (type, id, weight) => (type, id, weight))
            .Subscribe(x =>
            {
                if (_infoText == null) return;

                if (x.id > 0)
                {
                    _infoText.text = $"ID:{x.id}";
                }
                else if (x.type == GridString.INV && x.weight >= 0)
                {
                    _infoText.text = $"W:{x.weight}";
                }
                else
                {
                    _infoText.text = "";
                }
            })
            .AddTo(_disposables);

        // 3. 条件アイコンの表示
        if (_conditionImage != null)
        {
            model.ConditionRp
                .Subscribe(cond =>
                {
                    int index = (int)cond;
                    if (_conditionSprites != null && index >= 0 && index < _conditionSprites.Count)
                    {
                        _conditionImage.sprite = _conditionSprites[index];
                        _conditionImage.enabled = true;
                    }
                    else
                    {
                        _conditionImage.enabled = false;
                    }
                })
                .AddTo(_disposables);
        }

        // 4. クリック時の処理 (インベントリから置く)
        _button.onClick.AsObservable()
            .Subscribe(_ =>
            {
                var opMgr = OperationManager.Instance;
                
                // 何かを持っているなら置く
                if (opMgr.FirstClickedStringRb.CurrentValue != GridString.None && opMgr.FirstClickedStringRb.CurrentValue != GridString.NAN)
                {
                    var srcModel = opMgr.InventCellModelRb.CurrentValue;
                    if (srcModel != null && _forbiddenArea.IsPutableOnEmptyCell(new Vector2Int(model.X, model.Y)))// 禁止エリアチェック
                    {
                        // データを引き継いでセット
                        model.SetAllData(
                            srcModel.GridStringRp.CurrentValue,
                            srcModel.IdRp.CurrentValue,
                            srcModel.ThresholdRp.CurrentValue,
                            srcModel.ConditionRp.CurrentValue
                        );
                        // ★追加: 操作履歴にプッシュ
                        PushToKey(model.X,model.Y);

                        // インベントリを減らす
                        srcModel.DecreaseCount();

                        // DataHubへ登録 (重要)
                        DataHub.Instance.RegisterItem(
                            model.X, model.Y, 
                            model.GridStringRp.CurrentValue,
                            model.IdRp.CurrentValue,
                            model.ThresholdRp.CurrentValue,
                            model.ConditionRp.CurrentValue
                        );

                        if (srcModel.GetCurrentCount() <= 0)
                        {
                            opMgr.InitFirstClickedString();
                        }
                    }
                }
            })
            .AddTo(_disposables);
    }

        public void PushToKey(int X,int Y)
    {
        GridInventoryStack.Instance.PushGridInventory(new Vector2Int(X, Y));
    }

    void OnDestroy()
    {
        _disposables.Dispose();
    }
}