using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "StageDatabase", menuName = "Puzzle/Stage Database")]
public class PuzzleDataSender : ScriptableObject
{
    [Header("ステージリスト")]
    [Tooltip("プレイさせたい順番にレベルデータを登録してください")]
    public List<PuzzleLevelData> levels = new List<PuzzleLevelData>();

    // ■ 番号(index)からステージデータを取得する便利関数
    public PuzzleLevelData GetLevelData(int index)
    {
        // 範囲内かチェックしてから返す
        if (index >= 0 && index < levels.Count)
        {
            return levels[index];
        }
        
        Debug.LogWarning($"ステージ {index} は存在しません！");
        return null;
    }

    // ■ ステージ数を返す
    public int Count => levels.Count;
}