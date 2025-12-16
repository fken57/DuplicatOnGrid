using System.Collections.Generic;
using UnityEngine;

public class DataHub : MonoBehaviour
{
    public static DataHub Instance;

    // ここが None だとエラーになります！
    [SerializeField] private PuzzleLevelData puzzleData; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public GridRow[] ReturnGridString()
    {
        // ★ここが修正ポイント：データがない場合のガードを入れる
        if (puzzleData == null)
        {
            Debug.LogError("【エラー】DataHub に PuzzleLevelData がセットされていません！Inspectorを確認してください。");
            return null; // nullを返して、呼び出し元で処理させる
        }

        // ここで puzzleData が null だと、次の .rows で NullReferenceException になります
        return puzzleData.GetAllGrid(); 
    }

    public Dictionary<GridString, int> ReturnGridInventory(){
        return puzzleData.GetInventoryAsDict();
    }
}