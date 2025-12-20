using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq; // FirstOrDefaultを使うために必要

public class CreateGridSprites : MonoBehaviour
{
    [SerializeField] PuzzleDataSender _puzzleDataSender;
    [SerializeField] GridSpritesModel _gridCellPrefab;
    [SerializeField] Transform _parentTransform;

    private PuzzleLevelData _currentLevelData;

    void Start()
    {
        _currentLevelData = _puzzleDataSender.GetCurrentLevelData();
        GenerateGrid();
    }

    public void GenerateGrid()
    {
        _currentLevelData = _puzzleDataSender.GetCurrentLevelData();
        // 1. お掃除
        foreach (Transform child in _parentTransform)
        {
            Destroy(child.gameObject);
        }

        // 2. データの取得
        GridRow[] rows = _currentLevelData.rows;
        

        int height = rows.Length;
        int width = (height > 0) ? rows[0].columns.Length : 0;

        // 3. 生成ループ
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                // 基本の型
                GridString type = rows[y].columns[x];
                Vector2Int pos = new Vector2Int(x, y);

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
        _puzzleDataSender.OnStageSelected += GenerateGrid;
    }

    void OnDisable()
    {
        // ★ オブジェクトが消えるときは登録を解除（メモリリーク防止）
        _puzzleDataSender.OnStageSelected -= GenerateGrid;
    }
}