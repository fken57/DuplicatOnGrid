using UnityEngine;
using UnityEngine.UI;
using TMPro;
using R3;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using Unity.Collections;

public class InventCellView : MonoBehaviour
{
    [Header("UI部品")]
    [SerializeField] TextMeshProUGUI _amountText;    // 個数 (x5)
    [SerializeField] TextMeshProUGUI _thresholdText; // 重み (W:10)
    
    [SerializeField] Image _inventoryImage; // メイン画像
    [SerializeField] Image _ConditionImage; // 条件画像
    [SerializeField] Image _PointerImage;    // ポインター画像
    [SerializeField] Button _button;

    [Header("設定")]
    [SerializeField] private Sprite _blackHole;
    [SerializeField] private Sprite _whiteHole;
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
                _thresholdText.enabled = hasItem ? true : false;
                
                // アイテムがないときはアイコン類も隠す（見た目をスッキリさせる）
                if (!hasItem)
                {
                    SetImageEnabled(_inventoryImage, false);
                    SetImageEnabled(_ConditionImage, false);
                }
                // ※アイテムがある場合の表示復帰は各Subscribeで行う
            })
            .AddTo(_disposables);

        // 2. メイン画像 (GridString, Condition, Id, Count の組み合わせ)
        Observable.CombineLatest(
            model.GridStringRp,
            model.ConditionRp,
            model.IdRp,
            model.CountRp,
            (type, cond, id, count) => (type, cond, id, count)
        )
        .Subscribe(x =>
        {
            var (type, cond, id, count) = x;
            if(type== GridString.DAS)   _inventoryImage.transform.localScale = new UnityEngine.Vector3(1,1,1);
            if(type== GridString.INV)   _ConditionImage.transform.localScale = new UnityEngine.Vector3(1,1,1);

            // 個数が 0 以下の場合は非表示
            if (count <= 0)
            {
                SetImageEnabled(_inventoryImage, false);
                return;
            }

            if (type == GridString.DAS)
            {
                int spriteIndex = -1;

                // 条件とIDからインデックスを特定
                if (cond == Conditions.Equal)
                {
                    spriteIndex = id - 1; // ID:1->0, ID:2->1, ID:3->2
                }
                else if (cond == Conditions.MoreAndEqual)
                {
                    spriteIndex = id + 2; // ID:1->3, ID:2->4, ID:3->5
                }

                // 画像を更新（範囲外なら自動で非表示になる）
                UpdateImage(_inventoryImage, _conditionSprites, spriteIndex);
                _inventoryImage.rectTransform.localScale = new Vector3(-1, 1, 1);
            }
            else if(type == GridString.WWW){
                if(model.IdRp.CurrentValue>=1) _inventoryImage.sprite = _blackHole;
                if(model.IdRp.CurrentValue<=-1) _inventoryImage.sprite = _whiteHole;
            }
            else
            {
                // INV以外の場合、通常のタイプスプライトを使用
                UpdateImage(_inventoryImage, _typeSprites, (int)type);
            }
        })
        .AddTo(_disposables);

        // 3. 重み (Threshold)
        model.ThresholdRp
            .Subscribe(weight =>
            {
                _thresholdText.text = weight >= 0 ? $"{weight}" : "";
            })
            .AddTo(_disposables);

        // 5. 条件 (Condition) の監視
        model.ConditionRp
        .Subscribe(cond =>
        {
            // 個数が 0 以下の場合は、条件以前に何も表示しない
            if (model.CountRp.CurrentValue <= 0)
            {
                SetImageEnabled(_ConditionImage, false);
                return;
            }

            // INV の場合のみアイコンを表示する
            var type = model.GridStringRp.CurrentValue;
            if (type == GridString.INV)
            {
                _ConditionImage.transform.localScale = new UnityEngine.Vector3(-1,1,1);
                SetImageEnabled(_ConditionImage, true);
                var spriteIndex=-1;

                // 条件とIDからインデックスを特定
                if (cond == Conditions.Equal)
                {
                    spriteIndex = 0; // ID:1->0,
                }
                else if (cond == Conditions.MoreAndEqual)
                {
                    spriteIndex = 3; // ID:1->3
                }

                // 画像を更新（範囲外なら自動で非表示になる）
                UpdateImage(_ConditionImage, _conditionSprites, spriteIndex);
            }
            else
            {
                // DAS/INV 以外なら確実に非表示にする
                SetImageEnabled(_ConditionImage, false);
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