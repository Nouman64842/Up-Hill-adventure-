using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// Shows either the Mission Complete or the Game Over panel with the statistics of the last run.
public class ResultScreenController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject winPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("Mission Complete")]
    [SerializeField] private TMP_Text winMissionText;
    [SerializeField] private TMP_Text winStatsText;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite fullStar;
    [SerializeField] private Sprite emptyStar;
    [SerializeField] private GameObject nextMissionButton;
    [SerializeField] private GameObject allCompleteText;

    [Header("Game Over")]
    [SerializeField] private TMP_Text failReasonText;
    [SerializeField] private TMP_Text failStatsText;

    private void Start()
    {
        Time.timeScale = 1f;
        winPanel.SetActive(GameSession.Won);
        gameOverPanel.SetActive(!GameSession.Won);

        string stats = $"{GameSession.Score}\n" +
                       $"{GameSession.Coins} / {GameSession.TotalCoins}\n" +
                       $"{GameSession.Distance:0} / {GameSession.TrackLength:0} m\n" +
                       $"{GameSession.TimeTaken:0.0} s";

        if (GameSession.Won) ShowWin(stats);
        else ShowGameOver(stats);
    }

    private void ShowWin(string stats)
    {
        winMissionText.text = GameSession.MissionName;
        winStatsText.text = stats;
        for (int i = 0; i < stars.Length; i++)
            stars[i].sprite = i < GameSession.Stars ? fullStar : emptyStar;

        bool isLastMission = GameSession.MissionIndex >= GameSession.MissionCount - 1;
        nextMissionButton.SetActive(!isLastMission);
        allCompleteText.SetActive(isLastMission);
    }

    private void ShowGameOver(string stats)
    {
        failReasonText.text = GameSession.FailReason;
        failStatsText.text = stats;
        AudioManager.Play(AudioManager.Sound.Lose);
    }

    public void Retry() => SceneManager.LoadScene(GameSession.GameplayScene);
    public void BackToMenu() => SceneManager.LoadScene(GameSession.MenuScene);

    public void NextMission()
    {
        GameSession.MissionIndex = Mathf.Min(GameSession.MissionIndex + 1, GameSession.MissionCount - 1);
        SceneManager.LoadScene(GameSession.GameplayScene);
    }
}
