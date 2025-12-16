using R3;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class InventCellModel : MonoBehaviour
{
    [SerializeField] private SerializableReactiveProperty<int> _count;
    [SerializeField] private SerializableReactiveProperty<GridString> _gridString;
    [SerializeField] Button _button;
    [SerializeField] InventCellView _inventCellView;

    public GridString gridString => _gridString.Value;
    void Start()
    {
        _inventCellView.SetUP(this);
    }
    // 外部（ボタンなど）から呼べるように public にします

    public void DecreaseCount()

    {
        if (_count.Value > 0)
        {
            _count.Value--;
        }
    }

    // 値を取得したいときはこう書きます
    public int GetCurrentCount()

    {
        return _count.Value;
    }
    public void SetCurrentCount(int inputInt)

    {
        _count.Value=inputInt;
    }
    public GridString GetGridString()

    {
        return _gridString.Value;
    }
    public void SetGridString(GridString _inputGrid)
    {
        _gridString.Value=_inputGrid;
    }

    public void AllSetup(GridString gridString,int count)
    {
        _gridString.Value=gridString;
        _count.Value=count;
    }
    public ReadOnlyReactiveProperty<int> CountRp => _count;
    public ReadOnlyReactiveProperty<GridString> GridStringRp => _gridString;
}