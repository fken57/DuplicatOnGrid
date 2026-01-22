using UnityEngine;
using R3;

public abstract class BaseCellModel : MonoBehaviour
{
    // 共通データ変数
    [SerializeField] protected SerializableReactiveProperty<GridString> _gridString = new(GridString.None);
    [SerializeField] protected SerializableReactiveProperty<int> _id = new(-1);
    [SerializeField] protected SerializableReactiveProperty<long> _threshold = new(-1);
    [SerializeField] protected SerializableReactiveProperty<Conditions> _condition = new(default);

    // 公開プロパティ (Viewが購読する)
    public ReadOnlyReactiveProperty<GridString> GridStringRp => _gridString;
    public ReadOnlyReactiveProperty<int> IdRp => _id;
    public ReadOnlyReactiveProperty<long> ThresholdRp => _threshold;
    public ReadOnlyReactiveProperty<Conditions> ConditionRp => _condition;

    // 共通セットアップ
    public virtual void Setup(InventoryKey key)
    {
        _gridString.Value = key.Type;
        _id.Value = key.Id;
        _threshold.Value = key.Weight;
        _condition.Value = key.Condition;
    }

    // 手動で全データをセットする場合
    public void SetAllData(GridString type, int id, long weight, Conditions condition)
    {
        _gridString.Value = type;
        _id.Value = id;
        _threshold.Value = weight;
        _condition.Value = condition;
    }

    // GridStringのみ更新する場合
    public virtual void SetGridString(GridString inputString)
    {
        _gridString.Value = inputString;
    }

    public GridString GetGridString() => _gridString.Value;
}
