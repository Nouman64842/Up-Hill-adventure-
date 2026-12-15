using UnityEngine;
using UnityEngine.SceneManagement;

/// Switches between the menu, mission selection and How to Play panels.
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject missionsPanel;
    [SerializeField] private GameObject howToPlayPanel;

    private void Start()
    {
        Time.timeScale = 1f;
        ShowMain();
    }

    public void ShowMain() => ShowPanel(mainPanel);
    public void ShowMissions() => ShowPanel(missionsPanel);
    public void ShowHowToPlay() => ShowPanel(howToPlayPanel);

    private void ShowPanel(GameObject panel)
    {
        mainPanel.SetActive(panel == mainPanel);
        missionsPanel.SetActive(panel == missionsPanel);
        howToPlayPanel.SetActive(panel == howToPlayPanel);
    }

    /// Play button: continues with the first mission that is not completed yet.
    public void PlayNextMission()
    {
        int mission = 0;
        while (mission < GameSession.MissionCount - 1 && GameSession.GetBestStars(mission) > 0) mission++;
        PlayMission(mission);
    }

    public void PlayMission(int missionIndex)
    {
        GameSession.MissionIndex = missionIndex;
        SceneManager.LoadScene(GameSession.GameplayScene);
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
