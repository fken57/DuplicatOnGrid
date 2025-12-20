using System; // Actionを使うために必要
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "StageDatabase", menuName = "Puzzle/Stage Database")]
public class PuzzleDataSender : ScriptableObject
{
    [Header("ステージリスト")]
    [Tooltip("プレイさせたい順番にレベルデータを登録してください")]
    public List<PuzzleLevelData> levels = new List<PuzzleLevelData>();
    [SerializeField] int _currentLevelIndex = 0;
    public Action OnStageSelected;

    public void SetCurrentLevelIndex(int index)
    {
        if (index >= 0 && index < levels.Count)
        {
            _currentLevelIndex = index;
            OnStageSelected?.Invoke();
        }
        else
        {
            Debug.LogWarning($"ステージ {index} は存在しません！");
        }
    }

    public PuzzleLevelData GetCurrentLevelData()
    {
        return levels[_currentLevelIndex];
    }

    // ■ ステージ数を返す
    public int Count => levels.Count;
}