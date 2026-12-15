using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// Shows coins, score, fuel, distance, warnings and the pause menu during gameplay.
public class HUDController : MonoBehaviour
{
    [Header("Counters")]
    [SerializeField] private TMP_Text coinText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text distanceText;
    [SerializeField] private Slider progressBar;

    [Header("Fuel")]
    [SerializeField] private FuelSystem fuelSystem;
    [SerializeField] private Slider fuelBar;
    [SerializeField] private Image fuelFill;
    [SerializeField] private TMP_Text fuelText;
    [SerializeField] private Gradient fuelColors;
    [SerializeField, Range(0f, 1f)] private float lowFuelLevel = 0.25f;

    [Header("Messages")]
    [SerializeField] private CrashDetector crashDetector;
    [SerializeField] private GameObject warningBox;
    [SerializeField] private TMP_Text warningText;
    [SerializeField] private GameObject missionBanner;
    [SerializeField] private TMP_Text missionTitle;
    [SerializeField] private TMP_Text missionObjective;
    [SerializeField] private float bannerTime = 4f;

    [Header("Pause")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private InputActionReference pauseAction;

    private GameManager game;

    private void Start()
    {
        game = GameManager.Instance;
        missionTitle.text = game.Mission.missionName;
        missionObjective.text = game.Mission.objective;
        missionBanner.SetActive(true);
        Invoke(nameof(HideBanner), bannerTime);
    }

    private void OnEnable() => pauseAction.action.Enable();
    private void OnDisable() => pauseAction.action.Disable();
    private void HideBanner() => missionBanner.SetActive(false);

    private void Update()
    {
        if (pauseAction.action.WasPressedThisFrame()) game.TogglePause();
        pausePanel.SetActive(game.State == GameManager.GameState.Paused);

        coinText.text = $"{game.Coins}/{game.TotalCoins}";
        scoreText.text = $"SCORE {game.Score}";
        distanceText.text = $"{game.Distance:0} m / {game.TrackLength:0} m";
        progressBar.value = game.Distance / game.TrackLength;

        fuelBar.value = fuelSystem.FuelPercent;
        fuelFill.color = fuelColors.Evaluate(fuelSystem.FuelPercent);
        fuelText.text = $"{Mathf.CeilToInt(fuelSystem.FuelPercent * 100f)}%";

        string warning = GetWarning();
        warningBox.SetActive(warning != "");
        warningText.text = warning;
    }

    private string GetWarning()
    {
        bool finished = game.State == GameManager.GameState.Finished;
        if (finished && GameSession.Won) return "FINISH!";
        if (!fuelSystem.HasFuel) return "OUT OF FUEL!";
        if (finished) return "CRASH!";
        if (crashDetector.IsFlipped) return "BALANCE THE JEEP!";
        return fuelSystem.FuelPercent < lowFuelLevel ? "LOW FUEL!" : "";
    }
}
