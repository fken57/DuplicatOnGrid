using UnityEngine;
using System.Collections.Generic;

public class CreateGridSprites : MonoBehaviour
{
    [SerializeField] PuzzleDataSender _puzzleDataSender;
    [SerializeField] GridSpritesModel _gridCellPrefab;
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

        if (_puzzleDataSender == null)
        {
            Debug.LogWarning("CreateGridSprites: PuzzleDataSender が未設定です");
            return;
        }

        if (!_puzzleDataSender.TryGetCurrentGridRows(out GridRow[] rows) || rows == null)
        {
            Debug.LogWarning("CreateGridSprites: グリッドデータを取得できませんでした");
            return;
        }

        // 2. データの取得
        int height = rows.Length;

        // 3. 生成ループ
        for (int y = 0; y < height; y++)
        {
            if (rows[y] == null || rows[y].columns == null)
            {
                continue;
            }

            int width = rows[y].columns.Length;
            for (int x = 0; x < width; x++)
            {
                // 基本の型
                GridString type = rows[y].columns[x];

                // 生成
                var cell = Instantiate(_gridCellPrefab, _parentTransform);
                cell.name = $"Cell_{x}_{y}";
                
                // セットアップ (座標とキーを渡す)
                cell.Setup(type);
            }
        }
    }

    void OnEnable()
    {
        // ★ PuzzleDataSenderのイベントに自分のGenerateGridを登録
        if (_puzzleDataSender != null)
        {
            _puzzleDataSender.OnStageSelected += GenerateGrid;
        }
    }

    void OnDisable()
    {
        // ★ オブジェクトが消えるときは登録を解除（メモリリーク防止）
        if (_puzzleDataSender != null)
        {
            _puzzleDataSender.OnStageSelected -= GenerateGrid;
        }
    }
}