using System.Collections.Generic;
using UnityEngine;
using System.Linq;

[CreateAssetMenu(fileName = "NewLevel", menuName = "Puzzle/Level Data")]
public class PuzzleLevelData : ScriptableObject
{
    [Header("ステージ設定")]
    public string levelName = "Stage 1";
    public int difficulty_atcoder = 1321;
    public AuthorIcon authorName;

    [Header("9x9 盤面データ")]
    // 行の配列 (縦方向)
    public GridRow[] rows = new GridRow[9]; // デフォルトで9確保

    public List<GridCountPair> inventoryData = new List<GridCountPair>();

    public List<OperationType> OperationData = new List<OperationType>();
    public List<Brackets> Brackets = new List<Brackets>();
    public GoalConditions _goalCondition= new GoalConditions();

    public List<ForDoorButtonData> _DoorButtonData = new List<ForDoorButtonData>();

    public List<ForInventionButtonData> _InventionButtonData = new List<ForInventionButtonData>();

    public List<DoorData> _DoorData = new List<DoorData>();

    public List<WarpHoleData> _WarpHoleData = new List<WarpHoleData>();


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


    public int GetInventoryCount(GridString type)
    {
        // リストの中から type が一致するものを探す
        foreach (var data in inventoryData)
        {
            if (data.type == type) return data.count;
        }
        return 0; // 見つからなければ0個
    }

    /// <summary>
    /// データ全体を Dictionary として取得したい場合
    /// </summary>
    public Dictionary<GridString, int> GetInventoryAsDict()
    {
        // 重複キーがあるとエラーになるので、GroupByなどで対策するか、運用で気をつける
        // ここでは簡易的に ToDictionary を使用
        Dictionary<GridString, int> dict = new Dictionary<GridString, int>();
        
        foreach(var data in inventoryData)
        {
            if (!dict.ContainsKey(data.type))
            {
                dict.Add(data.type, data.count);
            }
        }
        return dict;
    }

    public List<OperationType> GetOperationString()
    {
        return OperationData;
    }

    public List<Brackets> GetBrackets()
    {
        return Brackets;
    }

    public GoalConditions GetGoalConditions()
    {
        return _goalCondition;
    }
}
// 行クラス (インスペクター表示用)
[System.Serializable]
public class GridRow
{
    // 列の配列
    public GridString[] columns = new GridString[9];
}

[System.Serializable]
public class Brackets//1-indexed閉区間
{
    public int bracketsBegin;

    public int bracketsEnd;
    public int bracketsRepeatCount;
}

    [System.Serializable]
    public class GridCountPair
    {
        public GridString type;
        public int count;
    }
