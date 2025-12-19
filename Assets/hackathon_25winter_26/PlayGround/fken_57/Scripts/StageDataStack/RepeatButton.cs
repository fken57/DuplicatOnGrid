using UnityEngine;
using R3;
using UnityEngine.UI;

public class RepeatButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private CreateGridCells _gridGenerator;
    [SerializeField] private CreateInventCells _inventGenerator;
    void Start()
    {
        _button.onClick.AddListener(() =>
        {
            if (GridInventoryStack.Instance.IsEmpty()) return;

            Vector2Int gridPos = GridInventoryStack.Instance.PopGridInventory();

            DataHub.Instance.RegisterItemInverse(gridPos);

            _gridGenerator.GenerateGrid();
            _inventGenerator.Start();
        });
    }
}
