using UnityEngine;
using UnityEngine.UI;
using TMPro;
using R3;
using System.Collections.Generic;

public class InventCellView : MonoBehaviour
{
    [Header("UI部品")]
    [SerializeField] TextMeshProUGUI _amountText;    // 個数 (x5)
    [SerializeField] TextMeshProUGUI _thresholdText; // 重み (W:10)
    [SerializeField] TextMeshProUGUI _idText;        // ID (ID:1)
    
    [SerializeField] Image _inventoryImage; // メイン画像
    [SerializeField] Image _ConditionImage; // 条件画像
    [SerializeField] Image _IdImage;        // ID画像 (★追加)
    [SerializeField] Image _PointerImage;    // ポインター画像
    [SerializeField] Button _button;

    [Header("設定")]
    [SerializeField] private List<Sprite> _typeSprites;      // GridString用
    [SerializeField] private List<Sprite> _conditionSprites; // Conditions用
    [SerializeField] private List<Sprite> _iDSprites;        // ID用 (★追加)

    private readonly CompositeDisposable _disposables = new();

    public void SetUP(InventCellModel model)
    {
        _disposables.Clear();

        // 1. 個数 (Count) の監視
        // 個数が0になったらボタン無効化＆全アイコン非表示にする
        model.CountRp
            .Subscribe(count =>
            {
                bool hasItem = count > 0;
                _amountText.text = hasItem ? $"x{count}" : "";
                _button.interactable = hasItem;
                
                // アイテムがないときはアイコン類も隠す（見た目をスッキリさせる）
                if (!hasItem)
                {
                    SetImageEnabled(_inventoryImage, false);
                    SetImageEnabled(_ConditionImage, false);
                    SetImageEnabled(_IdImage, false);
                }
                // ※アイテムがある場合の表示復帰は各Subscribeで行う
            })
            .AddTo(_disposables);

        // 2. メイン画像 (GridString)
        model.GridStringRp
            .Subscribe(type =>
            {
                // 個数があるときだけ更新・表示
                if (model.CountRp.CurrentValue > 0)
                {
                    UpdateImage(_inventoryImage, _typeSprites, (int)type);
                }
            })
            .AddTo(_disposables);

        // 3. 重み (Threshold)
        model.ThresholdRp
            .Subscribe(weight =>
            {
                _thresholdText.text = weight >= 0 ? $"W:{weight}" : "";
            })
            .AddTo(_disposables);
        
        // 4. ID (Text & Image)
        // IDの値が変わったら、テキストとアイコンの両方を更新する
        model.IdRp
            .Subscribe(id =>
            {
                _idText.text = id >= 0 ? $"ID:{id}" : "";

                if (model.CountRp.CurrentValue > 0)
                {
                    // IDが 1以上なら画像を表示 (0はNone扱いとする場合)
                    // リストのindexとIDが一致するかは要確認 (ID=1 が Element 0 なら id-1 を渡す)
                    // ここでは ID=1 が Element 1 にあると仮定
                    UpdateImage(_IdImage, _iDSprites, id);
                }
            })
            .AddTo(_disposables);

        // 5. 条件 (Condition)
        model.ConditionRp
            .Subscribe(cond =>
            {
                if (model.CountRp.CurrentValue > 0)
                {
                    UpdateImage(_ConditionImage, _conditionSprites, (int)cond);
                }
            })
            .AddTo(_disposables);

        // 6. ボタンクリック
        _button.onClick.AsObservable()
            .Subscribe(_ =>
            {
                var currentType = model.GridStringRp.CurrentValue;
                Debug.Log($"Item Clicked: {currentType}");
                OperationManager.Instance.SetFirstClickedString(currentType, model);
            })
            .AddTo(_disposables);

        // 7. ポインター表示 (選択中のアイテムを示す)
        Observable.CombineLatest(
            OperationManager.Instance.InventCellModelRb,
            model.CountRp,
            (selectedInstance, count) => (selectedInstance, count)
        )
        .Subscribe(x =>
        {
            bool isVisible = (x.selectedInstance == model) && (x.count > 0);
            SetImageEnabled(_PointerImage, isVisible);
        })
        .AddTo(_disposables);
    }

    // --- ヘルパーメソッド（コード重複を防ぐ） ---

    /// <summary>
    /// 指定されたリストからスプライトを取得してImageにセットする。
    /// インデックス外やnullの場合は非表示にする。
    /// </summary>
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

    void OnDestroy()
    {
        _disposables.Dispose();
    }
}