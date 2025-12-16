using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Video; // Array.Copyを使うために必要

public class DataHub : MonoBehaviour
{
    public static DataHub Instance;

    [SerializeField] private PuzzleLevelData puzzleData; 
    
    // ここはあくまで「ゲーム中にいじる用」の一時データとします
    private GridRow[] _gridRow;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // ★修正: そのまま代入せず、コピーを作成する関数を呼ぶ
        InitializeRuntimeGrid();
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

        // 2. 新しい配列の箱を用意する（これで参照が切れます）
        _gridRow = new GridRow[sourceRows.Length];

        // 3. 中身を1行ずつコピーする
        for (int i = 0; i < sourceRows.Length; i++)
        {
            // 行（GridRow）自体もクラスなので、new して作り直す必要がある
            _gridRow[i] = new GridRow();

            // その行の中にある列（columns）の配列も new して作り直す
            int colLength = sourceRows[i].columns.Length;
            _gridRow[i].columns = new GridString[colLength];

            // 値をコピーする (Enumは値型なので、これで値だけコピーされる)
            Array.Copy(sourceRows[i].columns, _gridRow[i].columns, colLength);
        }
        
        Debug.Log("グリッドデータのディープコピーが完了しました（元データは安全です）");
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
        if(puzzleData == null) return null;
        return puzzleData.GetInventoryAsDict();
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
        return puzzleData.GetBrackets();
    }

    public List<OperationType> ReturnOperation()
    {
        return puzzleData.GetOperationString();
    }
}