using System.Collections.Generic;
using System.Linq;

public class StatsCalculator
{
    private List<IStatModifier> _effects = new List<IStatModifier>();

    public void AddEffect (IStatModifier effect)
    {
        _effects.Add(effect);
    }

    public float Calculate (float @base)
    {
        StatsVisitor visitor = new StatsVisitor(@base);

        foreach (IStatModifier effect in _effects.OrderBy(effect => effect.Priority))
            effect.Modify(visitor);

        return visitor.Result;
    }
}