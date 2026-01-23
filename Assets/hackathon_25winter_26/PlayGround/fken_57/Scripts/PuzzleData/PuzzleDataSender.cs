using System; // Actionを使うために必要
using UnityEngine;
using System.Collections.Generic;
using System.Text.RegularExpressions;

[CreateAssetMenu(fileName = "StageDatabase", menuName = "Puzzle/Stage Database")]
public class PuzzleDataSender : ScriptableObject
{
    [Header("ステージリスト")]
    [Tooltip("プレイさせたい順番にレベルデータを登録してください")]
    public List<PuzzleLevelData> levels = new List<PuzzleLevelData>();

    [Header("ステージtxt (移行用 / 優先)")]
    [Tooltip("txtから読み込む方式に移行する場合はこちらを使用します（入っていればこちらが優先されます）")]
    [SerializeField] public List<TextAsset> stageTextAssets = new List<TextAsset>();

    [SerializeField] public int _currentLevelIndex = 0;
    public Action OnStageSelected;

    public string customstagedata;
    public bool customstage = false;

    private int _cachedIndex = -1;
    private TextAsset _cachedTextAsset;
    private PuzzleLevelData _cachedLevelData;

    public void SetCurrentLevelIndex(int index)
    {
        if (index >= 0 && index < Count)
        {
            if (_currentLevelIndex != index)
            {
                _currentLevelIndex = index;
                InvalidateCache();
            }
            OnStageSelected?.Invoke();
        }
        else
        {
            Debug.LogWarning($"ステージ {index} は存在しません！");
        }
    }

    public PuzzleLevelData GetCurrentLevelData()
    {
        if (customstage){
            PuzzleLevelData built = ScriptableObject.CreateInstance<PuzzleLevelData>();
            built.authorName = AuthorIcon.None;
            EnsureDefaultGrid(built);

            bool applied = TryApplyTextToLevelData(customstagedata, built);
            if (!applied)
            {
                Debug.LogWarning($"PuzzleDataSender: txtのパースに失敗したためデフォルト盤面を使用します (カスタムステージ)");
                return null;
            }
            _cachedLevelData = built;
            return built;
        }

        if (IsUsingTextAssets())
        {
            return GetOrBuildFromTextAsset(_currentLevelIndex);
        }

        if (levels == null || levels.Count == 0)
        {
            Debug.LogError("PuzzleDataSender: levels が空です");
            return null;
        }

        if (_currentLevelIndex < 0 || _currentLevelIndex >= levels.Count)
        {
            Debug.LogError($"PuzzleDataSender: currentLevelIndex({_currentLevelIndex}) が範囲外です");
            return null;
        }

        return levels[_currentLevelIndex];
    }

    public bool TryGetCurrentGridRows(out GridRow[] rows)
    {
        rows = null;

        PuzzleLevelData level = GetCurrentLevelData();
        if (level == null || level.rows == null)
        {
            return false;
        }

        rows = level.rows;
        return true;
    }

    public bool TryGetStageHeader(int index, out string title, out long difficulty_atcoder)
    {
        title = null;
        difficulty_atcoder = 1321;

        if (index < 0 || index >= Count)
        {
            return false;
        }

        if (IsUsingTextAssets())
        {
            if (stageTextAssets == null || index >= stageTextAssets.Count)
            {
                return false;
            }

            TextAsset textAsset = stageTextAssets[index];
            if (textAsset == null || string.IsNullOrWhiteSpace(textAsset.text))
            {
                return false;
            }

            // ヘッダ(先頭2行)だけ読む。本文は読まない（軽量）
            var input = new like_standard_input(textAsset.text);
            string t = input.input();
            string a = input.input();
            if (string.IsNullOrWhiteSpace(t))
            {
                return false;
            }

            title = t.Trim();
            if (a.IndexOf(":") == -1){difficulty_atcoder = 1321;}
            else{difficulty_atcoder = long.Parse(a.Substring(a.IndexOf(":")+1));}
            return true;
        }

        if (levels == null || index >= levels.Count)
        {
            return false;
        }

        PuzzleLevelData level = levels[index];
        if (level == null)
        {
            return false;
        }

        title = level.levelName;
        difficulty_atcoder = 1321;
        return true;
    }

    // ■ ステージ数を返す
    public int Count => IsUsingTextAssets() ? stageTextAssets.Count : (levels?.Count ?? 0);

    private bool IsUsingTextAssets()
    {
        return stageTextAssets != null && stageTextAssets.Count > 0;
    }

    private void InvalidateCache()
    {
        _cachedIndex = -1;
        _cachedTextAsset = null;
        _cachedLevelData = null;
    }

    private PuzzleLevelData GetOrBuildFromTextAsset(int index)
    {
        if (stageTextAssets == null || stageTextAssets.Count == 0)
        {
            Debug.LogError("PuzzleDataSender: stageTextAssets が空です");
            return null;
        }

        if (index < 0 || index >= stageTextAssets.Count)
        {
            Debug.LogError($"PuzzleDataSender: index({index}) が範囲外です");
            return null;
        }

        TextAsset textAsset = stageTextAssets[index];
        if (textAsset == null)
        {
            Debug.LogError($"PuzzleDataSender: stageTextAssets[{index}] が null です");
            return null;
        }

        if (_cachedLevelData != null && _cachedIndex == index && _cachedTextAsset == textAsset)
        {
            return _cachedLevelData;
        }

        PuzzleLevelData built = ScriptableObject.CreateInstance<PuzzleLevelData>();
        built.levelName = string.IsNullOrWhiteSpace(textAsset.name) ? $"Stage {index}" : textAsset.name;
        built.authorName = AuthorIcon.None;
        EnsureDefaultGrid(built);

        bool applied = TryApplyTextToLevelData(textAsset.text, built);
        if (!applied)
        {
            Debug.LogWarning($"PuzzleDataSender: txtのパースに失敗したためデフォルト盤面を使用します ({textAsset.name})");
        }

        _cachedIndex = index;
        _cachedTextAsset = textAsset;
        _cachedLevelData = built;
        return built;
    }

    

    private static void EnsureDefaultGrid(PuzzleLevelData data)
    {
        if (data.rows == null || data.rows.Length != 9)
        {
            data.rows = new GridRow[9];
        }

        for (int y = 0; y < 9; y++)
        {
            if (data.rows[y] == null)
            {
                data.rows[y] = new GridRow();
            }

            if (data.rows[y].columns == null || data.rows[y].columns.Length != 9)
            {
                data.rows[y].columns = new GridString[9];
            }

            for (int x = 0; x < 9; x++)
            {
                data.rows[y].columns[x] = GridString.NAN;
            }
        }

        data.inventoryData ??= new List<GridCountPair>();
        data.OperationData ??= new List<OperationType>();
        data.Brackets ??= new List<Brackets>();
        data._goalCondition ??= new GoalConditions();
        data._DoorButtonData ??= new List<ForDoorButtonData>();
        data._InventionButtonData ??= new List<ForInventionButtonData>();
        data._DoorData ??= new List<DoorData>();
        data._WarpHoleData ??= new List<WarpHoleData>();
    }

    private static bool TryApplyTextToLevelData(string text, PuzzleLevelData target)
    {
        if (string.IsNullOrWhiteSpace(text) || target == null)
        {
            return false;
        }

        try
        {
            var input = new like_standard_input(text);

            // ---- Header ----
            string title = input.input();
            if (string.IsNullOrWhiteSpace(title))
            {
                Debug.LogError("PuzzleDataSender: title が読み取れません");
                return false;
            }
            target.levelName = title.Trim();

            string author = input.input();
            if (string.IsNullOrWhiteSpace(author))
            {
                Debug.LogError("PuzzleDataSender: writer's name が読み取れません");
                return false;
            }
            if (!Enum.TryParse(author.Trim(), ignoreCase: true, out AuthorIcon parsedAuthor))
            {
                parsedAuthor = AuthorIcon.None;
            }
            target.authorName = parsedAuthor;

            // ---- Grid 9x9 ----
            EnsureDefaultGrid(target);
            for (int y = 0; y < 9; y++)
            {
                string gridLine = input.input();
                if (gridLine == null)
                {
                    Debug.LogError($"PuzzleDataSender: グリッド行が不足しています (y={y})");
                    return false;
                }

                string[] tokens = gridLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (tokens.Length != 9)
                {
                    Debug.LogError($"PuzzleDataSender: グリッド行のトークン数が9ではありません (y={y}, count={tokens.Length}) line='{gridLine}'");
                    return false;
                }

                for (int x = 0; x < 9; x++)
                {
                    if (!TryParseGridToken(tokens[x], out GridString cell))
                    {
                        Debug.LogError($"PuzzleDataSender: 不明なグリッドトークン '{tokens[x]}' (x={x}, y={y})");
                        return false;
                    }
                    target.rows[y].columns[x] = cell;
                }
            }

            // 初期化（念のため）
            target.inventoryData.Clear();
            target.OperationData.Clear();
            target.Brackets.Clear();
            target._DoorButtonData.Clear();
            target._DoorData.Clear();
            target._InventionButtonData.Clear();
            target._WarpHoleData.Clear();

            // ---- Sections (db, d, ib, wh) ----
            int doorButtonCount = ReadOptionalHeaderAndCount(input, "db");
            for (int i = 0; i < doorButtonCount; i++)
            {
                string line = RequireLine(input, $"db[{i}]");
                if (!TryParseIntIntIntIntLong(line, out int id, out int r, out int c, out int cond, out long lower))
                {
                    Debug.LogError($"PuzzleDataSender: db の形式が不正です。期待: 'id r c condition lowerlimit' line='{line}'");
                    return false;
                }

                var data = new ForDoorButtonData
                {
                    DoorButtonId = id,
                    DoorButtonLocation = new Vector2Int(c, r),
                    WeightThreshold = lower,
                    ButtonCondition = MapBinaryCondition(cond)
                };

                if (!HandlePlacementOrInventory(
                        expected: GridString.DAS,
                        location: data.DoorButtonLocation,
                        setCell: true,
                        grid: target,
                        errorLabel: $"db[{i}]"))
                {
                    return false;
                }

                target._DoorButtonData.Add(data);
            }

            int doorCount = ReadOptionalHeaderAndCount(input, "d");
            for (int i = 0; i < doorCount; i++)
            {
                string line = RequireLine(input, $"d[{i}]");
                if (!TryParseIntList(line, 3, out var nums))
                {
                    Debug.LogError($"PuzzleDataSender: d の形式が不正です。期待: 'id r c' line='{line}'");
                    return false;
                }

                int id = nums[0];
                int r = nums[1];
                int c = nums[2];

                var data = new DoorData
                {
                    DoorButtonId = id,
                    DoorLocation = new Vector2Int(c, r)
                };

                if (!HandlePlacementOrInventory(
                        expected: GridString.DDD,
                        location: data.DoorLocation,
                        setCell: true,
                        grid: target,
                        errorLabel: $"d[{i}]"))
                {
                    return false;
                }

                target._DoorData.Add(data);
            }

            int inventionButtonCount = ReadOptionalHeaderAndCount(input, "ib");
            for (int i = 0; i < inventionButtonCount; i++)
            {
                string line = RequireLine(input, $"ib[{i}]");
                if (!TryParseIntIntIntIntLong(line, out int _id, out int r, out int c, out int cond, out long lower))
                {
                    Debug.LogError($"PuzzleDataSender: ib の形式が不正です。期待: 'id r c condition lowerlimit' line='{line}'");
                    return false;
                }

                // 仕様: id は入力に存在するが現在のデータ構造では保持しない（INVは重量と条件でキーを区別）

                var data = new ForInventionButtonData
                {
                    InventionButtonLocation = new Vector2Int(c, r),
                    IsEternal = true,
                    WeightThreshold = lower,
                    ButtonCondition = MapBinaryCondition(cond)
                };

                if (!HandlePlacementOrInventory(
                        expected: GridString.INV,
                        location: data.InventionButtonLocation,
                        setCell: true,
                        grid: target,
                        errorLabel: $"ib[{i}]"))
                {
                    return false;
                }

                target._InventionButtonData.Add(data);
            }

            int warpCount = ReadOptionalHeaderAndCount(input, "wh");
            for (int i = 0; i < warpCount; i++)
            {
                string line = RequireLine(input, $"wh[{i}]");
                if (!TryParseIntList(line, 3, out var nums))
                {
                    Debug.LogError($"PuzzleDataSender: wh の形式が不正です。期待: 'id r c' line='{line}'");
                    return false;
                }

                int id = nums[0];
                int r = nums[1];
                int c = nums[2];

                var data = new WarpHoleData
                {
                    WarpHoleId = id,
                    WarpHoleLocation = new Vector2Int(c, r)
                };

                if (!HandlePlacementOrInventory(
                        expected: GridString.WWW,
                        location: data.WarpHoleLocation,
                        setCell: true,
                        grid: target,
                        errorLabel: $"wh[{i}]"))
                {
                    return false;
                }

                target._WarpHoleData.Add(data);
            }

            // ---- Inventory ----
            // 壁個数（例外的に後から宣言）
            int wallCount = ReadCountLine(input, "inventory wall count");
            if (wallCount < 0)
            {
                Debug.LogError("PuzzleDataSender: インベントリ壁個数が不正です");
                return false;
            }
            AddOrSetInventory(target.inventoryData, GridString.WAL, wallCount);

            // B00..B09 (10個)
            if (!TryReadNIntegers(input, 10, out var bCounts))
            {
                Debug.LogError("PuzzleDataSender: インベントリB00..B09の個数(10個)が読み取れません");
                return false;
            }
            AddOrSetInventory(target.inventoryData, GridString.BRR, bCounts[0]); // B00 →
            AddOrSetInventory(target.inventoryData, GridString.BDD, bCounts[1]); // B01 ↓
            AddOrSetInventory(target.inventoryData, GridString.BLL, bCounts[2]); // B02 ←
            AddOrSetInventory(target.inventoryData, GridString.BUU, bCounts[3]); // B03 ↑
            AddOrSetInventory(target.inventoryData, GridString.BRD, bCounts[4]); // B04 →↓
            AddOrSetInventory(target.inventoryData, GridString.BRL, bCounts[5]); // B05 →←
            AddOrSetInventory(target.inventoryData, GridString.BUR, bCounts[6]); // B06 →↑
            AddOrSetInventory(target.inventoryData, GridString.BDL, bCounts[7]); // B07 ↓←
            AddOrSetInventory(target.inventoryData, GridString.BUD, bCounts[8]); // B08 ↓↑
            AddOrSetInventory(target.inventoryData, GridString.BUL, bCounts[9]); // B09 ←↑

            // ---- Goal condition ----
            // 形式: int bool long long
            string goalLine = RequireLine(input, "goal condition");
            string[] goalTokens = goalLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (goalTokens.Length != 4)
            {
                Debug.LogError($"PuzzleDataSender: ゴール条件の形式が不正です。期待: 'int bool long long' line='{goalLine}'");
                return false;
            }
            if (!int.TryParse(goalTokens[0], out int goalMode)) return false;
            if (!bool.TryParse(goalTokens[1], out bool goalExact)) return false;
            if (!long.TryParse(goalTokens[2], out long goalThreshold)) return false;
            if (!long.TryParse(goalTokens[3], out long goalCountNeedLong)) return false;

            target._goalCondition ??= new GoalConditions();
            // 仕様に合わせた解釈:
            // mode=0 -> Summit
            // mode=1 -> 全プレイヤーがゴール（isAllGoalRequired=true）
            // mode=2 -> 以降の値を参照（>= / ぴったり）
            if (goalMode == 0)
            {
                target._goalCondition.goalConditions = Conditions.Summit;
                target._goalCondition.goalThreshold = 0;
                target._goalCondition.isAllGoalRequired = false;
                target._goalCondition.goalCountThreshold = 0;
            }
            else if (goalMode == 1)
            {
                target._goalCondition.goalConditions = Conditions.None;
                target._goalCondition.goalThreshold = 0;
                target._goalCondition.isAllGoalRequired = true;
                target._goalCondition.goalCountThreshold = 0;
            }
            else if (goalMode == 2)
            {
                target._goalCondition.goalConditions = goalExact ? Conditions.Equal : Conditions.MoreAndEqual;
                target._goalCondition.goalThreshold = goalThreshold;
                target._goalCondition.isAllGoalRequired = false;
                target._goalCondition.goalCountThreshold = goalCountNeedLong;
            }
            else
            {
                Debug.LogError($"PuzzleDataSender: ゴール条件 mode が不正です (mode={goalMode})");
                return false;
            }

            // ---- Operations ----
            string opLine = RequireLine(input, "operations");
            string[] opTokens = opLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (opTokens.Length == 0)
            {
                Debug.LogError("PuzzleDataSender: operation が空です");
                return false;
            }
            foreach (string tok in opTokens)
            {
                if (!Enum.TryParse(tok.Trim(), ignoreCase: true, out OperationType op))
                {
                    Debug.LogError($"PuzzleDataSender: 不明な OperationType '{tok}'");
                    return false;
                }
                target.OperationData.Add(op);
            }

            // ---- Brackets (loopnum) ----
            int loopCount = ReadCountLine(input, "loopnum");
            for (int i = 0; i < loopCount; i++)
            {
                string line = RequireLine(input, $"loop[{i}]");
                if (!TryParseIntList(line, 3, out var nums))
                {
                    Debug.LogError($"PuzzleDataSender: loop の形式が不正です。期待: 'begin end repeat' line='{line}'");
                    return false;
                }

                // 入力は0-indexed、内部は1-indexed
                int begin = nums[0] + 1;
                int end = nums[1] + 1;
                int repeat = nums[2];
                if (begin <= 0 || end <= 0 || end < begin)
                {
                    Debug.LogError($"PuzzleDataSender: loop 範囲が不正です (begin={nums[0]}, end={nums[1]})");
                    return false;
                }

                target.Brackets.Add(new Brackets
                {
                    bracketsBegin = begin,
                    bracketsEnd = end,
                    bracketsRepeatCount = repeat
                });
            }

            return true;
        }
        catch (Exception ex)
        {
            Debug.LogError($"PuzzleDataSender: txtパース中に例外が発生しました: {ex.Message}\n{ex.StackTrace}");
            return false;
        }
    }

    private static bool TryParseGridToken(string token, out GridString result)
    {
        token = token?.Trim();
        if (string.IsNullOrEmpty(token))
        {
            result = GridString.NAN;
            return false;
        }

        if (token == "...")
        {
            result = GridString.NAN;
            return true;
        }
        if (token == "###")
        {
            result = GridString.WAL;
            return true;
        }

        // B00..B09
        if (token.Length == 3 && (token[0] == 'B' || token[0] == 'b'))
        {
            if (int.TryParse(token.Substring(1, 2), out int b))
            {
                switch (b)
                {
                    case 0: result = GridString.BRR; return true; // →
                    case 1: result = GridString.BDD; return true; // ↓
                    case 2: result = GridString.BLL; return true; // ←
                    case 3: result = GridString.BUU; return true; // ↑
                    case 4: result = GridString.BRD; return true; // →↓
                    case 5: result = GridString.BRL; return true; // →←
                    case 6: result = GridString.BUR; return true; // →↑
                    case 7: result = GridString.BDL; return true; // ↓←
                    case 8: result = GridString.BUD; return true; // ↓↑
                    case 9: result = GridString.BUL; return true; // ←↑
                }
            }
        }

        // そのままEnum名で読む（PPP/GGG/WWW/DDD/DAS/INV など）
        if (Enum.TryParse(token, ignoreCase: true, out GridString parsed))
        {
            result = parsed;
            return true;
        }

        result = GridString.NAN;
        return false;
    }

    private static Conditions MapBinaryCondition(int cond)
    {
        return cond switch
        {
            0 => Conditions.MoreAndEqual,
            1 => Conditions.Equal,
            _ => Conditions.None
        };
    }

    private static bool HandlePlacementOrInventory(
        GridString expected,
        Vector2Int location,
        bool setCell,
        PuzzleLevelData grid,
        string errorLabel)
    {
        // inventory
        if (location.x == -1 && location.y == -1)
        {
            return true;
        }

        if (location.x < 0 || location.x >= 9 || location.y < 0 || location.y >= 9)
        {
            Debug.LogError($"PuzzleDataSender: {errorLabel}: 座標が範囲外です (r={location.y}, c={location.x})");
            return false;
        }

        GridString current = grid.rows[location.y].columns[location.x];
        if (current != expected)
        {
            Debug.LogError($"PuzzleDataSender: {errorLabel}: グリッド不一致。期待={expected}, 実際={current} (r={location.y}, c={location.x})");
            return false;
        }

        if (setCell)
        {
            grid.rows[location.y].columns[location.x] = expected;
        }
        return true;
    }

    private static int ReadOptionalHeaderAndCount(like_standard_input input, string header)
    {
        string peek = input.Peek();
        if (peek != null && string.Equals(peek.Trim(), header, StringComparison.OrdinalIgnoreCase))
        {
            input.input(); // consume header
        }
        return ReadCountLine(input, header + " count");
    }

    private static int ReadCountLine(like_standard_input input, string label)
    {
        string line = RequireLine(input, label);
        if (!int.TryParse(line.Trim(), out int n) || n < 0)
        {
            Debug.LogError($"PuzzleDataSender: {label} が不正です line='{line}'");
            return -1;
        }
        return n;
    }

    private static string RequireLine(like_standard_input input, string label)
    {
        string line = input.input();
        if (line == null)
        {
            throw new InvalidOperationException($"PuzzleDataSender: 入力が途中で終了しました ({label})");
        }
        return line;
    }

    private static bool TryParseIntList(string line, int expectedCount, out int[] values)
    {
        string[] tokens = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length != expectedCount)
        {
            values = null;
            return false;
        }

        values = new int[expectedCount];
        for (int i = 0; i < expectedCount; i++)
        {
            if (!int.TryParse(tokens[i], out values[i]))
            {
                values = null;
                return false;
            }
        }
        return true;
    }

    private static bool TryParseIntIntIntIntLong(string line, out int a, out int b, out int c, out int d, out long e)
    {
        a = b = c = d = 0;
        e = 0;
        string[] tokens = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
        if (tokens.Length != 5)
        {
            return false;
        }
        return int.TryParse(tokens[0], out a)
               && int.TryParse(tokens[1], out b)
               && int.TryParse(tokens[2], out c)
               && int.TryParse(tokens[3], out d)
               && long.TryParse(tokens[4], out e);
    }

    private static bool TryReadNIntegers(like_standard_input input, int n, out int[] values)
    {
        values = new int[n];
        int filled = 0;
        while (filled < n)
        {
            string line = input.input();
            if (line == null)
            {
                return false;
            }
            string[] tokens = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string t in tokens)
            {
                if (filled >= n) break;
                if (!int.TryParse(t, out int v))
                {
                    return false;
                }
                values[filled++] = v;
            }
        }
        return true;
    }

    private static void AddOrSetInventory(List<GridCountPair> list, GridString type, int count)
    {
        if (list == null) return;
        var existing = list.Find(p => p.type == type);
        if (existing != null)
        {
            existing.count = count;
            return;
        }
        list.Add(new GridCountPair { type = type, count = count });
    }
}

public class like_standard_input
{
    // テキストデータを持ち、行ごとにアクセスできるようにするクラス
    private string[] lines;
    private int currentLine;

    public like_standard_input(string text)
    {
        lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
        currentLine = 0;
    }

    public string Peek()
    {
        if (currentLine < 0 || currentLine >= lines.Length)
        {
            return null;
        }
        return lines[currentLine];
    }

    public string input()
    {
        // 空白の行はスキップする
        while (currentLine < lines.Length && string.IsNullOrWhiteSpace(lines[currentLine]))
        {
            currentLine++;
        }
        if (currentLine < lines.Length)
        {
            return lines[currentLine++];
        }
        else
        {
            return null; // または適切な終了シグナル
        }
    }

    public int Length()
    {
        return lines.Length;
    }

}