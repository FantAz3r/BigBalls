using BigBalls.Configs;
using BigBalls.Infrastructure;
using TMPro;
using UnityEngine;

namespace BigBalls.UI
{
    public class WinLevelMenu : ResultLevelMenu
    {
        [SerializeField] private TMP_Text _compliteText;
        [SerializeField] private TMP_Text _levelStats;
        [SerializeField] private LevelButton _nextLevelButton;

        public void LevelComplite (LevelConfig level, int compliteWaves)
        {
            ApplyResult(level, compliteWaves, _nextLevelButton);
        }

        protected override void OnResultApplied (LevelID level, int compliteWaves, LevelButton levelButton)
        {
            base.OnResultApplied(level, compliteWaves, levelButton);

            bool autostart = level != LevelID.Level0;
            levelButton.Set(level + 1, autostart);
        }
    }
}