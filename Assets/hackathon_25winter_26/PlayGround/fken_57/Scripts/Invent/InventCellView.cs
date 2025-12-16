using UnityEngine;
using UnityEngine.UI;
using TMPro;
using R3;
using System.Collections.Generic; // 画像リスト用

public class InventCellView : MonoBehaviour
{
    [Header("UI部品")]
    [SerializeField] TextMeshProUGUI _amountText;
    [SerializeField] Image _inventoryImage;
    [SerializeField] Button _button;

    [Header("設定")]
    [SerializeField] private List<Sprite> _typeSprites; 

    // 購読解除用（再利用される可能性がある場合は必要）
    private readonly CompositeDisposable _disposables = new();

    // ★ 引数で Model を受け取るようにします
    public void SetUP(InventCellModel model)
    {
        _disposables.Clear();

        // 1. 個数の監視 -> テキスト更新
        model.CountRp
            .Subscribe(count =>
            {
                _amountText.text = count > 0 ? $"x{count}" : "";
            
                _button.interactable = count > 0;
            })
            .AddTo(_disposables); // Viewが消えたら購読終了

        // 2. 種類の監視 -> 画像更新
        model.GridStringRp
            .Subscribe(type =>
            {
                // Enumを整数に変換して、リストから画像を取得する簡易ロジック
                int index = (int)type;
                if (index >= 0 && index < _typeSprites.Count)
                {
                    _inventoryImage.sprite = _typeSprites[index];
                    _inventoryImage.enabled = true;
                }
                else
                {
                    // 対応する画像がない（Noneなど）場合は非表示
                    _inventoryImage.enabled = false;
                }
            })
            .AddTo(_disposables);

        _button.onClick.AsObservable()
            .Subscribe(_ =>
            {
                // クリックされたらModelのメソッドを呼ぶ
                OperationManager.Instance.SetFirstClickedString(model.gridString,model);
                Debug.Log("ボタンが押されて数が減りました");
            })
            .AddTo(_disposables);
    }

    // オブジェクトが破棄される時に購読を確実に止める
    void OnDestroy()
    {
        _disposables.Dispose();
    }
}