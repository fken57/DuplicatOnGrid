using System.Collections.Generic;
using UnityEngine;
using System;// Array.Copyを使うために必要
using System.Linq;
using System.Text;

public class DataHub : MonoBehaviour
{
    public static DataHub Instance;

    [SerializeField] private PuzzleLevelData puzzleData;
    private Dictionary<InventoryKey,int> _runtimeInventory = new Dictionary<InventoryKey,int>();
    private List<ForDoorButtonData> _runtimeDoorButtons;
    private List<ForInventionButtonData> _runtimeInventionButtons;
    private List<DoorData> _runtimeDoors;
    private List<WarpHoleData> _runtimeWarpHoles;
    private List<GridCountPair> _runtimeGridCountPairs;
    private GoalConditions _runtimeGoalConditions;
    private List<OperationType> _runtimeOperationData;
    private List<Brackets> _runtimeBrackets;
    private AuthorIcon _runtimeAuthorIcon = AuthorIcon.None;
    public long difficulty;//64bit整数
    [SerializeField] PuzzleDataSender _puzzleDataSender;

    private string _stageTitle;
    
    // ここはあくまで「ゲーム中にいじる用」の一時データとします
    private GridRow[] _gridRow;

    void Awake()
    {
        string input;
        if (_puzzleDataSender.customstage)
        {
            input = _puzzleDataSender.customstagedata;
        }
        else
        {
            input = _puzzleDataSender.stageTextAssets[_puzzleDataSender._currentLevelIndex].ToString();
        }
        Debug.Log(input);
        if (input.IndexOf(":") == -1){difficulty = 1321;}
        else{difficulty = long.Parse(input[(input.IndexOf(":")+1)..input.IndexOf("\n", input.IndexOf(":"))]);}

        if (Instance == null)
        {
            Instance = this;

            if (_puzzleDataSender == null)
            {
                Debug.LogError("DataHub: PuzzleDataSender がセットされていません");
                return;
            }

            puzzleData = _puzzleDataSender.GetCurrentLevelData();
            if (puzzleData == null)
            {
                Debug.LogError("DataHub: PuzzleDataSender から PuzzleLevelData を取得できませんでした");
                return;
            }

            // Start ではなく Awake で最低限のリスト初期化を済ませる
            InitializeRuntimeGrid();
            InitializeRuntimeData();
            InitGridCountPairs();
            InitializeGoalConditions();
            InitializeRuntimeOperationAndBrackets();

            _runtimeAuthorIcon = puzzleData.authorName;
            _stageTitle = puzzleData.levelName;
        }
        else Destroy(gameObject);
    }

    // ★重要: 元データを汚さないためのコピー処理
    private void InitializeRuntimeGrid()
    {
        if (puzzleData == null)
        {
            Debug.LogError("PuzzleLevelData がセットされていません");
            return;
        }

        // 1. 元データを取得
        GridRow[] sourceRows = puzzleData.GetAllGrid();
        if (sourceRows == null)
        {
            Debug.LogError("DataHub: 元グリッド(rows)が null です");
            return;
        }
        _gridRow = new GridRow[sourceRows.Length];

        // 3. 中身を1行ずつコピーする
        for (int i = 0; i < sourceRows.Length; i++)
        {
            _gridRow[i] = new GridRow();

            GridString[] srcCols = sourceRows[i]?.columns;
            if (srcCols == null)
            {
                _gridRow[i].columns = new GridString[0];
                continue;
            }

            int colLength = srcCols.Length;
            _gridRow[i].columns = new GridString[colLength];

            Array.Copy(srcCols, _gridRow[i].columns, colLength);
        }
        
        Debug.Log("グリッドデータのディープコピーが完了しました（元データは安全です）");
    }
    private void InitGridCountPairs()
    {
        if (puzzleData == null) return;

        // 元データをコピー
        _runtimeGridCountPairs = new List<GridCountPair>();
        if (puzzleData.inventoryData == null) return;
        foreach (var item in puzzleData.inventoryData)
        {
            _runtimeGridCountPairs.Add(new GridCountPair
            {
                type = item.type,
                count = item.count
            });
        }
    }
    private void InitializeGoalConditions()
    {
        if (puzzleData == null) return;

        GoalConditions src = puzzleData._goalCondition;
        if (src == null)
        {
            _runtimeGoalConditions = new GoalConditions();
            return;
        }

        _runtimeGoalConditions = new GoalConditions
        {
            goalConditions = src.goalConditions,
            goalThreshold = src.goalThreshold,
            isAllGoalRequired = src.isAllGoalRequired,
            goalCountThreshold = src.goalCountThreshold,
        };
    }

    private void InitializeRuntimeOperationAndBrackets()
    {
        if (puzzleData == null) return;

        _runtimeOperationData = new List<OperationType>();
        if (puzzleData.OperationData != null)
        {
            _runtimeOperationData.AddRange(puzzleData.OperationData);
        }

        _runtimeBrackets = new List<Brackets>();
        if (puzzleData.Brackets != null)
        {
            foreach (var b in puzzleData.Brackets)
            {
                if (b == null) continue;
                _runtimeBrackets.Add(new Brackets
                {
                    bracketsBegin = b.bracketsBegin,
                    bracketsEnd = b.bracketsEnd,
                    bracketsRepeatCount = b.bracketsRepeatCount,
                });
            }
        }
    }

    public GoalConditions GetGoalConditions()
    {
        if (_runtimeGoalConditions == null)
        {
            InitializeGoalConditions();
        }
        return _runtimeGoalConditions;
    }

    private void InitializeRuntimeData()
    {
        if (puzzleData == null) return;

        // 1. リストを初期化
        _runtimeDoorButtons = new List<ForDoorButtonData>();
        _runtimeInventionButtons = new List<ForInventionButtonData>();
        _runtimeDoors = new List<DoorData>();
        _runtimeWarpHoles = new List<WarpHoleData>();

        // 2. Clone() を使って中身をコピー（ディープコピー）
        
        // DoorButtons
        foreach (var item in puzzleData._DoorButtonData)
        {
            _runtimeDoorButtons.Add(item.Clone());
        }

        // InventionButtons
        foreach (var item in puzzleData._InventionButtonData)
        {
            _runtimeInventionButtons.Add(item.Clone());
        }

        // Doors
        foreach (var item in puzzleData._DoorData)
        {
            _runtimeDoors.Add(item.Clone());
        }

        // WarpHoles
        foreach (var item in puzzleData._WarpHoleData)
        {
            _runtimeWarpHoles.Add(item.Clone());
        }

        Debug.Log("詳細データの写しを生成しました。");
    }

    // 元データを返すのではなく、コピーした _gridRow を返すように変更
    public GridRow[] ReturnGridString()
    {
        if (_gridRow == null)
        {
            // まだコピーされてなければ作成
            InitializeRuntimeGrid();
        }
        return _gridRow;
    }

    public Dictionary<GridString, int> ReturnGridInventory(){
        if (_runtimeGridCountPairs == null)
        {
            InitGridCountPairs();
        }

        var dict = new Dictionary<GridString, int>();
        if (_runtimeGridCountPairs == null) return dict;

        foreach (var data in _runtimeGridCountPairs)
        {
            if (dict.ContainsKey(data.type))
            {
                dict[data.type] += data.count;
            }
            else
            {
                dict.Add(data.type, data.count);
            }
        }
        return dict;
    }

    public void SetGridType(int x, int y, GridString newType){
        // コピーされた _gridRow を書き換えるので、元データは安全！
        if (_gridRow != null && y < _gridRow.Length && x < _gridRow[y].columns.Length)
        {
             _gridRow[y].columns[x] = newType;
        }
    }

    public List<Brackets> ReturnBrackets()
    {
        if (_runtimeBrackets == null)
        {
            InitializeRuntimeOperationAndBrackets();
        }
        return _runtimeBrackets;
    }

    public List<OperationType> ReturnOperation()
    {
        if (_runtimeOperationData == null)
        {
            InitializeRuntimeOperationAndBrackets();
        }
        return _runtimeOperationData;
    }
    
    public List<KeyValuePair<OperationType, int>> ConvertOperationRow()
    {
        // データの取得
        List<Brackets> _bracketsList = ReturnBrackets();
        List<OperationType> _operationList = ReturnOperation();

        // 結果格納用リスト
        var resultList = new List<KeyValuePair<OperationType, int>>();

        // OperationListを基準にループ（iは0始まり）
        for (int i = 0; i < _operationList.Count; i++)
        {
            // 1-indexedの区間に合わせるため、現在のステップ数を +1 する
            int currentStep = i + 1;

            // 1. このステップで【開始】するブラケットがあれば、LeftBrackets を追加
            foreach (var bracket in _bracketsList)
            {
                if (bracket.bracketsBegin == currentStep)
                {
                    // LeftBracketsの値は 0 固定（仕様に合わせて変更可）
                    resultList.Add(new KeyValuePair<OperationType, int>(OperationType.LeftBrackets, 0));
                }
            }

            // 2. 本来の操作 (Operation) を追加
            resultList.Add(new KeyValuePair<OperationType, int>(_operationList[i], 0));

            // 3. このステップで【終了】するブラケットがあれば、RightBrackets を追加
            foreach (var bracket in _bracketsList)
            {
                if (bracket.bracketsEnd == currentStep)
                {
                    // RightBracketsの値に bracketsRepeatCount を設定
                    resultList.Add(new KeyValuePair<OperationType, int>(OperationType.RightBrackets, bracket.bracketsRepeatCount));
                }
            }
        }

        return resultList;
    }
    public List<ForDoorButtonData> GetDoorButtons()
    {
        if (_runtimeDoorButtons == null) InitializeRuntimeData();
        return _runtimeDoorButtons;
    }

    public List<ForInventionButtonData> GetInventionButtons()
    {
        if (_runtimeInventionButtons == null) InitializeRuntimeData();
        return _runtimeInventionButtons;
    }

    public List<DoorData> GetDoors()
    {
        if (_runtimeDoors == null) InitializeRuntimeData();
        return _runtimeDoors;
    }

    public List<WarpHoleData> GetWarpHoles()
    {
        if (_runtimeWarpHoles == null) InitializeRuntimeData();
        return _runtimeWarpHoles;
    }

    public AuthorIcon GetAuthorIcon()
    {
        if (puzzleData == null) return _runtimeAuthorIcon;
        if (_runtimeAuthorIcon == AuthorIcon.None)
        {
            _runtimeAuthorIcon = puzzleData.authorName;
        }
        return _runtimeAuthorIcon;
    }

    public string GetStageTitle()
    {
        if (puzzleData == null) return _stageTitle;
        if (string.IsNullOrEmpty(_stageTitle))
        {
            _stageTitle = puzzleData.levelName;
        }
        return _stageTitle;
    }

    public Dictionary<InventoryKey, int> GetDetailedInventoryCounts()
    {
        var dict = new Dictionary<InventoryKey, int>();
        if (puzzleData == null) return dict;

        if (_runtimeGridCountPairs == null)
        {
            InitGridCountPairs();
        }

        // 1. 基本インベントリ (IDなし、単純なアイテム)
        foreach (var item in _runtimeGridCountPairs ?? new List<GridCountPair>())
        {
            var key = new InventoryKey(item.type); 
            AddCount(dict, key, item.count);
        }

        // 2. 詳細データリストを集計
        // それぞれの GetKey() ルールに従ってキーが生成され、合算されます

        // DoorButtons
        foreach (var item in GetDoorButtons())
        {
            if (item.DoorButtonLocation == new Vector2Int (-1, -1))
            {
                AddCount(dict, item.GetKey(), 1);
            }
        } 

        // InventionButtons (ここで重みと条件が違うものは別キーになる)
        foreach (var item in GetInventionButtons()) 
        {
            if(item.InventionButtonLocation == new Vector2Int (-1, -1))
            {
                AddCount(dict, item.GetKey(), 1);
            }
        }
        // Doors
        foreach (var item in GetDoors())
        {
            if(item.DoorLocation == new Vector2Int(-1, -1))
            {            
                AddCount(dict, item.GetKey(), 1);          
            }
        }
        // WarpHoles
        foreach (var item in GetWarpHoles())
        {
            if(item.WarpHoleLocation == new Vector2Int(-1, -1))
            {
                AddCount(dict, item.GetKey(), 1);               
            }
        }
        return dict;
    }

    // 辞書に加算するヘルパー関数
    private void AddCount(Dictionary<InventoryKey, int> dict, InventoryKey key, int countToAdd)
    {
        if (countToAdd > 0)
        {
            if (dict.ContainsKey(key))
            {
                dict[key] += countToAdd;
            }
            else
            {
                dict.Add(key, countToAdd);
            }
        }
    }
    public void RegisterItem(int x, int y, GridString type, int id, long weight, Conditions cond)//詳細なアイテムについて移動ロジックを担当する
    {


        Vector2Int pos = new Vector2Int(x, y);
        Vector2Int inventoryPos = new Vector2Int(-1, -1); // インベントリ用の位置

        // 1. 【重要】まずその座標にある「古いデータ」を全てのリストから削除して掃除する
        // これをしないと、同じ場所に別のアイテムを置いたときに前のデータが残ってバグります
        GetDoorButtons().RemoveAll(d => d.DoorButtonLocation == pos);
        GetInventionButtons().RemoveAll(i => i.InventionButtonLocation == pos); // ★ここもLocationに修正
        GetDoors().RemoveAll(d => d.DoorLocation == pos);
        GetWarpHoles().RemoveAll(w => w.WarpHoleLocation == pos);
    switch (type)
    {
        case GridString.DAS:
            var dItem = _runtimeDoorButtons.Find(d => 
                d.DoorButtonLocation == inventoryPos && d.DoorButtonId == id && d.WeightThreshold == weight && d.ButtonCondition == cond);
            if (dItem != null) _runtimeDoorButtons.Remove(dItem);
            break;

        case GridString.INV:
            var iItem = _runtimeInventionButtons.Find(i => 
                i.InventionButtonLocation == inventoryPos && i.WeightThreshold == weight && i.ButtonCondition == cond);
            if (iItem != null) _runtimeInventionButtons.Remove(iItem);
            break;

        case GridString.DDD:
            var doorItem = _runtimeDoors.Find(d => 
                d.DoorLocation == inventoryPos && d.DoorButtonId == id);
            if (doorItem != null) _runtimeDoors.Remove(doorItem);
            break;

        case GridString.WWW:
            var warpItem = _runtimeWarpHoles.Find(w => 
                w.WarpHoleLocation == inventoryPos && w.WarpHoleId == id);
            if (warpItem != null) _runtimeWarpHoles.Remove(warpItem);
            break;
        default:
            var pair = _runtimeGridCountPairs.Find(p => p.type == type);
            if (pair != null)
            {
                pair.count--;
            }
            break;     
    }
        // 2. 盤面の文字データを更新
        SetGridType(x, y, type);

        // 3. 詳細データリストに新しいデータを登録
        switch (type)
        {
            case GridString.DAS: // ドアスイッチ
                var dBtn = new ForDoorButtonData 
                { 
                    DoorButtonLocation = pos,
                    DoorButtonId = id,
                    WeightThreshold = weight,
                    ButtonCondition = cond
                };
                GetDoorButtons().Add(dBtn);
                break;

            case GridString.INV: // 反転ボタン
                var iBtn = new ForInventionButtonData
                {
                    // ★修正: 変数名を正しいもの(InventionButtonLocation)に変更
                    InventionButtonLocation = pos, 
                    IsEternal = false, // 必要なら設定
                    WeightThreshold = weight,
                    ButtonCondition = cond
                };
                GetInventionButtons().Add(iBtn);
                break;

            case GridString.DDD: // ドア
                var door = new DoorData 
                { 
                    DoorLocation = pos,
                    DoorButtonId = id
                };
                GetDoors().Add(door);
                break;
            
            case GridString.WWW: // ワープ
                var warp = new WarpHoleData 
                { 
                    WarpHoleLocation = pos,
                    WarpHoleId = id
                };
                GetWarpHoles().Add(warp);
                break;
        }
        
        Debug.Log($"DataHub: 座標({x},{y}) に {type} (ID:{id}, W:{weight}) を上書き登録しました");
    }

    public void RegisterItemInverse(Vector2Int pos)
    {
        // 1. 指定された座標(pos)から現在のアイテム型を取得
        GridString type = ReturnGridString()[pos.y].columns[pos.x];
        
        // 詳細情報のバックアップ用変数
        int id = -1;
        long weight =-1;
        Conditions cond = Conditions.None;

        // 2. 【アイテムを座標から取得】
        // 削除する前に、その座標にある実体から ID や重みなどの情報を抜き出す
        switch (type)
        {
            case GridString.DAS:
                var dBtn = GetDoorButtons().Find(d => d.DoorButtonLocation == pos);
                if (dBtn != null) { id = dBtn.DoorButtonId; weight = dBtn.WeightThreshold; cond = dBtn.ButtonCondition; }
                break;
            case GridString.INV:
                var iBtn = GetInventionButtons().Find(i => i.InventionButtonLocation == pos);
                if (iBtn != null) { weight = iBtn.WeightThreshold; cond = iBtn.ButtonCondition; }
                break;
            case GridString.DDD:
                var door = GetDoors().Find(d => d.DoorLocation == pos);
                if (door != null) { id = door.DoorButtonId; }
                break;
            case GridString.WWW:
                var warp = GetWarpHoles().Find(w => w.WarpHoleLocation == pos);
                if (warp != null) { id = warp.WarpHoleId; }
                break;
            default:
                var _simpleType = ReturnGridString()[pos.y].columns[pos.x];
                break;
        }

        // 3. 【gridの更新】
        // 盤面の文字データを NAN (空) に戻し、その座標に紐付く詳細データをリストから削除する
        SetGridType(pos.x, pos.y, GridString.NAN);
        GetDoorButtons().RemoveAll(d => d.DoorButtonLocation == pos);
        GetInventionButtons().RemoveAll(i => i.InventionButtonLocation == pos);
        GetDoors().RemoveAll(d => d.DoorLocation == pos);
        GetWarpHoles().RemoveAll(w => w.WarpHoleLocation == pos);

        // 4. 【インベントリに追加】
        // RegisterItem の後半部分と同じロジックで、座標を (-1, -1) として新規登録する
        Vector2Int inventoryPos = new Vector2Int(-1, -1);
        switch (type)
        {
            case GridString.DAS:
                GetDoorButtons().Add(new ForDoorButtonData { 
                    DoorButtonLocation = inventoryPos, DoorButtonId = id, WeightThreshold = weight, ButtonCondition = cond 
                });
                break;
            case GridString.INV:
                GetInventionButtons().Add(new ForInventionButtonData { 
                    InventionButtonLocation = inventoryPos, WeightThreshold = weight, ButtonCondition = cond 
                });
                break;
            case GridString.DDD:
                GetDoors().Add(new DoorData { DoorLocation = inventoryPos, DoorButtonId = id });
                break;
            case GridString.WWW:
                GetWarpHoles().Add(new WarpHoleData { WarpHoleLocation = inventoryPos, WarpHoleId = id });
                break;
            default:
                var pair = _runtimeGridCountPairs.Find(p => p.type == type);
                if (pair != null)
                {
                    pair.count++;
                }
                break;
        }
        
        Debug.Log($"Undo完了: 座標{pos} の {type} をインベントリに戻しました。");
    }

    [ContextMenu("Debug Print All Runtime Data")]
    public void DebugPrintAllData()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("===== DataHub Runtime Data Report =====");

        // 1. ドアスイッチ (DAS)
        var dBtns = GetDoorButtons();
        sb.AppendLine($"[Door Buttons (DAS)] Count: {dBtns.Count}");
        foreach (var item in dBtns)
        {
            sb.AppendLine($" - Pos:{item.DoorButtonLocation}, ID:{item.DoorButtonId}, W:{item.WeightThreshold}, Cond:{item.ButtonCondition}");
        }

        // 2. 反転ボタン (INV)
        var iBtns = GetInventionButtons();
        sb.AppendLine($"\n[Invention Buttons (INV)] Count: {iBtns.Count}");
        foreach (var item in iBtns)
        {
            // ※変数名はご自身のコードに合わせてください (InventionButtonLocation または InventionButtonData)
            sb.AppendLine($" - Pos:{item.InventionButtonLocation}, W:{item.WeightThreshold}, Cond:{item.ButtonCondition}");
        }

        // 3. ドア (DDD)
        var doors = GetDoors();
        sb.AppendLine($"\n[Doors (DDD)] Count: {doors.Count}");
        foreach (var item in doors)
        {
            sb.AppendLine($" - Pos:{item.DoorLocation}, ID:{item.DoorButtonId}");
        }

        // 4. ワープ (WWW)
        var warps = GetWarpHoles();
        sb.AppendLine($"\n[Warp Holes (WWW)] Count: {warps.Count}");
        foreach (var item in warps)
        {
            sb.AppendLine($" - Pos:{item.WarpHoleLocation}, ID:{item.WarpHoleId}");
        }

        sb.AppendLine("=======================================");
        Debug.Log(sb.ToString());
    }

    // ---------------------------------------------------------
    // ■ デバッグ用: 指定座標に何があるか調べる
    // ---------------------------------------------------------
    public void DebugCheckPosition(int x, int y)
    {
        Vector2Int pos = new Vector2Int(x, y);
        Debug.Log($"Checking Pos {pos}...");

        var dBtn = GetDoorButtons().Find(d => d.DoorButtonLocation == pos);
        if (dBtn != null) Debug.Log($" > DoorButton Found! ID:{dBtn.DoorButtonId}");

        var iBtn = GetInventionButtons().Find(i => i.InventionButtonLocation == pos);
        if (iBtn != null) Debug.Log($" > InvButton Found! W:{iBtn.WeightThreshold}");
        
        var door = GetDoors().Find(d => d.DoorLocation == pos);
        if (door != null) Debug.Log($" > Door Found! ID:{door.DoorButtonId}");

        // 何も見つからなければ
        if (dBtn == null && iBtn == null && door == null) Debug.Log(" > List contains nothing at this position.");
    }
}