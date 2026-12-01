using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Localization;
using UnityEngine;
using Math = Utils.Math;

[CreateAssetMenu(fileName = "HunterCompassConfig", menuName = "Configs/BahaviourConfig/HunterCompassConfig")]
[Serializable]
public class HunterCompassConfig : EffectConfig
{
    public float IdleTimeout = 3f;
    public float SearchRadius = 0f;

    public float IdleTimeoutPerLevel = -0.1f;

    public int MaxTriggersPerSpawn = 1;
    public int[] ExtraTriggerLevels = { 5, 10 };

    public override BehaviourType Type => BehaviourType.HunterCompass;

    public float GetTimeout (int level) => Math.Additive(IdleTimeout, IdleTimeoutPerLevel, level);

    public int GetMaxTriggers (int level)
    {
        int result = MaxTriggersPerSpawn;

        if (ExtraTriggerLevels == null)
            return result;

        for (int i = 0; i < ExtraTriggerLevels.Length; i++)
        {
            if (level >= ExtraTriggerLevels[i])
                result++;
        }

        return result;
    }

    public override List<ItemStat> GetStats (int level)
    {
        int nextLevel = level + 1;

        return new List<ItemStat>()
        {
            new ItemStat( TextLocalizator.Timeout,GetTimeout(level),GetTimeout(nextLevel)),
            new ItemStat( TextLocalizator.Redirections, GetMaxTriggers(level), GetMaxTriggers(nextLevel))
        };
    }
}