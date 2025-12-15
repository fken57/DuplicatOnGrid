using System.Collections.Generic;
using UnityEngine;

public class CreateInventCells : MonoBehaviour
{
    Dictionary<CellType,int> CellTypeDict = new Dictionary<CellType,int>();

    void Awake()
    {
        CellTypeDict.Add(CellType.Wall,8);
        CellTypeDict.Add(CellType.BLeftUp,2);
    }

    void SetInventory()
    {
        
    }
}
