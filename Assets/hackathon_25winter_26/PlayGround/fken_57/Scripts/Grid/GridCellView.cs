using UnityEngine;
using UnityEngine.UI;
using TMPro; 
using System.Collections.Generic;
using R3;
using System;

public class GridCellView : MonoBehaviour
{
    [SerializeField] Image _inventoryImage;
    [SerializeField] Button _button;
    [SerializeField] TextMeshProUGUI _infoText;
    [SerializeField] Image _conditionImage;

    [Header("設定")]
    [SerializeField] Sprite _blackHole;
    [SerializeField] Sprite _whiteHole;
    [SerializeField] private List<Sprite> _typeSprites;
    [SerializeField] private List<Sprite> _conditionSprites;
    [SerializeField] private ForbiddenArea _forbiddenArea;

    [SerializeField] private List<Sprite> _doorSprites;

    private readonly CompositeDisposable _disposables = new();

    public void SetUP(GridCellModel model)
    {
        _disposables.Clear();

        // ★ デバッグ用：Modelの初期状態をログ出力
        Debug.Log($"[GridCellView] Setup at ({model.X}, {model.Y})");

        // 1. 全てのプロパティの変化を監視する
        // GridString, ID, 閾値, 条件のどれかが変わるたびにViewを更新
        Observable.CombineLatest(
            model.GridStringRp, 
            model.IdRp, 
            model.ThresholdRp, 
            model.ConditionRp,
            (type, id, threshold, cond) => (type, id, threshold, cond)
        )
        .Subscribe(state =>
        {
            // ★ デバッグログ：どの値が流れてきたかを表示
            Debug.Log($"[GridCellView] Update detected: Type={state.type}, ID={state.id}, Weight={state.threshold}, Cond={state.cond}");

            UpdateView(state.type, state.id, state.threshold, state.cond);
        })
        .AddTo(_disposables);

        // 2. クリックイベント
        _button.onClick.AsObservable()
            .Subscribe(_ => HandleClick(model))
            .AddTo(_disposables);
    }

    private void UpdateView(GridString type, int id, long weight, Conditions cond)
    {

        if (_inventoryImage != null) _inventoryImage.rectTransform.localScale = Vector3.one;
        if (_conditionImage != null) _conditionImage.rectTransform.localScale = Vector3.one;
        // A. ボタンの有効化判定
        _button.interactable = (type == GridString.NAN);

        // B. メイン画像 (_inventoryImage) の更新
        if (type == GridString.DAS)
        {
            // 分裂ギミックの表示ロジック
            int spriteIndex = (cond == Conditions.MoreAndEqual) ? id + 2 : id - 1;
            LogSpriteAccess("_inventoryImage (DAS)", _conditionSprites, spriteIndex);
            UpdateImage(_inventoryImage, _conditionSprites, spriteIndex);
            _inventoryImage.rectTransform.localScale = new Vector3(-1, 1, 1);
        }
        else if(type == GridString.WWW)
        {
            if(id >= 1) _inventoryImage.sprite = _blackHole;
            if(id <= -1) _inventoryImage.sprite =_whiteHole;
        }
        else if(type == GridString.DDD)
        {
            UpdateImage(_inventoryImage,_doorSprites,id);
        }
        else
        {
            int typeIndex = (int)type;
            LogSpriteAccess("_inventoryImage (Type)", _typeSprites, typeIndex);
            UpdateImage(_inventoryImage, _typeSprites, typeIndex);
        }

        // C. 条件アイコン (_conditionImage) の更新
        if (type == GridString.INV)
        {
            SetImageEnabled(_conditionImage, true);
            int condIndex = (cond == Conditions.MoreAndEqual) ? 3 : 0;
            // IDによるオフセット（必要なら加算）
            LogSpriteAccess("_conditionImage (INV)", _conditionSprites, condIndex);
            UpdateImage(_conditionImage, _conditionSprites, condIndex);
            _conditionImage.rectTransform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            SetImageEnabled(_conditionImage, false);
        }

        // D. テキスト更新
        _infoText.text = (weight > 0) ? weight.ToString() : "";
    }

    private void HandleClick(GridCellModel model)
    {
        var opMgr = OperationManager.Instance;
        var heldType = opMgr.FirstClickedStringRb.CurrentValue;

        if (heldType == GridString.None || heldType == GridString.NAN) return;

        var srcModel = opMgr.InventCellModelRb.CurrentValue;
        if (srcModel == null) return;

        // 禁止エリアチェック
        bool canPut = _forbiddenArea.IsPutableOnEmptyCell(new Vector2Int(model.X, model.Y));
        Debug.Log($"[GridCellView] Try Put: {heldType} at ({model.X},{model.Y}). Allowed={canPut}");

        if (canPut)
        {
            model.SetAllData(
                srcModel.GridStringRp.CurrentValue,
                srcModel.IdRp.CurrentValue,
                srcModel.ThresholdRp.CurrentValue,
                srcModel.ConditionRp.CurrentValue
            );

            PushToKey(model.X, model.Y);
            srcModel.DecreaseCount();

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

    // --- デバッグ支援メソッド ---

    private void LogSpriteAccess(string label, List<Sprite> sprites, int index)
    {
        if (sprites == null)
            Debug.LogError($"[GridCellView] {label}: Sprite list is NULL!");
        else if (index < 0 || index >= sprites.Count)
            Debug.LogWarning($"[GridCellView] {label}: Index {index} is out of range (List size: {sprites.Count})");
    }

    private void UpdateImage(Image targetImage, List<Sprite> sprites, int index)
    {
        if (targetImage == null) return;

        if (sprites != null && index >= 0 && index < sprites.Count && sprites[index] != null)
        {
            targetImage.sprite = sprites[index];
            targetImage.enabled = true;
        }
        else
        {
            targetImage.enabled = false;
        }
    }

    private void SetImageEnabled(Image image, bool isEnabled)
    {
        if (image != null) image.enabled = isEnabled;
    }

    public void PushToKey(int X, int Y)
    {
        GridInventoryStack.Instance.PushGridInventory(new Vector2Int(X, Y));
    }

    void OnDestroy()
    {
        _disposables.Dispose();
    }
}