using System.Collections.Generic;
using UnityEngine;

public class GridInventoryStack : MonoBehaviour
{
    public static GridInventoryStack Instance;

    private LinkedList<RuntimeGridInventory> _gridInventoryStack = new();
    [SerializeField] int _maxStackSize = 20;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PushGridInventory(RuntimeGridInventory gridInventory)
    {
        if (_gridInventoryStack.Count >= _maxStackSize)
        {
            _gridInventoryStack.RemoveFirst();
        }
        _gridInventoryStack.AddLast(gridInventory);
    }

    public RuntimeGridInventory PopGridInventory()
    {
        if (_gridInventoryStack.Count == 0)
        {
            return null;
        }
        var topInventory = _gridInventoryStack.Last.Value;
        _gridInventoryStack.RemoveLast();
        return topInventory;
    }

    public bool IsEmpty()
    {
        return _gridInventoryStack.Count == 0;
    }

    public void ClearStack()
    {
        _gridInventoryStack.Clear();
    }
}

[System.Serializable]
public class RuntimeGridInventory
{
    public GridRow[] gridRows;
    public Dictionary<InventoryKey,int> InventoryDict;
    public GridString currentPlacingGridString;
    public InventCellModel currentPlacingInventCellModel;
}
