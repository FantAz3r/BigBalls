using System;
using System.Collections.Generic;
using Assets.BigBallsAssets.Scripts.Data.Settings;
using Assets.BigBallsAssets.Scripts.ScriptableObject.Datas;
using AYellowpaper.SerializedCollections;
using BigBalls.Services;
using UnityEngine;
using UnityEngine.Audio;

[CreateAssetMenu(fileName = "GameConfig", menuName = "Configs/GameConfig")]

public class GameConfig : ScriptableObject
{
    [Header("Sounds")]
    public AudioMixer AudioMixer;
    public List<SoundStruct> BackgroundSounds = new();
    public List<SoundStruct> MenuBackgroundSounds = new();


    [Header("Scores")]
    public int BaseKillScore = 10;
    public int MaxCombo = 25;
    [Range(1f, 3f)] public float ComboKillBonus = 1.15f;
    public float ComboWindowSeconds = 3f;
    public int BaseLevelScore = 100;
    public float LevelGrowth = 1.2f;
    public List<float> StarMyltyplyers = new();

    [Header("InGameReward")]
    public float ReinforceReward = 50;

    [Header("Liderboards")]
    public string MainLiderboard;

    [Header("Shop Settings")]
    public int[] DailyOfferPrices = new int[] { 50, 150, 450, 1050, 3000, 6000 };
    public int MaxAdRefreshesPerDay = 3;
    public SerializedDictionary<Rarity, int> CostPerRarity = new();
    public SerializedDictionary<Rarity, int> UpgradePriceByRarity = new();
    public SerializedDictionary<Rarity, int> BallExpByRarity = new();
    public SerializedDictionary<Rarity, float> CardExpByRarity = new();
    public float UpgradePriceMultiplier = 2f;

    [Header("Slots")]
    public int[] BallSlotPrices;
    public int[] ArtefactSlotPrices;
    public SerializedDictionary<Rarity, Color> Colors = new();

    [Header("Boosters")]
    public int X2Price = 500;
    public int X3Price = 10000;
    public float TemporaryX3DurationSeconds = 20 * 60;

    [Header("RewardID")]
    public SerializedDictionary<AdvId, int> ADVCooldowns = new();

    [field: SerializeField]
    public CardSelectorSettings CardSelectorSettings { get; private set; }

    [field: SerializeField]
    public CardViewAnimatorSettings CardViewAnimatorSettings { get; private set; }

}

[Serializable]
public class EquipmentOfferConfig
{
    public ItemType ItemType;
    public int ExpReward;
    public int Price;
}

[Serializable]
public class BoosterConfig
{
    public int Multiplier;
    public int Price;
    public float DurationSec;
}
