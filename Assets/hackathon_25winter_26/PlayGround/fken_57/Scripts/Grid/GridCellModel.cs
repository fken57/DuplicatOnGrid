using UnityEngine;
using R3;
using Unity.Collections;

public class GridCellModel : MonoBehaviour
{
    [SerializeField] SerializableReactiveProperty<GridString> _gridString=new SerializableReactiveProperty<GridString>(GridString.None);
    public ReadOnlyReactiveProperty<GridString> gridStringRb => _gridString;

    [SerializeField] GridCellView _gridCellView;

    void Start()
    {
        _gridCellView.SetUP(this);
    }

    public void SetGridString(GridString _inputString)
    {
        _gridString.Value = _inputString;
    }

    public GridString GetGridString()
    {
        return _gridString.Value;
    }

    public int X {get;private set;}
    public int Y {get;private set;}

    public void Setup(GridString _inputString,int x, int y)
    {
        _gridString.Value = _inputString;
        X = x;
        Y = y;
    }
}
