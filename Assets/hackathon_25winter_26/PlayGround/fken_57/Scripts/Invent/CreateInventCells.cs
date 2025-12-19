using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class CreateInventCells : MonoBehaviour
{
    [SerializeField] InventCellModel _inventoryCellModel;
    [SerializeField] Transform _parentTransform;

    public void Start()
    {
        // ★変更: 詳細な情報（ID, 重みなど）を含む辞書を取得
        Dictionary<InventoryKey, int> _detailedMap = DataHub.Instance.GetDetailedInventoryCounts();
        foreach (Transform child in _parentTransform)
        {
            // すでに削除予約が入っているものを除外して即座に消去
            Destroy(child.gameObject);
        }

        foreach(var entry in _detailedMap)
        {
            // entry.Key は InventoryKey 構造体
            // entry.Value は 個数 (int)
            SetInventory(entry.Key, entry.Value);
        }
    }

    // ★変更: 引数を GridString から InventoryKey に変更
    void SetInventory(InventoryKey key, int cellTypeCount)
    {
        var _cellModel = Instantiate(_inventoryCellModel, _parentTransform);
        
        // ★InventCellModel 側にも修正が必要です（後述）
        _cellModel.AllSetup(key, cellTypeCount);
    }
}