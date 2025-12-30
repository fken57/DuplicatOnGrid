using UnityEngine;
using R3;
using System.Collections.Generic;
using System.Numerics;

public class ForbiddenArea : MonoBehaviour
{
    private GridString _runtimeGridString;

    void Start()
    {
        SetUP(OperationManager.Instance);
    }

    void SetUP(OperationManager _operationManager)
    {
        _operationManager.FirstClickedStringRb
            .Subscribe(clickedString =>
            {
                _runtimeGridString = clickedString;
            });
    }

    public bool IsPutableOnEmptyCell(Vector2Int pos)
    {
        var _gridData = DataHub.Instance.ReturnGridString();
        if(_runtimeGridString == GridString.BDD || _runtimeGridString == GridString.BDL || _runtimeGridString == GridString.BRD || _runtimeGridString == GridString.BUD)
        {
            var modifiedPos = new Vector2Int(pos.x, pos.y + 1);
            var modifiedPosX = modifiedPos.x;
            var modifiedPosY = modifiedPos.y;
            if(modifiedPosX < 0 || modifiedPosY < 0 || modifiedPosY >= _gridData.Length || modifiedPosX >= _gridData[modifiedPosY].columns.Length)
            {
                return false;
            }
            else if(_gridData[modifiedPosY].columns[modifiedPosX] == GridString.WAL)
            {
                return false;
            }
        }
        if(_runtimeGridString == GridString.BUL || _runtimeGridString == GridString.BLL || _runtimeGridString == GridString.BUL || _runtimeGridString == GridString.BRL)
        {
            var modifiedPos = new Vector2Int(pos.x -1, pos.y);
            var modifiedPosX = modifiedPos.x;
            var modifiedPosY = modifiedPos.y;
            if(modifiedPosX < 0 || modifiedPosY < 0 || modifiedPosY >= _gridData.Length || modifiedPosX >= _gridData[modifiedPosY].columns.Length)
            {
                return false;
            }
            else if(_gridData[modifiedPosY].columns[modifiedPosX] == GridString.WAL)
            {
                return false;
            }
        }
        if(_runtimeGridString == GridString.BUR || _runtimeGridString == GridString.BRR || _runtimeGridString == GridString.BRL || _runtimeGridString == GridString.BRD)
        {
            var modifiedPos = new Vector2Int(pos.x +1, pos.y);
            var modifiedPosX = modifiedPos.x;
            var modifiedPosY = modifiedPos.y;
            if(modifiedPosX < 0 || modifiedPosY < 0 || modifiedPosY >= _gridData.Length || modifiedPosX >= _gridData[modifiedPosY].columns.Length)
            {
                return false;
            }
            else if(_gridData[modifiedPosY].columns[modifiedPosX] == GridString.WAL)
            {
                return false;
            }
        }
        if(_runtimeGridString == GridString.BUU || _runtimeGridString == GridString.BUL || _runtimeGridString == GridString.BUD || _runtimeGridString == GridString.BUR)
        {
            var modifiedPos = new Vector2Int(pos.x, pos.y - 1);
            var modifiedPosX = modifiedPos.x;
            var modifiedPosY = modifiedPos.y;
            if(modifiedPosX < 0 || modifiedPosY < 0 || modifiedPosY >= _gridData.Length || modifiedPosX >= _gridData[modifiedPosY].columns.Length)
            {
                return false;
            }
            else if(_gridData[modifiedPosY].columns[modifiedPosX] == GridString.WAL)
            {
                return false;
            }
        }
        if(_runtimeGridString == GridString.WAL)
        {
            Vector2Int upPos = new Vector2Int(pos.x, pos.y - 1);
            Vector2Int downPos = new Vector2Int(pos.x, pos.y + 1);
            Vector2Int leftPos = new Vector2Int(pos.x + 1, pos.y);
            Vector2Int rightPos = new Vector2Int(pos.x - 1, pos.y);
            if(upPos.x >= 0 && upPos.y >= 0 && upPos.y < _gridData.Length && upPos.x < _gridData[upPos.y].columns.Length)
            {
                var upCell = _gridData[upPos.y].columns[upPos.x];
                if(upCell == GridString.BDD || upCell == GridString.BDL || upCell == GridString.BRD || upCell == GridString.BUD)
                {
                    return false;
                }
            }
            if(downPos.x >= 0 && downPos.y >= 0 && downPos.y < _gridData.Length && downPos.x < _gridData[downPos.y].columns.Length)
            {
                var downCell = _gridData[downPos.y].columns[downPos.x];
                if(downCell == GridString.BUU || downCell == GridString.BUL || downCell == GridString.BUR || downCell == GridString.BUD)
                {
                    return false;
                }
            }
            if(leftPos.x >= 0 && leftPos.y >= 0 && leftPos.y < _gridData.Length && leftPos.x < _gridData[leftPos.y].columns.Length)
            {
                var leftCell = _gridData[leftPos.y].columns[leftPos.x];
                if(leftCell == GridString.BLL || leftCell == GridString.BDL || leftCell == GridString.BUL || leftCell == GridString.BRL)
                {
                    return false;
                }
            }
            if(rightPos.x >= 0 && rightPos.y >= 0 && rightPos.y < _gridData.Length && rightPos.x < _gridData[rightPos.y].columns.Length)
            {
                var rightCell = _gridData[rightPos.y].columns[rightPos.x];
                if(rightCell == GridString.BRR || rightCell == GridString.BRD || rightCell == GridString.BUR || rightCell == GridString.BRL)
                {
                    return false;
                }
            }
        }
        return true;
    }

}
