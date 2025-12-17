using NUnit.Framework.Constraints;
using UnityEngine;

public class OperationManager : MonoBehaviour
{
    public static OperationManager Instance;
    private InventCellModel _inventCellModel;
    public InventCellModel inventCellModel=> _inventCellModel;
    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    [SerializeField] GridString _firstClickedString;
    public GridString FirstClickedString => _firstClickedString;
    public void SetFirstClickedString(GridString _clickedString,InventCellModel _inputCellModel)
    {
        _firstClickedString=_clickedString;
        _inventCellModel = _inputCellModel;
    }

    public void InitFirstClickedString()
    {
        _firstClickedString = GridString.None;
        _inventCellModel = null;
    }
}
