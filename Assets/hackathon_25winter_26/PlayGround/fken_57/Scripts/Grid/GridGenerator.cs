using UnityEngine;
using UnityEngine.UI;

public class GridGenerator : MonoBehaviour
{
    [Header("設定")]
    [SerializeField] private GameObject _cellPrefab;   // GridCellModelがついたプレハブ
    [SerializeField] private Transform _gridContainer; // GridLayoutGroupがついている親オブジェクト
    
    [Header("テスト用データ")]
    private GridRow[] _testLevelData;

    private const int GRID_SIZE = 9;

    void Start()
    {
        // 1. まずデータを取得する
        GetPuzzleGrid();

        if (_testLevelData != null)
        {
            Debug.Log($"2. データ取得成功！ サイズ: {_testLevelData.Length}");
            Generate(_testLevelData);
        }
        else
        {
            // ★ ここが出ているなら、DataHubから null が返ってきています
            Debug.LogError("2. 失敗：_testLevelData が null です！ DataHubにデータがセットされていますか？");
        }
    }

    public void Generate(GridRow[] levelData)
    {
        // 1. リセット
        foreach (Transform child in _gridContainer)
        {
            Destroy(child.gameObject);
        }

        // 2. レイアウト設定
        var layoutGroup = _gridContainer.GetComponent<GridLayoutGroup>();
        if (layoutGroup != null)
        {
            layoutGroup.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            layoutGroup.constraintCount = GRID_SIZE;
        }

        // 3. 生成ループ
        for (int y = 0; y < GRID_SIZE; y++)
        {
            // 【修正】levelData はすでに「行の配列」なので、直接インデックスでアクセスします
            // × levelData.rows[y]  -->  ○ levelData[y]
            GridRow currentRow = (levelData != null && y < levelData.Length) ? levelData[y] : null;

            for (int x = 0; x < GRID_SIZE; x++)
            {
                GridString type = GridString.None;

                // 列データがあれば中身を取得
                // ※GridRowの中身が List か Array かによって .Count か .Length か変わります
                // ここでは List<GridString> columns だと仮定して Count にしています
                // もし columns が配列なら .Length にしてください
                if (currentRow != null && currentRow.columns != null && x < currentRow.columns.Length)
                {
                    type = currentRow.columns[x];
                }

                // --- 生成処理 ---
                GameObject cellObj = Instantiate(_cellPrefab, _gridContainer);
                cellObj.name = $"Cell_{x}_{y}";

                var model = cellObj.GetComponent<GridCellModel>();
                if (model != null)
                {
                    model.Setup(type, x, y);
                }
            }
        }
    }



   public void GetPuzzleGrid()
    {
        // DataHub.Instance が null かどうかを先にチェック
        if (DataHub.Instance == null)
        {
            Debug.LogError("【重要】シーンに DataHub がないか、初期化が間に合っていません！");
            return;
        }

        // ここまで来れば Instance はあるはず
        _testLevelData = DataHub.Instance.ReturnGridString();
    }
}