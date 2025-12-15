using R3;
using UnityEngine;

public class InventCellModel : MonoBehaviour
{
    [SerializeField] private SerializableReactiveProperty<int> _count;
    [SerializeField] private SerializableReactiveProperty<CellType> _cellType;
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



    public CellType GetCellType()

    {

        return _cellType.Value;

    }



    public void SetCellType(CellType inputCellType)

    {

        _cellType.Value=inputCellType;

    }
    public ReadOnlyReactiveProperty<int> CountRp => _count;
    public ReadOnlyReactiveProperty<CellType> CellTypeRp => _cellType;
}