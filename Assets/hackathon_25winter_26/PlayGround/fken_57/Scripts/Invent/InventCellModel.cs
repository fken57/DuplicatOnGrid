using R3;
using UnityEngine;
using UnityEngine.UI;

public class InventCellModel : BaseCellModel
{
    // 変更通知機能付きのデータ変数
    [SerializeField] private SerializableReactiveProperty<int> _count;
    // Other properties inherited from BaseCellModel

    [SerializeField] Button _button;
    [SerializeField] InventCellView _inventCellView;
    [SerializeField] InventBlackHoleID _inventBlackHoleID;

    // View側で購読するための公開プロパティ
    public ReadOnlyReactiveProperty<int> CountRp => _count;

    // ★修正: InventoryKeyを使って全てのデータを初期化する
    public void AllSetup(InventoryKey key, int count)
    {
        // 1. 基本情報のセット(Base)
        base.Setup(key);
        
        // Countは0以下にならないよう安全策をとっても良い
        _count.Value = Mathf.Max(0, count);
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
    
    // GetGridString is inherited
    
    // SetGridString is inherited
    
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