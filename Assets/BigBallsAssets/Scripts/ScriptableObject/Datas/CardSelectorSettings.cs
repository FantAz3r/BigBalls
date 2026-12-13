using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace Assets.BigBallsAssets.Scripts.ScriptableObject.Datas
{
    [Serializable]
    public class CardSelectorSettings
    {
        [SerializeField] private SerializedDictionary<Rarity, float> _rarityChances;

        [field: SerializeField] public int CardsPerSelect { get; private set; } = 3;

        public IReadOnlyDictionary<Rarity, float> RarityChances => _rarityChances;
    }
}
