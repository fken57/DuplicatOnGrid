using UnityEngine;
using R3;

public class GridCellModel : MonoBehaviour
{
    // データ変数
    [SerializeField] private SerializableReactiveProperty<GridString> _gridString = new(GridString.None);
    [SerializeField] private SerializableReactiveProperty<int> _id = new(-1);
    [SerializeField] private SerializableReactiveProperty<long> _threshold = new(-1);
    [SerializeField] private SerializableReactiveProperty<Conditions> _condition = new(default);

    // 公開プロパティ (Viewが購読する)
    public ReadOnlyReactiveProperty<GridString> GridStringRp => _gridString;
    public ReadOnlyReactiveProperty<int> IdRp => _id;
    public ReadOnlyReactiveProperty<long> ThresholdRp => _threshold;
    public ReadOnlyReactiveProperty<Conditions> ConditionRp => _condition;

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

        // データを流し込む
        _gridString.Value = key.Type;
        _id.Value = key.Id;
        _threshold.Value = key.Weight;
        _condition.Value = key.Condition;
    }

    // 後から型だけ変える場合（インベントリから置いたとき用）
    public void SetAllData(GridString type, int id, long weight, Conditions condition)
    {
        _gridString.Value = type;
        _id.Value = id;
        _threshold.Value = weight;
        _condition.Value = condition;
    }
    
    public void SetGridString(GridString inputString)
    {
        _gridString.Value = inputString;
        // 型だけ変えるときは他をリセット
        _id.Value = -1;
        _threshold.Value = -1;
        _condition.Value = default;
    }

    public GridString GetGridString() => _gridString.Value;
}