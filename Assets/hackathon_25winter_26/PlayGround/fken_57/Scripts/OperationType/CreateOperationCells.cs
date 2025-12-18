using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class CreateOperationCells : MonoBehaviour
{
    [SerializeField] OperationCellModel _operationCellModel;
    [SerializeField] Transform _parentTransform;

    void Start()
    {
        var _cellMap = DataHub.Instance.ConvertOperationRow();
        foreach(var entry in _cellMap)
        {
            SetInventory(entry.Key, entry.Value);
        }
    }
    void SetInventory(OperationType operationType,int cellTypeCount)
    {
        var _cellModel=Instantiate(_operationCellModel,_parentTransform);
        _cellModel.AllSetup(operationType,cellTypeCount);
    }
    
}
