using NUnit.Framework.Constraints;
using R3;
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
    [SerializeField] SerializableReactiveProperty<GridString> _firstClickedString;
    public ReadOnlyReactiveProperty<GridString> FirstClickedStringRb => _firstClickedString;
    public void SetFirstClickedString(GridString _clickedString,InventCellModel _inputCellModel)
    {
        _firstClickedString.Value=_clickedString;
        _inventCellModel = _inputCellModel;
    }

    public void InitFirstClickedString()
    {
        _firstClickedString.Value = GridString.None;
        _inventCellModel = null;
    }
}
