using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlatStatModifier : IStatModifier
{
    private readonly float _value;

    public FlatStatModifier (float value, int priority)
    {
        _value = value;
        Priority = priority;
    }

    public int Priority { get; }

    public void Modify (StatsVisitor visitor)
    {
        visitor.AffectMultiplier(x => x * _value);
    }
}
