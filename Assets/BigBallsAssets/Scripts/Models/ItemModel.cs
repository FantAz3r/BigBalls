using System;
using System.Collections.Generic;
using BigBalls.Configs;
using BigBalls.GameplayObjects;
using BigBalls.Saves;
using BigBalls.Services;
using UnityEngine;
using VContainer;
using YG;

namespace BigBalls.StaticData
{
    public abstract class ItemModel : ICardModel
    {
        private const string RuLanguage = "ru";
        private const string EnLanguage = "en";
        private const string TRLanguage = "tr";

        public ItemModel (int id, ItemConfig config, int level = 0, float exp = 0)
        {
            ID = id;
            Config = config;
            NoneGameLevel = level;
            ItemEXP = exp;

            if (config != null)
                IsOpen = config.IsOpen;
        }

        public event Action<ICardModel> Upgraded;
        public event Action<ICardModel> Changed;

        public int ID { get; private set; }
        public StatViewService StatViewService { get; set; }
        public GameConfig GameConfig { get; private set; }
        public ItemConfig Config { get; private set; }
        public float ItemEXP { get; private set; }
        public bool IsOpen { get; private set; }
        public int MaxLevel { get; private set; } = 15;
        public int MaxNoneGameLevel { get; private set; } = 5;
        public int NoneGameLevel { get; private set; } = 0;
        public int EuqipmentLevel { get; private set; }
        public int InGameLevel { get; private set; }
        public int MaxInGameLevel { get; private set; } = 5;
        public bool HasPlayer { get; private set; }
        public ItemModel SourceModel { get; protected set; }

        public float Price
        {
            get
            {
                if (IsOpen == false)
                    return GetUnlockPrice();

                return GetUpgradePrice(NoneGameLevel + 1);
            }
        }

        public float EXPForNextLevel => GetUpgradePrice(NoneGameLevel + 1);

        public CardType Type => Config.Type;
        public int Level => NoneGameLevel + InGameLevel + EuqipmentLevel;

        public string Name => OnCorrectLanguage(Config.NameRU, Config.NameEN, Config.NameTR);
        public string Description => OnCorrectLanguage(Config.DescriptionRU, Config.DescriptionEN, Config.DescriptionTR);

        [Inject]
        public void Construct (IResourceLoader resourceLoader)
        {
            GameConfig = resourceLoader.Load<GameConfig>();
        }

        public virtual ItemModel Clone(int newId)
        {
            var clone = (ItemModel)MemberwiseClone();
            clone.ID = newId;
            clone.Upgraded = null;
            clone.Changed = null;
            clone.SourceModel = this;
            return clone;
        }

        public void SetInGameLevel(int level) => InGameLevel = level;
        public void SetNoneGameLevel(int level) => NoneGameLevel = level;
        public void SetItemEXP(float exp) => ItemEXP = exp;
        public void SetIsOpen(bool open) => IsOpen = open;
        public void SetHasPlayer(bool has) => HasPlayer = has;


        private int GetUnlockPrice ()
        {
            if (GameConfig != null &&
                GameConfig.CostPerRarity.TryGetValue(Config.Rarity, out int price))
                return price;

            return 0;
        }



        protected virtual float GetUpgradePrice (int level)
        {
            if (level <= 0)
                return 0;

            float basePrice = 0;

            if (GameConfig != null &&
                GameConfig.CardExpByRarity.TryGetValue(Config.Rarity, out float cfgPrice))
                basePrice = cfgPrice;

            if (basePrice <= 0)
                return 0;

            if (level == 1)
                return basePrice;

            float multiplier = GameConfig != null ? GameConfig.UpgradePriceMultiplier : 2f;
            float price = basePrice * Mathf.Pow(multiplier, level - 1);

            return Mathf.RoundToInt(price);
        }

        public void Upgrade ()
        {
            if (InGameLevel < MaxInGameLevel)
            {
                InGameLevel++;
                Upgraded?.Invoke(this);
                BindStats();
            }
        }

        public bool TryUpgradeNoneGameLevel ()
        {
            if (NoneGameLevel < MaxNoneGameLevel)
            {
                if (ItemEXP >= EXPForNextLevel)
                {
                    ItemEXP -= EXPForNextLevel;
                    NoneGameLevel++;
                    Upgraded?.Invoke(this);
                    BindStats();
                    return true;
                }

                return false;
            }

            return false;
        }

        public void AddToPlayer ()
        {
            HasPlayer = true;
            Changed?.Invoke(this);
        }

        public void RemoveFromPlayer ()
        {
            HasPlayer = false;
            Changed?.Invoke(this);
        }

        public void OpenItem () => IsOpen = true;

        public void InitFromData (CardSaveData data)
        {
            ID = data.Id;
            NoneGameLevel = data.NoneGameLevel;
            IsOpen = data.IsOpen;
            ItemEXP = data.ItemExp;
            HasPlayer = data.HasPlayer;
        }

        public void AddItemEXP (float value)
        {
            if (value <= 0)
                return;

            ItemEXP += value;
            Changed?.Invoke(this);
        }

        public void RemoveItemEXP (float value)
        {
            if (value <= 0)
                return;

            ItemEXP -= value;

            if (ItemEXP < 0)
                ItemEXP = 0;

            Changed?.Invoke(this);
        }

        public void SetEquipmentLevel (int level) => EuqipmentLevel = level;

        public virtual CardSaveData CreateSaveData () => new CardSaveData(ID, IsOpen, ItemEXP, NoneGameLevel, HasPlayer);

        public virtual void BindStats () { }

        protected virtual List<ItemStat> GetStats () => null;

        public List<ItemStat> GetStatsText (bool isViewNextLevel)
        {
            var stats = GetStats();

            if (stats == null || stats.Count == 0)
                return new List<ItemStat>();

            if (isViewNextLevel)
                return stats;

            var result = new List<ItemStat>(stats.Count);
            foreach (var stat in stats)
                result.Add(new ItemStat(stat.Name, stat.Value, 0f, stat.IsPercent));

            return result;
        }

        private string OnCorrectLanguage (string ru, string en, string tr)
        {
            string lang = YG2.lang;

            switch (lang)
            {
                case RuLanguage:
                    return ru;
                case EnLanguage:
                    return en;
                case TRLanguage:
                    return tr;
                default:
                    return string.Empty;
            }
        }
    }
}