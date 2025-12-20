using System.Collections.Generic;
using System.Threading;
using R3;
using TMPro;
using Unity.Multiplayer.Center.Common;
using UnityEngine;
using UnityEngine.UI;

public class OperationCellView : MonoBehaviour
{
    [Header("UI部品")]
    [SerializeField] TextMeshProUGUI _repeatCountText;
    [SerializeField] Image _operationImage;

    [Header("設定")]
    [SerializeField] private List<Sprite> _operationSprites;

    private readonly CompositeDisposable _disposables = new();

    public void SetUP(OperationCellModel model)
    {
    _disposables.Clear();

    // 1. 個数(Count)の変化を監視し、表示/非表示の土台を作る
    model.CountRp
        .Subscribe(count =>
        {
            bool hasValue = count > 0;
            _repeatCountText.text = hasValue ? $"{count}" : "";
            if(count >= 100)
            {
                _repeatCountText.text= "Inf";
            }
            
            // データがない時は画像を非表示にする
            if (!hasValue)
            {
                if (_operationImage != null) _operationImage.enabled = false;
            }
        })
        .AddTo(_disposables);

    // 2. 種類(Operation)の変化を監視し、画像を更新する
    model.OperationRp
        .Subscribe(opType =>
        {
                UpdateImage(_operationImage, _operationSprites, (int)opType);
        })
        .AddTo(_disposables);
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

    void OnDestroy()
    {
        _disposables.Dispose();
    }
}
