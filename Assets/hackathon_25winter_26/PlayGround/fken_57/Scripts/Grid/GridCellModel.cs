using UnityEngine;
using R3;

public class GridCellModel : BaseCellModel
{
    // Properties are inherited from BaseCellModel

    [SerializeField] GridCellView _gridCellView;
    [SerializeField] GridBlackHoleID _gridBlackHoleID;

    public int X { get; private set; }
    public int Y { get; private set; }

    void Start()
    {
        if (_gridCellView != null)
        {
            _gridCellView.SetUP(this);
        }
        if (_gridBlackHoleID != null)
        {
            _gridBlackHoleID.SetUP(this);
        }
    }

    // ★修正: InventoryKey でまとめてセットアップ
    public void Setup(InventoryKey key, int x, int y)
    {
        X = x;
        Y = y;
        base.Setup(key);
    }

    // 後から型だけ変える場合（インベントリから置いたとき用）
    // BaseCellModelのSetAllDataを使用するため削除してもよいが、明示的に残すならそのままでもOK
    // ここではBaseの実装と同じなので削除してBaseのものを使う形式でも良いが、
    // 既存コードとの互換性を完全に保つため（もしあれば）、Baseに実装済みなので削除する。
    
    public override void SetGridString(GridString inputString)
    {
        base.SetGridString(inputString);
        // 型だけ変えるときは他をリセット (Grid特有の挙動)
        _id.Value = -1;
        _threshold.Value = -1;
        _condition.Value = default;
    }
}