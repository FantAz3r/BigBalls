using System.Collections.Generic;
using BigBalls.GameplayObjects;
using BigBalls.UI;
using YG;

namespace BigBalls.Localization
{
    public static class TextLocalizator
    {
        private const string Russian = "ru";
        private const string English = "en";
        private const string Turkish = "tr";

        private static readonly Dictionary<EntityType, Dictionary<string, string>> EntityTypeDict =
            new Dictionary<EntityType, Dictionary<string, string>>
            {
                {
                    EntityType.None, new Dictionary<string, string>
                    {
                        { Russian, "нет" },
                        { English, "none" },
                        { Turkish, "yok" },
                    }
                },
                {
                    EntityType.Enemy, new Dictionary<string, string>
                    {
                        { Russian, "враг" },
                        { English, "enemy" },
                        { Turkish, "düşman" },
                    }
                },
                {
                    EntityType.UniqueBall, new Dictionary<string, string>
                    {
                        { Russian, "уникальный шар" },
                        { English, "unique ball" },
                        { Turkish, "benzersiz top" },
                    }
                },
                {
                    EntityType.Player, new Dictionary<string, string>
                    {
                        { Russian, "игрок" },
                        { English, "player" },
                        { Turkish, "oyuncu" },
                    }
                },
                {
                    EntityType.Boss, new Dictionary<string, string>
                    {
                        { Russian, "босс" },
                        { English, "boss" },
                        { Turkish, "şef" },
                    }
                },
                {
                    EntityType.LevelBoss, new Dictionary<string, string>
                    {
                        { Russian, "финальный босс" },
                        { English, "final boss" },
                        { Turkish, "seviye şefi" },
                    }
                },
                {
                    EntityType.BaseBall, new Dictionary<string, string>
                    {
                        { Russian, "базовый шар" },
                        { English, "base ball" },
                        { Turkish, "temel top" },
                    }
                },
            };

        private static readonly Dictionary<StatType, Dictionary<string, string>> StatTypeDict =
            new Dictionary<StatType, Dictionary<string, string>>
            {
                {
                    StatType.None, new Dictionary<string, string>
                    {
                        { Russian, "нет" },
                        { English, "none" },
                        { Turkish, "yok" },
                    }
                },
                {
                    StatType.Health, new Dictionary<string, string>
                    {
                        { Russian, "здоровье" },
                        { English, "health" },
                        { Turkish, "sağlık" },
                    }
                },
                {
                    StatType.Damage, new Dictionary<string, string>
                    {
                        { Russian, "урон" },
                        { English, "damage" },
                        { Turkish, "hasar" },
                    }
                },
                {
                    StatType.MoveSpeed, new Dictionary<string, string>
                    {
                        { Russian, "скорость движения" },
                        { English, "move speed" },
                        { Turkish, "hareket hızı" },
                    }
                },
                {
                    StatType.RotationSpeed, new Dictionary<string, string>
                    {
                        { Russian, "скорость вращения" },
                        { English, "rotation speed" },
                        { Turkish, "dönme hızı" },
                    }
                },
                {
                    StatType.Armor, new Dictionary<string, string>
                    {
                        { Russian, "броня" },
                        { English, "armor" },
                        { Turkish, "zırh" },
                    }
                },
                {
                    StatType.HealthRegen, new Dictionary<string, string>
                    {
                        { Russian, "регенерация здоровья" },
                        { English, "health regen" },
                        { Turkish, "can yenilenmesi" },
                    }
                },
                {
                    StatType.Evasion, new Dictionary<string, string>
                    {
                        { Russian, "уворот" },
                        { English, "evasion" },
                        { Turkish, "kaçınma" },
                    }
                },
                {
                    StatType.AttackSpeed, new Dictionary<string, string>
                    {
                        { Russian, "скорость атаки" },
                        { English, "attack speed" },
                        { Turkish, "saldırı hızı" },
                    }
                },
                {
                    StatType.BallBag, new Dictionary<string, string>
                    {
                        { Russian, "размер сумки" },
                        { English, "ball bag size" },
                        { Turkish, "top çantası" },
                    }
                },
                {
                    StatType.Experience, new Dictionary<string, string>
                    {
                        { Russian, "опыт" },
                        { English, "experience" },
                        { Turkish, "deneyim" },
                    }
                },
            };

        private static readonly Dictionary<WindowType, Dictionary<string, string>> WindowTypeDict =
            new Dictionary<WindowType, Dictionary<string, string>>
            {
                {
                    WindowType.None, new Dictionary<string, string>
                    {
                        { Russian, "нет" },
                        { English, "none" },
                        { Turkish, "yok" },
                    }
                },
                {
                    WindowType.Shop, new Dictionary<string, string>
                    {
                        { Russian, "магазин" },
                        { English, "shop" },
                        { Turkish, "dükkan" },
                    }
                },
                {
                    WindowType.WinLevelMenu, new Dictionary<string, string>
                    {
                        { Russian, "меню победы" },
                        { English, "win level menu" },
                        { Turkish, "seviye kazanma menüsü" },
                    }
                },
                {
                    WindowType.StartLevelMenu, new Dictionary<string, string>
                    {
                        { Russian, "меню начала уровня" },
                        { English, "start level menu" },
                        { Turkish, "seviye başlatma menüsü" },
                    }
                },
                {
                    WindowType.LouseLevelMenu, new Dictionary<string, string>
                    {
                        { Russian, "меню поражения" },
                        { English, "lose level menu" },
                        { Turkish, "seviye kaybetme menüsü" },
                    }
                },
                {
                    WindowType.Settings, new Dictionary<string, string>
                    {
                        { Russian, "настройки" },
                        { English, "settings" },
                        { Turkish, "ayarlar" },
                    }
                },
                {
                    WindowType.Pause, new Dictionary<string, string>
                    {
                        { Russian, "пауза" },
                        { English, "pause" },
                        { Turkish, "duraklat" },
                    }
                },
                {
                    WindowType.CardMenu, new Dictionary<string, string>
                    {
                        { Russian, "меню карт" },
                        { English, "card menu" },
                        { Turkish, "kart menüsü" },
                    }
                },
                {
                    WindowType.HUD, new Dictionary<string, string>
                    {
                        { Russian, "интерфейс" },
                        { English, "HUD" },
                        { Turkish, "gösterge paneli" },
                    }
                },
                {
                    WindowType.MainMenu, new Dictionary<string, string>
                    {
                        { Russian, "главное меню" },
                        { English, "main menu" },
                        { Turkish, "ana menü" },
                    }
                },
                {
                    WindowType.Background, new Dictionary<string, string>
                    {
                        { Russian, "фон" },
                        { English, "background" },
                        { Turkish, "arka plan" },
                    }
                },
                {
                    WindowType.WaveViewer, new Dictionary<string, string>
                    {
                        { Russian, "отображатель волн" },
                        { English, "wave viewer" },
                        { Turkish, "dalga görüntüleyici" },
                    }
                },
                {
                    WindowType.Joystick, new Dictionary<string, string>
                    {
                        { Russian, "джойстик" },
                        { English, "joystick" },
                        { Turkish, "joystick" },
                    }
                },
                {
                    WindowType.Inventory, new Dictionary<string, string>
                    {
                        { Russian, "Инвентарь" },
                        { English, "Inventory" },
                        { Turkish, "Envanter" },
                    }
                },
                {
                    WindowType.LeaderBoard, new Dictionary<string, string>
                    {
                        { Russian, "Таблица Лидеров" },
                        { English, "Leaderboard" },
                        { Turkish, "Liderlik Tablosu" },
                    }
                },
            };

        private static readonly Dictionary<Rarity, Dictionary<string, string>> RarityDict =
              new Dictionary<Rarity, Dictionary<string, string>>
              {
                {
                    Rarity.None, new Dictionary<string, string>
                    {
                        { Russian, "нет" },
                        { English, "none" },
                        { Turkish, "yok" },
                    }
                },
                {
                    Rarity.Common, new Dictionary<string, string>
                    {
                        { Russian, "обычный" },
                        { English, "common" },
                        { Turkish, "yaygın" },
                    }
                },
                {
                    Rarity.Rare, new Dictionary<string, string>
                    {
                        { Russian, "редкий" },
                        { English, "rare" },
                        { Turkish, "nadir" },
                    }
                },
                {
                    Rarity.Epic, new Dictionary<string, string>
                    {
                        { Russian, "эпический" },
                        { English, "epic" },
                        { Turkish, "epik" },
                    }
                },
                {
                    Rarity.Legendary, new Dictionary<string, string>
                    {
                        { Russian, "легендарный" },
                        { English, "legendary" },
                        { Turkish, "efsanevi" },
                    }
                },
              };


        private static readonly Dictionary<string, string> MergeDict = new Dictionary<string, string>
        {
            { Russian, "Слияние" },
            { English, "Merge" },
            { Turkish, "Birleşme" },
        };

        private static readonly Dictionary<string, string> BuyDict = new Dictionary<string, string>
        {
            { Russian, "Купить" },
            { English, "Buy" },
            { Turkish, "Almak" },
        };

        private static readonly Dictionary<string, string> BallSlotsDict = new Dictionary<string, string>
        {
            { Russian, "+ Слот для шаров" },
            { English, "+ Ball Slot" },
            { Turkish, "+ Top yuvası" },
        };

        private static readonly Dictionary<string, string> ArtefactSlotsDict = new Dictionary<string, string>
        {
            { Russian, "+ Слот для артефактов" },
            { English, "+ Artefact Slot" },
            { Turkish, "+ Eser yuvası" },
        };

        private static readonly Dictionary<string, string> PurchasedDict = new Dictionary<string, string>
        {
            { Russian, "Куплено" },
            { English, "Purchased" },
            { Turkish, "Satın Alındı" },
        };

        private static readonly Dictionary<string, string> HourDict = new Dictionary<string, string>
        {
            { Russian, "ч" },
            { English, "h" },
            { Turkish, "s" },
        };

        private static readonly Dictionary<string, string> AllSlotsOpenDict = new Dictionary<string, string>
        {
            { Russian, "Все слоты открыты" },
            { English, "All slots are open" },
            { Turkish, "Tüm slotlar açık" },
        };

        private static readonly Dictionary<string, string> MinuteDict = new Dictionary<string, string>
        {
            { Russian, "м" },
            { English, "m" },
            { Turkish, "d" },
        };

        private static readonly Dictionary<string, string> UpdateInDict = new Dictionary<string, string>
        {
            { Russian, "Обновление через" },
            { English, "Update in" },
            { Turkish, "Sonra güncelleme" },
        };

        private static readonly Dictionary<string, string> MaxStacksDict = new Dictionary<string, string>
        {
            { Russian, "Максимум стаков" },
            { English, "Max stacks" },
            { Turkish, "Maksimum yığınlar" },
        };

        private static readonly Dictionary<string, string> DamagePerLootDict = new Dictionary<string, string>
        {
            { Russian, "Урон за ресурс" },
            { English, "Damage per item" },
            { Turkish, "Ürün başına hasar" },
        };

        private static readonly Dictionary<string, string> LootBonusDict = new Dictionary<string, string>
        {
            { Russian, "Доп. добыча" },
            { English, "Add. Loot" },
            { Turkish, "Ek madencilik" },
        };

        private static readonly Dictionary<string, string> AttackSpeedDict = new Dictionary<string, string>
        {
            { Russian, "Скорость стрельбы" },
            { English, "Fire rate" },
            { Turkish, "Yangın oranı" },
        };

        private static readonly Dictionary<string, string> StackDelayDict = new Dictionary<string, string>
        {
            { Russian, "Время 1 стака" },
            { English, "Stack delay" },
            { Turkish, "1 yığın süresi" },
        };

        private static readonly Dictionary<string, string> BreakChanceDict = new Dictionary<string, string>
        {
            { Russian, "Шанс разрушения" },
            { English, "Break chance" },
            { Turkish, "Şansı kırmak" },
        };
        private static readonly Dictionary<string, string> RedirectionsDict = new Dictionary<string, string>
        {
            { Russian, "Перенаправления" },
            { English, "Redirections" },
            { Turkish, "Yönlendirmeler" },
        };

        private static readonly Dictionary<string, string> TimeoutDict = new Dictionary<string, string>
        {
            { Russian, "Время ожидания" },
            { English, "Timeout" },
            { Turkish, "Zaman aşımı" },
        };

        private static readonly Dictionary<string, string> SlideDurationDict = new Dictionary<string, string>
        {
            { Russian, "Время скольжения" },
            { English, "Slide Duration" },
            { Turkish, "Slayt Süresi" },
        };

        private static readonly Dictionary<string, string> SpeedDict = new Dictionary<string, string>
        {
            { Russian, "Доп. Скорость" },
            { English, "Add. Speed" },
            { Turkish, "Ek. Hız" },
        };

        private static readonly Dictionary<string, string> HitsToProcDict = new Dictionary<string, string>
        {
            { Russian, "Ударов до срабатывания" },
            { English, "Hits to proc" },
            { Turkish, "Proc için isabetler" },
        };

        private static readonly Dictionary<string, string> SpeedPerKillDict = new Dictionary<string, string>
        {
            { Russian, "Скорость за убийство" },
            { English, "Speed per kill" },
            { Turkish, "Öldürme başına hız" },
        };

        private static readonly Dictionary<string, string> SplitBallsDict = new Dictionary<string, string>
        {
            { Russian, "Количество шаров" },
            { English, "Balls count" },
            { Turkish, "Top sayısı" },
        };

        private static readonly Dictionary<string, string> SplitHitsDict = new Dictionary<string, string>
        {
            { Russian, "Количество ударов" },
            { English, "Hit count" },
            { Turkish, "İsabet sayısı" },
        };

        private static readonly Dictionary<string, string> MissDict = new Dictionary<string, string>
        {
            { Russian, "Мимо" },
            { English, "Miss" },
            { Turkish, "Gaf" },
        };

        private static readonly Dictionary<string, string> CostDict = new Dictionary<string, string>
        {
            { Russian, "Цена" },
            { English, "Cost" },
            { Turkish, "Fiyat" },
        };

        private static readonly Dictionary<string, string> GoldDict = new Dictionary<string, string>
        {
            { Russian, "Золото" },
            { English, "Gold" },
            { Turkish, "Altın" },
        };

        private static readonly Dictionary<string, string> CardsDict = new Dictionary<string, string>
        {
            { Russian, "Карты" },
            { English, "Cards" },
            { Turkish, "Kartlar" },
        };

        private static readonly Dictionary<string, string> DamageDict = new Dictionary<string, string>
        {
            { Russian, "Урон" },
            { English, "Damage" },
            { Turkish, "Hasar" },
        };

        private static readonly Dictionary<string, string> ArmorReductionDict = new Dictionary<string, string>
        {
            { Russian, "Снижение Брони" },
            { English, "Armor Reduction" },
            { Turkish, "Zırhın Azaltılması" },
        };

        private static readonly Dictionary<string, string> EarthquakeDamageDict = new Dictionary<string, string>
        {
            { Russian, "Урон От Землетрясения" },
            { English, "Earthquake Damage" },
            { Turkish, "Deprem Hasarı" },
        };

        private static readonly Dictionary<string, string> LightningDamageDict = new Dictionary<string, string>
        {
            { Russian, "Урон От Молнии" },
            { English, "Lightning Damage" },
            { Turkish, "Yıldırım Hasarı" },
        };

        private static readonly Dictionary<string, string> LevelUPDict = new Dictionary<string, string>
        {
            { Russian, "Уровень Повышен" },
            { English, "Level UP" },
            { Turkish, "Seviye Yükseltildi" },
        };

        private static readonly Dictionary<string, string> NewDict = new Dictionary<string, string>
        {
            { Russian, "Новый" },
            { English, "New" },
            { Turkish, "Yeni" },
        };

        private static readonly Dictionary<string, string> VampirismDict = new Dictionary<string, string>
        {
            { Russian, "Вампиризм" },
            { English, "Vampirism" },
            { Turkish, "Vampirizm" },
        };

        private static readonly Dictionary<string, string> EXPDict = new Dictionary<string, string>
        {
            { Russian, "Опыт" },
            { English, "EXP" },
            { Turkish, "Deney" },
        };

        private static readonly Dictionary<string, string> LockedDict = new Dictionary<string, string>
        {
            { Russian, "Закрыто" },
            { English, "Locked" },
            { Turkish, "Kapalı" },
        };

        private static readonly Dictionary<string, string> StartBallMoveSpeedDict = new Dictionary<string, string>
        {
            { Russian, "Начальная Скорость" },
            { English, "Start Speed" },
            { Turkish, "Başlangıç Hızı" },
        };

        private static readonly Dictionary<string, string> AddMoveSpeedPerHitDict = new Dictionary<string, string>
        {
            { Russian, "Скорость За Отскок" },
            { English, "Speed Per Bounce" },
            { Turkish, "Ribaund Başına Hız" },
        };

        private static readonly Dictionary<string, string> ExplosionDamageDict = new Dictionary<string, string>
        {
            { Russian, "Взрывной Урон" },
            { English, "Explosion Damage" },
            { Turkish, "Patlama Hasarı" },
        };

        private static readonly Dictionary<string, string> LaserDamageDict = new Dictionary<string, string>
        {
            { Russian, "Урон От Лазера" },
            { English, "Laser Damage" },
            { Turkish, "Lazer Hasarı" },
        };

        private static readonly Dictionary<string, string> UnlockDict = new Dictionary<string, string>
        {
            { Russian, "Для разблокировки получи шар в игре" },
            { English, "To unlock, obtain a ball in the game" },
            { Turkish, "Kilidi açmak için oyunda bir top alın" },
        };

        private static readonly Dictionary<string, string> UpgradeDict = new Dictionary<string, string>
        {
            { Russian, "Улучшить" },
            { English, "Upgrade" },
            { Turkish, "Güncelleme" },
        };

        private static readonly Dictionary<string, string> DurationDict = new Dictionary<string, string>
        {
            { Russian, "Длительность" },
            { English, "Duration" },
            { Turkish, "Süre" },
        };

        private static readonly Dictionary<string, string> DamageMultiplyDict = new Dictionary<string, string>
        {
            { Russian, "Множитель Урона" },
            { English, "Damage Multiply" },
            { Turkish, "Hasar Çarpanı" },
        };

        private static readonly Dictionary<string, string> AttackDelayDict = new Dictionary<string, string>
        {
            { Russian, "Задержка Атаки" },
            { English, "Attack Delay" },
            { Turkish, "Saldırı Gecikmesi" },
        };

        private static readonly Dictionary<string, string> BurnDPSDict = new Dictionary<string, string>
        {
            { Russian, "Урон От Горения в секунду" },
            { English, "Burn Damage Per Second" },
            { Turkish, "Yanma Hasarı Saniye Başına" },
        };

        private static readonly Dictionary<string, string> PoisonDPSDict = new Dictionary<string, string>
        {
            { Russian, "Урон От Яда в секунду" },
            { English, "Poison Damage Per Second" },
            { Turkish, "Saniyede Zehir Hasarı" },
        };

        private static readonly Dictionary<string, string> BurnDurationDict = new Dictionary<string, string>
        {
            { Russian, "Время Горения" },
            { English, "Burn Duration" },
            { Turkish, "Yanma Süresi" },
        };
        private static readonly Dictionary<string, string> PoisonDurationDict = new Dictionary<string, string>
        {
            { Russian, "Время отравления" },
            { English, "Poison Duration" },
            { Turkish, "Zehir Süresi" },
        };

        private static readonly Dictionary<string, string> FreezeDurationDict = new Dictionary<string, string>
        {
            { Russian, "Время Заморозки" },
            { English, "Freeze Duration" },
            { Turkish, "Donma Süresi" },
        };

        private static readonly Dictionary<string, string> SlowPercentDict = new Dictionary<string, string>
        {
            { Russian, "Процент Замедления" },
            { English, "Slow Percentage" },
            { Turkish, "Yavaşlatma Yüzdesi" },
        };

        private static readonly Dictionary<string, string> AttackRangeDict = new Dictionary<string, string>
        {
            { Russian, "Дальность Атаки" },
            { English, "Attack Range" },
            { Turkish, "Saldırı Menzili" },
        };

        private static readonly Dictionary<string, string> FlightDistanceDict = new Dictionary<string, string>
        {
            { Russian, "Дальность Полёта" },
            { English, "Flight Distance" },
            { Turkish, "Uçuş Mesafesi" },
        };

        private static readonly Dictionary<string, string> CooldownDict = new Dictionary<string, string>
        {
            { Russian, "Перезарядка" },
            { English, "Cooldown" },
            { Turkish, "Bekleme Süresi" },
        };

        private static readonly Dictionary<string, string> HitCountDict = new Dictionary<string, string>
        {
            { Russian, "Количество Ударов" },
            { English, "Hit Count" },
            { Turkish, "Vuruş Sayısı" },
        };

        private static readonly Dictionary<string, string> BouncesCountDict = new Dictionary<string, string>
        {
            { Russian, "Количество Отскоков" },
            { English, "Bounces Count" },
            { Turkish, "Zıplama Sayısı" },
        };

        private static readonly Dictionary<string, string> CooldownPerHitDict = new Dictionary<string, string>
        {
            { Russian, "Перезарядка За Удар" },
            { English, "Cooldown Per Hit" },
            { Turkish, "Vuruş Başına Bekleme" },
        };

        private static readonly Dictionary<string, string> BounceRangeDict = new Dictionary<string, string>
        {
            { Russian, "Радиус Отскока" },
            { English, "Bounce Range" },
            { Turkish, "Zıplama Menzili" },
        };

        private static readonly Dictionary<string, string> RadiusDict = new Dictionary<string, string>
        {
            { Russian, "Радиус" },
            { English, "Radius" },
            { Turkish, "Yarıçap" },
        };

        private static readonly Dictionary<string, string> RotationSpeedDict = new Dictionary<string, string>
        {
            { Russian, "Скорость Вращения" },
            { English, "Rotation Speed" },
            { Turkish, "Dönüş Hızı" },
        };

        private static readonly Dictionary<string, string> IncreaseValueDict = new Dictionary<string, string>
        {
            { Russian, "Значение Увеличения" },
            { English, "Increase Value" },
            { Turkish, "Artış Değeri" },
        };

        private static readonly Dictionary<string, string> CountDict = new Dictionary<string, string>
        {
            { Russian, "Количество" },
            { English, "Count" },
            { Turkish, "Sayı" },
        };

        private static readonly Dictionary<string, string> MultiplierDict = new Dictionary<string, string>
        {
            { Russian, "Множитель К" },
            { English, "Multiplier To" },
            { Turkish, "Çarpan:" },
        };

        private static readonly Dictionary<string, string> MaxLevelDict = new Dictionary<string, string>
        {
            { Russian, "Макс. Уровень" },
            { English, "Max Level" },
            { Turkish, "Maks Seviye" },
        };

        private static readonly Dictionary<string, string> ShopDict = new Dictionary<string, string>
        {
            { Russian, "Магазин" },
            { English, "Shop" },
            { Turkish, "Mağaza" },
        };

        private static readonly Dictionary<string, string> LVLDict = new Dictionary<string, string>
        {
            { Russian, "Ур" },
            { English, "LVL" },
            { Turkish, "Sev" },
        };

        private static readonly Dictionary<string, string> BallReloadDict = new Dictionary<string, string>
        {
            { Russian, "Перезарядка шара" },
            { English, "Ball reload" },
            { Turkish, "Topu yeniden yükle" },
        };

        private static readonly Dictionary<string, string> YourBestScoreDict = new Dictionary<string, string>
        {
            { Russian, "ВАШ ЛУЧШИЙ СЧЕТ" },
            { English, "YOUR BEST SCORE" },
            { Turkish, "EN İYİ SKORUN" },
        };

        private static readonly Dictionary<string, string> NoBestScoreDict = new Dictionary<string, string>
        {
            { Russian, "НЕТ СЧЕТА" },
            { English, "NO SCORE" },
            { Turkish, "PUAN YOK" },
        };

        private static readonly Dictionary<string, string> MaxMoveSpeedMultiplyerDict = new Dictionary<string, string>
        {
            { Russian, "Предельная Скорость" },
            { English, "Maximum Speed" },
            { Turkish, "Marjinal Hız" },
        };

        public static string ExplosionDamage => GetText(ExplosionDamageDict);
        public static string Buy => GetText(BuyDict);
        public static string PoisonDPS => GetText(PoisonDPSDict);
        public static string ArtefactSlots => GetText(ArtefactSlotsDict);
        public static string BallSlots => GetText(BallSlotsDict);
        public static string Purchased => GetText(PurchasedDict);
        public static string Hour => GetText(HourDict);
        public static string AllSlotsOpen => GetText(AllSlotsOpenDict);
        public static string Minute => GetText(MinuteDict);
        public static string UpdateIn => GetText(UpdateInDict);
        public static string DamagePerLoot => GetText(DamagePerLootDict);
        public static string LootBonus => GetText(LootBonusDict);
        public static string StackDelay => GetText(StackDelayDict);
        public static string MaxStacks => GetText(MaxStacksDict);
        public static string AttackSpeed => GetText(AttackSpeedDict);
        public static string Timeout => GetText(TimeoutDict);
        public static string BallReload => GetText(BallReloadDict);
        public static string BreakChance => GetText(BreakChanceDict);
        public static string Redirections => GetText(RedirectionsDict);
        public static string SlideDuration => GetText(SlideDurationDict);
        public static string Speed => GetText(SpeedDict);
        public static string HitsToProc => GetText(HitsToProcDict);
        public static string SpeedPerKill => GetText(SpeedPerKillDict);
        public static string SplitBalls => GetText(SplitBallsDict);
        public static string SplitHits => GetText(SplitHitsDict);
        public static string Miss => GetText(MissDict);
        public static string Cards => GetText(CardsDict);
        public static string Cost => GetText(CostDict);
        public static string Gold => GetText(GoldDict);
        public static string Merge => GetText(MergeDict);
        public static string ArmorReduction => GetText(ArmorReductionDict);
        public static string EarthquakeDamage => GetText(EarthquakeDamageDict);
        public static string LightningDamage => GetText(LightningDamageDict);
        public static string LevelUP => GetText(LevelUPDict);
        public static string Vampirism => GetText(VampirismDict);
        public static string New => GetText(NewDict);
        public static string MaxMoveSpeedMultiplyer => GetText(MaxMoveSpeedMultiplyerDict);
        public static string StartBallMoveSpeed => GetText(StartBallMoveSpeedDict);
        public static string AddMoveSpeedPerHit => GetText(AddMoveSpeedPerHitDict);
        public static string YourBestScore => GetText(YourBestScoreDict);
        public static string Unlock => GetText(UnlockDict);
        public static string Upgrade => GetText(UpgradeDict);
        public static string BurnDuration => GetText(BurnDurationDict);
        public static string Duration => GetText(DurationDict);
        public static string FreezeDuration => GetText(FreezeDurationDict);
        public static string BurnDPS => GetText(BurnDPSDict);
        public static string PoisonDuration => GetText(PoisonDurationDict);
        public static string SlowPercent => GetText(SlowPercentDict);
        public static string EXP => GetText(EXPDict);
        public static string NoBestScore => GetText(NoBestScoreDict);
        public static string Damage => GetText(DamageDict);
        public static string LaserDamage => GetText(LaserDamageDict);
        public static string DamageMultiply => GetText(DamageMultiplyDict);
        public static string Locked => GetText(LockedDict);

        public static string AttackDelay => GetText(AttackDelayDict);

        public static string AttackRange => GetText(AttackRangeDict);

        public static string FlightDistance => GetText(FlightDistanceDict);

        public static string Cooldown => GetText(CooldownDict);

        public static string HitCount => GetText(HitCountDict);

        public static string BouncesCount => GetText(BouncesCountDict);

        public static string CooldownPerHit => GetText(CooldownPerHitDict);

        public static string BounceRange => GetText(BounceRangeDict);

        public static string Radius => GetText(RadiusDict);

        public static string RotationSpeed => GetText(RotationSpeedDict);

        public static string IncreaseValue => GetText(IncreaseValueDict);

        public static string Count => GetText(CountDict);

        public static string Multiplier => GetText(MultiplierDict);

        public static string Shop => GetText(ShopDict);

        public static string LVL => GetText(LVLDict);

        public static string MaxLevel => GetText(MaxLevelDict);

        private static string CurrentLanguage => YG2.lang;

        public static string GetEntityTypeText (EntityType type) => GetLocalizedText(type, EntityTypeDict);

        public static string GetWindowTypeText (WindowType type) => GetLocalizedText(type, WindowTypeDict);

        public static string GetStatTypeText (StatType type) => GetLocalizedText(type, StatTypeDict);

        public static string GetRarityText (Rarity type) => GetLocalizedText(type, RarityDict);

        private static string GetLocalizedText<T> (T key, Dictionary<T, Dictionary<string, string>> dict)
        {
            if (dict.TryGetValue(key, out var translations))
            {
                if (string.IsNullOrEmpty(CurrentLanguage) == false && translations.TryGetValue(CurrentLanguage, out var localized))
                {
                    return localized;
                }

                if (translations.TryGetValue(English, out var en))
                {
                    return en;
                }
            }

            return key.ToString();
        }

        private static string GetText (Dictionary<string, string> dict)
        {
            if (dict.TryGetValue(CurrentLanguage, out string value))
            {
                return value;
            }

            return dict[English];
        }
    }
}