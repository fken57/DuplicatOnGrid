using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SOMappingFunction", menuName = "Scriptable Objects/SOMappingFunction")]
public class SOMappingFunction : ScriptableObject
{
    Dictionary<CellType,int> _dictionary = new Dictionary<CellType, int>();
    public Dictionary<CellType,int> CellTypeDictionary => _dictionary;

    public void InstantiateCellDictionary()
    {
        _dictionary = new Dictionary<CellType, int>();
    }

    public void SettingVCellDictionary(CellType _cellType,int _count)
    {
        _dictionary.Add(_cellType,_count);
    }
}
