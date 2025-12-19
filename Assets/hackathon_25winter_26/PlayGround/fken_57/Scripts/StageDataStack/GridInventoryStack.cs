using System.Collections.Generic;
using UnityEngine;

public class GridInventoryStack : MonoBehaviour
{
    public static GridInventoryStack Instance;

    private LinkedList<Vector2Int> _gridInventoryStack = new();
    [SerializeField] int _maxStackSize = 20;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PushGridInventory(Vector2Int gridInventory)
    {
        if (_gridInventoryStack.Count >= _maxStackSize)
        {
            _gridInventoryStack.RemoveFirst();
        }
        _gridInventoryStack.AddLast(gridInventory);
    }

    public Vector2Int PopGridInventory()
    {
        if (_gridInventoryStack.Count == 0)
        {
            return new Vector2Int(-1, -1);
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
