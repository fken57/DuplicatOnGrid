using System.Collections.Generic;
using System.Threading;
using UnityEditor;
using UnityEngine;

public class CreateInventCells : MonoBehaviour
{
    [SerializeField] InventCellModel _inventoryCellModel;
    [SerializeField] Transform _parentTransform;

    void Start()
    {
        var _cellMap = DataHub.Instance.ReturnGridInventory();
        foreach(var entry in _cellMap)
        {
            SetInventory(entry.Key, entry.Value);
        }
    }
    void SetInventory(GridString gridString,int cellTypeCount)
    {
        var _cellModel=Instantiate(_inventoryCellModel,_parentTransform);
        _cellModel.AllSetup(gridString,cellTypeCount);
    }
    
}
