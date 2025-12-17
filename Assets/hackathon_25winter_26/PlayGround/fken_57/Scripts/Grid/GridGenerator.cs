using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq; // FirstOrDefaultを使うために必要

public class CreateGridCells : MonoBehaviour
{
    [SerializeField] GridCellModel _gridCellPrefab;
    [SerializeField] Transform _parentTransform;

    void Start()
    {
        GenerateGrid();
    }

    public void GenerateGrid()
    {
        // 1. お掃除
        foreach (Transform child in _parentTransform)
        {
            Destroy(child.gameObject);
        }

        if (DataHub.Instance == null) return;

        // 2. データの取得
        GridRow[] rows = DataHub.Instance.ReturnGridString();
        
        // 詳細データリストも取得しておく
        var doorBtns = DataHub.Instance.GetDoorButtons();
        var invBtns = DataHub.Instance.GetInventionButtons();
        var doors = DataHub.Instance.GetDoors();
        var warps = DataHub.Instance.GetWarpHoles();

        int height = rows.Length;
        int width = (height > 0) ? rows[0].columns.Length : 0;

        // 3. 生成ループ
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // 基本の型
                GridString type = rows[y].columns[x];
                Vector2Int pos = new Vector2Int(x+1, y+1);

                // ★詳細データがあるか検索してキーを作る
                InventoryKey key = FindDetailKey(type, pos, doorBtns, invBtns, doors, warps);

                // 生成
                var cell = Instantiate(_gridCellPrefab, _parentTransform);
                cell.name = $"Cell_{x}_{y}";
                
                // セットアップ (座標とキーを渡す)
                cell.Setup(key, x, y);
            }
        }
    }

    // 座標と型から詳細データを探してキーを作る関数
    private InventoryKey FindDetailKey(
        GridString type, 
        Vector2Int pos,
        List<ForDoorButtonData> doorBtns,
        List<ForInventionButtonData> invBtns,
        List<DoorData> doors,
        List<WarpHoleData> warps)
    {
        // 型に応じて検索
        switch (type)
        {
            case GridString.DAS: // ドアスイッチ
                var dBtn = doorBtns.FirstOrDefault(d => d.DoorButtonLocation == pos);
                if (dBtn != null) return dBtn.GetKey();
                break;

            case GridString.INV: // 反転ボタン
                var iBtn = invBtns.FirstOrDefault(i => i.InventionButtonLocation == pos);
                if (iBtn != null) return iBtn.GetKey();
                break;

            case GridString.DDD: // ドア
                var door = doors.FirstOrDefault(d => d.DoorLocation == pos);
                if (door != null) return door.GetKey();
                break;

            case GridString.WWW: // ワープ
                var warp = warps.FirstOrDefault(w => w.WarpHoleLocation == pos);
                if (warp != null) return warp.GetKey();
                break;
        }

        // 詳細データがなければ基本キーを返す
        return new InventoryKey(type);
    }
}