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
        _SOMappingFunction.SettingVCellDictionary(CellType.BLeftUp,4);
        _SOMappingFunction.SettingVCellDictionary(CellType.BLeftRight,6);
        var _cellMap=_SOMappingFunction.CellTypeDictionary;
        foreach(var entry in _cellMap)
        {
            SetInventory(entry.Key, entry.Value);
        }
    }
    void SetInventory(CellType cellType,int cellTypeCount)
    {
        var _gameObject=Instantiate(_inventoryCellSlot,_parentTransform);
        var _gameObjectModel = _gameObject.GetComponent<InventCellModel>();
        _gameObjectModel.SetCellType(cellType);
        _gameObjectModel.SetCurrentCount(cellTypeCount);
    }
    
}
