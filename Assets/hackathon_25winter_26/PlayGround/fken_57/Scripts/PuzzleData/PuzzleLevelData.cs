using UnityEngine;

[CreateAssetMenu(fileName = "NewLevel", menuName = "Puzzle/Level Data")]
public class PuzzleLevelData : ScriptableObject
{
    [Header("ステージ設定")]
    public string levelName = "Stage 1";

    [Header("9x9 盤面データ")]
    // 行の配列 (縦方向)
    public GridRow[] rows = new GridRow[9]; // デフォルトで9確保

    // ■ アクセス用関数
    public GridString GetOneGrid(int x, int y)
    {
        if (y >= 0 && y < rows.Length && rows[y] != null)
        {
            if (x >= 0 && x < rows[y].columns.Length)
            {
                return rows[y].columns[x];
            }
        }
        return GridString.NAN;
    }

    public GridRow[] GetAllGrid()
    {
        return rows;
    }

    // ■ 右クリック > "Reset to 9x9" で枠を作る便利機能
    [ContextMenu("Reset to 9x9")]
    private void ResetGrid()
    {
        rows = new GridRow[9];
        for (int y = 0; y < 9; y++)
        {
            rows[y] = new GridRow();
            // 列の配列 (横方向) を確保
            rows[y].columns = new GridString[9];
            
            // 全てNANで埋める
            for (int x = 0; x < 9; x++)
            {
                rows[y].columns[x] = GridString.NAN;
            }
        }
        Debug.Log("9x9の枠を生成しました");
    }
}

// 行クラス (インスペクター表示用)
[System.Serializable]
public class GridRow
{
    // 列の配列
    public GridString[] columns = new GridString[9];
}