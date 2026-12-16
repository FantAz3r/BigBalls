using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IStatModifier
{
    public int Priority { get; }

    public void Modify (StatsVisitor visitor);
}
