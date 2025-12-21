using System;
using UnityEngine;

// 辞書のキーとして使う構造体
public readonly struct InventoryKey : IEquatable<InventoryKey>
{
    public readonly GridString Type;   // 種類 (DAS, INV, etc...)
    public readonly int Id;            // ID (なければ -1)
    public readonly long Weight;       // 重み (関係なければ -1)
    public readonly Conditions Condition; // ★ここがEnumになりました

    // コンストラクタ
    public InventoryKey(GridString type, int id = -1, long weight = -1, Conditions condition = default)
    {
        Type = type;
        Id = id;
        Weight = weight;
        Condition = condition;
    }

    // 等価判定 (Enumはそのまま == で比較できます)
    public bool Equals(InventoryKey other)
    {
        return Type == other.Type &&
               Id == other.Id &&
               Weight == other.Weight &&
               Condition == other.Condition;
    }

    public override bool Equals(object obj) => obj is InventoryKey other && Equals(other);

    public override int GetHashCode()
    {
        return HashCode.Combine(Type, Id, Weight, Condition);
    }

    public override string ToString()
    {
        return $"{Type} (ID:{Id}, W:{Weight}, Cond:{Condition})";
    }
}