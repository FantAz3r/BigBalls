using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AddFlatStatModifier : IStatModifier
{
    private readonly int _value;

    public AddFlatStatModifier (int value, int priority)
    {
        _value = value;
        Priority = priority;
    }

    public int Priority { get; }

    public void Modify (StatsVisitor visitor)
    {
        visitor.AffectFlat(x => x + _value);
    }
}
