using UnityEngine;

/// Carries the selected mission and the last result from one scene to the next.
public static class GameSession
{
    public const string MenuScene = "MainMenu";
    public const string GameplayScene = "Gameplay";
    public const string ResultScene = "GameOverWinning";
    public const int MissionCount = 3;

    public static int MissionIndex;          // 0, 1 or 2
    public static string MissionName = "Hill Training";

    // Result of the last run
    public static bool Won;
    public static string FailReason = "";
    public static int Score;
    public static int Coins;
    public static int TotalCoins;
    public static float Distance;
    public static float TrackLength;
    public static float TimeTaken;
    public static int Stars;

    /// 1 star for finishing, 2 stars for half of the coins, 3 stars for 80% of the coins.
    public static int CalculateStars(int coins, int totalCoins)
    {
        float collected = totalCoins > 0 ? (float)coins / totalCoins : 1f;
        if (collected >= 0.8f) return 3;
        return collected >= 0.5f ? 2 : 1;
    }

    // Best results are kept on disk with PlayerPrefs.
    public static int GetBestStars(int mission) => PlayerPrefs.GetInt("BestStars" + mission, 0);
    public static int GetBestScore(int mission) => PlayerPrefs.GetInt("BestScore" + mission, 0);

    public static void SaveBestResult()
    {
        PlayerPrefs.SetInt("BestStars" + MissionIndex, Mathf.Max(Stars, GetBestStars(MissionIndex)));
        PlayerPrefs.SetInt("BestScore" + MissionIndex, Mathf.Max(Score, GetBestScore(MissionIndex)));
        PlayerPrefs.Save();
    }
}
