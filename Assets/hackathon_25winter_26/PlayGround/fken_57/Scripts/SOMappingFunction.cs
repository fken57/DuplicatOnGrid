using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "SOMappingFunction", menuName = "Scriptable Objects/SOMappingFunction")]
public class SOMappingFunction : ScriptableObject
{
    Dictionary<GridString,int> _dictionary = new Dictionary<GridString, int>();
    public Dictionary<GridString,int> GridStringDictionary => _dictionary;

    public void InstantiateGridDictionary()
    {
        _dictionary = new Dictionary<GridString, int>();
    }

    public void SettingVGridDictionary(GridString _gridString,int _count)
    {
        _dictionary.Add(_gridString,_count);
    }
}
