using R3;
using UnityEngine;
using UnityEngine.UI;

public class InventCellModel : MonoBehaviour
{
    // 変更通知機能付きのデータ変数
    [SerializeField] private SerializableReactiveProperty<int> _count;
    [SerializeField] private SerializableReactiveProperty<int> _id;
    [SerializeField] private SerializableReactiveProperty<GridString> _gridString;
    [SerializeField] private SerializableReactiveProperty<long> _threshold; // 命名規則合わせ(Weight)
    [SerializeField] private SerializableReactiveProperty<Conditions> _condition;

    [SerializeField] Button _button;
    [SerializeField] InventCellView _inventCellView;
    [SerializeField] InventBlackHoleID _inventBlackHoleID;

    // View側で購読するための公開プロパティ
    public ReadOnlyReactiveProperty<int> CountRp => _count;
    public ReadOnlyReactiveProperty<int> IdRp => _id;
    public ReadOnlyReactiveProperty<GridString> GridStringRp => _gridString;
    public ReadOnlyReactiveProperty<long> ThresholdRp => _threshold;
    public ReadOnlyReactiveProperty<Conditions> ConditionRp => _condition;

    // ★修正: InventoryKeyを使って全てのデータを初期化する
    public void AllSetup(InventoryKey key, int count)
    {
        // 1. 基本情報のセット
        _gridString.Value = key.Type;
        
        // Countは0以下にならないよう安全策をとっても良い
        _count.Value = Mathf.Max(0, count);

        // 2. 詳細情報のセット
        // InventoryKeyに入っている値をそのままRPに流し込みます。
        // View側で「IDが-1なら表示しない」などの判断を行います。
        _id.Value = key.Id;
        _threshold.Value = key.Weight;
        _condition.Value = key.Condition;
    }

    void Start()
    {
        // Viewに自分自身(Model)を渡して、View側でSubscribeしてもらう
        if(_inventCellView != null)
        {
            _inventCellView.SetUP(this);
            _inventBlackHoleID.SetUP(this);
        }
    }

    // --- 以下、操作・アクセス用メソッド ---

    public void DecreaseCount()
    {
        if (_count.Value > 0)
        {
            _count.Value--;
        }
    }

    public int GetCurrentCount()
    {
        return _count.Value;
    }

    public void SetCurrentCount(int inputInt)
    {
        _count.Value = inputInt;
    }
    
    // 現在の GridString を取得（プロパティ経由のほうがR3らしいですが、従来のメソッドも維持）
    public GridString GetGridString()
    {
        return _gridString.Value;
    }
    
    // GridString単体での更新が必要な場合
    public void SetGridString(GridString _inputGrid)
    {
        _gridString.Value = _inputGrid;
    }
    
    // 従来のセットアップ（後方互換性のため残すか、不要なら削除）
    public void AllSetup(GridString gridString, int count)
    {
        _gridString.Value = gridString;
        _count.Value = count; 
        // 初期値リセット
        _id.Value = -1;
        _threshold.Value = -1;
        _condition.Value = default;
    }
}