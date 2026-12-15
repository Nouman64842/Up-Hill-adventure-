using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// Fills one card of the mission selection with the data of its MissionConfig.
public class MissionCard : MonoBehaviour
{
    [SerializeField] private MissionConfig mission;
    [SerializeField] private int missionIndex;

    [Header("Card parts")]
    [SerializeField] private Image picture;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text difficultyText;
    [SerializeField] private TMP_Text objectiveText;
    [SerializeField] private TMP_Text bestScoreText;
    [SerializeField] private Image[] stars;
    [SerializeField] private Sprite fullStar;
    [SerializeField] private Sprite emptyStar;

    private void OnEnable()
    {
        picture.sprite = mission.cardPicture;
        nameText.text = mission.missionName;
        difficultyText.text = mission.difficulty;
        objectiveText.text = mission.objective;
        bestScoreText.text = $"BEST SCORE {GameSession.GetBestScore(missionIndex)}";
        for (int i = 0; i < stars.Length; i++)
            stars[i].sprite = i < GameSession.GetBestStars(missionIndex) ? fullStar : emptyStar;
    }
}
