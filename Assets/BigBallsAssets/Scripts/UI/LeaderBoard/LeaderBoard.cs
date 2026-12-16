using System.Collections.Generic;
using UnityEngine;
using YG;

public class LeaderBoard : PopupWindow
{
    [SerializeField] private List<LeaderboardYG> _leaderboards;

    private void OnEnable()
    {
        foreach (LeaderboardYG leaderboard in _leaderboards)
        {
            if (leaderboard != null)
            {
                leaderboard.gameObject.SetActive(false);
            }
        }
    }
}
