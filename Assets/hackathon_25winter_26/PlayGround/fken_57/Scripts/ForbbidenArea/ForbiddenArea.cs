using UnityEngine;
using R3;
using System.Collections.Generic;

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
        if(_runtimeGridString == GridString.BUR || _runtimeGridString == GridString.BRR || _runtimeGridString == GridString.BUR || _runtimeGridString == GridString.BRD)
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
        return true;
    }

}
