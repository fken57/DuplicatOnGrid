using R3;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class OperationCellModel : MonoBehaviour
{
    [SerializeField] private SerializableReactiveProperty<int> _count;
    [SerializeField] private SerializableReactiveProperty<OperationType> _operationType;
    [SerializeField] Button _button;
    [SerializeField] OperationCellView _operationCellView;

    public OperationType operationType => _operationType.Value;
    public int Count => _count.Value;

    void Start()
    {
        _operationCellView.SetUP(this);
    }
    public void DecreaseCount()

    {
        if (_count.Value > 0)
        {
            _count.Value--;
        }
    }

    // 値を取得したいときはこう書きます
    public void SetCurrentCount(int inputInt)

    {
        _count.Value=inputInt;
    }
    public void SetOperationType(OperationType _inputOperator)
    {
        _operationType.Value=_inputOperator;
    }

    public void AllSetup(OperationType inputOperationType,int count)
    {
        _operationType.Value=inputOperationType;
        _count.Value=count;
    }
    public ReadOnlyReactiveProperty<int> CountRp => _count;
    public ReadOnlyReactiveProperty<OperationType> OperationRp => _operationType;
}
