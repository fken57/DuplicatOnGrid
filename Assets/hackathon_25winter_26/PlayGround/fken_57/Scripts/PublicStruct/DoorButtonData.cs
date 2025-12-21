using UnityEngine;
using System; 

// ----------------------------------------------------
// 共通インターフェース
// ----------------------------------------------------
public interface IGridDetailData
{
    InventoryKey GetKey();
}

// ----------------------------------------------------
// データクラス定義 (Clone と GetKey の両方を実装)
// ----------------------------------------------------

[System.Serializable]
public class ForDoorButtonData : IGridDetailData
{
    public Vector2Int DoorButtonLocation = new Vector2Int(-1,-1);
    public int DoorButtonId;
    public long WeightThreshold;
    public Conditions ButtonCondition; // Enum

    // ★集計用のキーを作成 (IDで区別)
    public InventoryKey GetKey() => new InventoryKey(GridString.DAS, id: DoorButtonId , weight: WeightThreshold, condition: ButtonCondition);

    // ★複製の作成
    public ForDoorButtonData Clone()
    {
        return new ForDoorButtonData
        {
            DoorButtonLocation = this.DoorButtonLocation,
            DoorButtonId = this.DoorButtonId,
            WeightThreshold = this.WeightThreshold,
            ButtonCondition = this.ButtonCondition
        };
    }
}

[System.Serializable]
public class ForInventionButtonData : IGridDetailData
{
    public Vector2Int InventionButtonLocation = new Vector2Int(-1,-1);
    public bool IsEternal;
    public long WeightThreshold;
    public Conditions ButtonCondition;

    // ★集計用のキーを作成 (重みと条件で区別)
    public InventoryKey GetKey() => new InventoryKey(GridString.INV, id: -1, weight: WeightThreshold, condition: ButtonCondition);

    // ★複製の作成
    public ForInventionButtonData Clone()
    {
        return new ForInventionButtonData
        {
            InventionButtonLocation = this.InventionButtonLocation,
            IsEternal = this.IsEternal,
            WeightThreshold = this.WeightThreshold,
            ButtonCondition = this.ButtonCondition
        };
    }
}

[System.Serializable]
public class DoorData : IGridDetailData
{
    public Vector2Int DoorLocation  = new Vector2Int(-1,-1);
    public int DoorButtonId;

    // ★集計用のキーを作成 (IDで区別)
    public InventoryKey GetKey() => new InventoryKey(GridString.DDD, id: DoorButtonId);

    // ★複製の作成
    public DoorData Clone()
    {
        return new DoorData
        {
            DoorLocation = this.DoorLocation,
            DoorButtonId = this.DoorButtonId
        };
    }
}

[System.Serializable]
public class WarpHoleData : IGridDetailData
{
    public Vector2Int WarpHoleLocation  = new Vector2Int(-1,-1);
    public int WarpHoleId;

    // ★集計用のキーを作成 (IDで区別)
    public InventoryKey GetKey() => new InventoryKey(GridString.WWW, id: WarpHoleId);

    // ★複製の作成
    public WarpHoleData Clone()
    {
        return new WarpHoleData
        {
            WarpHoleLocation = this.WarpHoleLocation,
            WarpHoleId = this.WarpHoleId
        };
    }
}