using System;
using UnityEngine;

namespace Assets.BigBallsAssets.Scripts.Data.Settings
{
    [Serializable]
    public class CardViewAnimatorSettings
    {
        [field: SerializeField] public float AppearDuration { get; private set; } = 1f;
        [field: SerializeField] public float AppearStartScale { get; private set; } = 0f;
        [field: SerializeField] public float DisappearDuration { get; private set; } = 0.5f;

        [field: SerializeField] public float ClickPopScale { get; private set; } = 1.08f;
        [field: SerializeField] public float ClickPopDuration { get; private set; } = 0.08f;

        [field: SerializeField] public float HoverScale { get; private set; } = 1.06f;
        [field: SerializeField] public float HoverDuration { get; private set; } = 0.12f;
    }
}
