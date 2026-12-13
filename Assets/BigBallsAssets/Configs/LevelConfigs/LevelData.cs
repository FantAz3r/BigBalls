using System;
using System.Collections.Generic;
using BigBalls.Infrastructure;
using UnityEngine;

namespace BigBalls.Configs
{
    [CreateAssetMenu(fileName = "Datas", menuName = "Datas/LevelData")]
    public class LevelData : ScriptableObject
    {
        public List<LevelConfig> LevelConfigs = new List<LevelConfig>();

        public LevelConfig Get(LevelID level)
        {
            foreach (var item in LevelConfigs)
            {
                if (item.Level == level)
                {
                    return item;
                }
            }

            throw new ArgumentException();
        }
    }
}
