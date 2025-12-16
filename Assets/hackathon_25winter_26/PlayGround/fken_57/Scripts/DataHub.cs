using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Video;
using Unity.VisualScripting.Dependencies.NCalc; // Array.Copyを使うために必要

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
        _gridRow = new GridRow[sourceRows.Length];

        // 3. 中身を1行ずつコピーする
        for (int i = 0; i < sourceRows.Length; i++)
        {
            _gridRow[i] = new GridRow();

            int colLength = sourceRows[i].columns.Length;
            _gridRow[i].columns = new GridString[colLength];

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
}