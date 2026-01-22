using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DataHub : MonoBehaviour
{
    public static DataHub Instance { get; private set; }

    [SerializeField] private PuzzleDataSender _puzzleDataSender;

    // --- データプロパティ（アクセスした瞬間に必要なら初期化される） ---
    private PuzzleLevelData _runtimeData;
    private PuzzleLevelData RuntimeData
    {
        get
        {
            if (_runtimeData == null) Initialize();
            return _runtimeData;
        }
    }

    // 各データへのアクセッサ
    public GridRow[] Grid => RuntimeData.GetAllGrid();
    public List<ForDoorButtonData> DoorButtons => RuntimeData._DoorButtonData;
    public List<ForInventionButtonData> InventionButtons => RuntimeData._InventionButtonData;
    public List<DoorData> Doors => RuntimeData._DoorData;
    public List<WarpHoleData> WarpHoles => RuntimeData._WarpHoleData;
    public List<GridCountPair> InventoryItems => RuntimeData.inventoryData;
    public List<OperationType> Operations => RuntimeData.OperationData;
    public List<Brackets> Brackets => RuntimeData.Brackets;

    void Awake()
    {
        if (Instance == null) { Instance = this; Initialize(); }
        else Destroy(gameObject);
    }

    private void Initialize()
    {
        if (_puzzleDataSender == null) return;
        var source = _puzzleDataSender.GetCurrentLevelData();
        if (source == null) return;
        _runtimeData = Instantiate(source); // ディープコピー
    }

    // --- 基本情報取得 ---
    public string GetStageTitle() => RuntimeData.levelName;
    public AuthorIcon GetAuthorIcon() => RuntimeData.authorName;
    public GoalConditions GetGoalConditions() => RuntimeData._goalCondition;

    public void SetGridType(int x, int y, GridString newType)
    {
        if (y >= 0 && y < Grid.Length && x >= 0 && x < Grid[y].columns.Length)
            Grid[y].columns[x] = newType;
    }

    // --- インベントリ集計 ---
    public Dictionary<InventoryKey, int> GetDetailedInventoryCounts()
    {
        var invPos = new Vector2Int(-1, -1);
        var keys = InventoryItems.SelectMany(i => Enumerable.Repeat(new InventoryKey(i.type), i.count))
            .Concat(DoorButtons.Where(d => d.DoorButtonLocation == invPos).Select(d => d.GetKey()))
            .Concat(InventionButtons.Where(i => i.InventionButtonLocation == invPos).Select(i => i.GetKey()))
            .Concat(Doors.Where(d => d.DoorLocation == invPos).Select(d => d.GetKey()))
            .Concat(WarpHoles.Where(w => w.WarpHoleLocation == invPos).Select(w => w.GetKey()));

        return keys.GroupBy(k => k).ToDictionary(g => g.Key, g => g.Count());
    }

    // --- 操作列変換 ---
    public List<KeyValuePair<OperationType, int>> ConvertOperationRow()
    {
        var result = new List<KeyValuePair<OperationType, int>>();
        for (int i = 0; i < Operations.Count; i++)
        {
            int step = i + 1;
            foreach (var b in Brackets.Where(x => x.bracketsBegin == step))
                result.Add(new KeyValuePair<OperationType, int>(OperationType.LeftBrackets, 0));
            
            result.Add(new KeyValuePair<OperationType, int>(Operations[i], 0));
            
            foreach (var b in Brackets.Where(x => x.bracketsEnd == step))
                result.Add(new KeyValuePair<OperationType, int>(OperationType.RightBrackets, b.bracketsRepeatCount));
        }
        return result;
    }

    // --- アイテム登録・Undoロジック ---

    public void RegisterItem(int x, int y, GridString type, int id, long weight, Conditions cond)
    {
        if (type == GridString.NAN) return;
        Vector2Int pos = new Vector2Int(x, y);

        ClearDataAt(pos); // 盤面上の既存実体を削除
        RemoveFromInventory(type, id, weight, cond); // インベントリから消費
        SetGridType(x, y, type); // 文字列更新

        if (IsComplexType(type)) AddToGridList(type, pos, id, weight, cond);
    }

    public void RegisterItemInverse(Vector2Int pos)
    {
        GridString type = Grid[pos.y].columns[pos.x];
        if (type == GridString.NAN) return;

        var info = GetInfoAt(pos, type); // 削除前に情報をバックアップ
        SetGridType(pos.x, pos.y, GridString.NAN);
        ClearDataAt(pos);

        ReturnToInventory(type, info.id, info.weight, info.cond); // インベントリに返却
    }

    // --- プライベート・ユーティリティ ---

    private bool IsComplexType(GridString type) => 
        type == GridString.DAS || type == GridString.INV || type == GridString.DDD || type == GridString.WWW;

    private void ClearDataAt(Vector2Int pos)
    {
        DoorButtons.RemoveAll(d => d.DoorButtonLocation == pos);
        InventionButtons.RemoveAll(i => i.InventionButtonLocation == pos);
        Doors.RemoveAll(d => d.DoorLocation == pos);
        WarpHoles.RemoveAll(w => w.WarpHoleLocation == pos);
    }

    private void AddToGridList(GridString type, Vector2Int pos, int id, long weight, Conditions cond)
    {
        switch (type)
        {
            case GridString.DAS: DoorButtons.Add(new ForDoorButtonData { DoorButtonLocation = pos, DoorButtonId = id, WeightThreshold = weight, ButtonCondition = cond }); break;
            case GridString.INV: InventionButtons.Add(new ForInventionButtonData { InventionButtonLocation = pos, WeightThreshold = weight, ButtonCondition = cond }); break;
            case GridString.DDD: Doors.Add(new DoorData { DoorLocation = pos, DoorButtonId = id }); break;
            case GridString.WWW: WarpHoles.Add(new WarpHoleData { WarpHoleLocation = pos, WarpHoleId = id }); break;
        }
    }

    private void RemoveFromInventory(GridString type, int id, long weight, Conditions cond)
    {
        Vector2Int invPos = new Vector2Int(-1, -1);
        if (IsComplexType(type))
        {
            if (type == GridString.DAS) DoorButtons.Remove(DoorButtons.Find(d => d.DoorButtonLocation == invPos && d.DoorButtonId == id && d.WeightThreshold == weight && d.ButtonCondition == cond));
            else if (type == GridString.INV) InventionButtons.Remove(InventionButtons.Find(i => i.InventionButtonLocation == invPos && i.WeightThreshold == weight && i.ButtonCondition == cond));
            else if (type == GridString.DDD) Doors.Remove(Doors.Find(d => d.DoorLocation == invPos && d.DoorButtonId == id));
            else if (type == GridString.WWW) WarpHoles.Remove(WarpHoles.Find(w => w.WarpHoleLocation == invPos && w.WarpHoleId == id));
        }
        else
        {
            var p = InventoryItems.Find(x => x.type == type);
            if (p != null) p.count--;
        }
    }

    private void ReturnToInventory(GridString type, int id, long weight, Conditions cond)
    {
        if (IsComplexType(type)) AddToGridList(type, new Vector2Int(-1, -1), id, weight, cond);
        else
        {
            var p = InventoryItems.Find(x => x.type == type);
            if (p != null) p.count++;
        }
    }

    private (int id, long weight, Conditions cond) GetInfoAt(Vector2Int pos, GridString type)
    {
        if (type == GridString.DAS) { var d = DoorButtons.Find(x => x.DoorButtonLocation == pos); return (d.DoorButtonId, d.WeightThreshold, d.ButtonCondition); }
        if (type == GridString.INV) { var i = InventionButtons.Find(x => x.InventionButtonLocation == pos); return (-1, i.WeightThreshold, i.ButtonCondition); }
        if (type == GridString.DDD) return (Doors.Find(x => x.DoorLocation == pos).DoorButtonId, -1, Conditions.None);
        if (type == GridString.WWW) return (WarpHoles.Find(x => x.WarpHoleLocation == pos).WarpHoleId, -1, Conditions.None);
        return (-1, -1, Conditions.None);
    }
}