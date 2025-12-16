using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CreateInventCells : MonoBehaviour
{
    [SerializeField] GameObject _inventoryCellSlot;
    [SerializeField] SOMappingFunction _SOMappingFunction;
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
        var _gameObject=Instantiate(_inventoryCellSlot,_parentTransform);
        var _gameObjectModel = _gameObject.GetComponent<InventCellModel>();
        _gameObjectModel.SetGridString(gridString);
        _gameObjectModel.SetCurrentCount(cellTypeCount);
    }
    
}
