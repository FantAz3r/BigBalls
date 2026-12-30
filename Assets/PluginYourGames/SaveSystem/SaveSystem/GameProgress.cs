using System;
using System.Collections.Generic;

namespace BigBalls.Saves
{
    [Serializable]

    public class GameProgress
    {
        public float Coins;
        public int Score;
        public int Level;

        public List<WeaponSaveData> Weapons = new();
        public List<ArmorSaveData> Armors = new();
        public List<HelmetSaveData> Helmets = new();

        public List<BallSaveData> Balls = new();
        public List<ArtefactSaveData> Artefacts = new();
        public List<SoundSaveData> Sounds = new();

        public List<LevelSaveData> Levels = new();
        public ShopSaveData Shop = new();
        public long NextRefreshUtcTicks;
        public List<BoosterSaveEntry> ActiveBoosters = new();

        public bool X2Unlocked;
        public bool X3Unlocked;
        public string Language = "auto";
        public bool ShowDamageNumbers = true;
        public bool ShowFPS = false;
        public bool AutoAttack = false;

        public bool InventoryTutotialComplite;
        public bool BallTreeTutotialComplite;
        public MenuTutorialStage MenuTutorialStage = MenuTutorialStage.None;
        public bool ShopOpened;
        public bool LevelSelectOpened;
        public bool EquipmentOpened;
        public bool TrainingLevelComplite = false;
        public bool FirstLevelStarted = false;

        public void ClearProgress ()
        {
            Coins = 0;
            Score = 0;
            Weapons.Clear();
            Armors.Clear();
            Helmets.Clear();
            Balls.Clear();
            Artefacts.Clear();
            Levels.Clear();
            Shop = new();
            X2Unlocked = false;
            X3Unlocked = false;
        }

        public void ResetSettings ()
        {
            Language = "auto";
            ShowDamageNumbers = true;
            ShowFPS = false;
            AutoAttack = true;
        }

        public void ResetAll ()
        {
            Coins = 0;
            Score = 0;
            Level = 0;

            Weapons.Clear();
            Armors.Clear();
            Helmets.Clear();
            Balls.Clear();
            Artefacts.Clear();
            Sounds.Clear();
            Levels.Clear();
            ActiveBoosters.Clear();

            Shop = new ShopSaveData();
            NextRefreshUtcTicks = 0;

            X2Unlocked = false;
            X3Unlocked = false;

            Language = "auto";
            ShowDamageNumbers = true;
            ShowFPS = false;
            AutoAttack = false; 

            InventoryTutotialComplite = false;
            BallTreeTutotialComplite = false;
            MenuTutorialStage = MenuTutorialStage.None;
            ShopOpened = false;
            LevelSelectOpened = false;
            EquipmentOpened = false;
            TrainingLevelComplite = false;
            FirstLevelStarted = false;
        }
    }
}