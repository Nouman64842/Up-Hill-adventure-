using UnityEngine;
using UnityEngine.SceneManagement;

/// Runs the Gameplay scene: loads the mission, counts score and decides win or lose.
public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Paused, Finished }

    public static GameManager Instance { get; private set; }

    [Header("Missions (Hill Training, Fuel Challenge, Mountain Adventure)")]
    [SerializeField] private MissionConfig[] missions;

    [Header("Scene references")]
    [SerializeField] private VehicleController jeep;
    [SerializeField] private FuelSystem fuelSystem;
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private SpriteRenderer skyRenderer;
    [SerializeField] private ParallaxLayer farLayer;
    [SerializeField] private ParallaxLayer nearLayer;

    [Header("Rules")]
    [Tooltip("Seconds between the end of the run and the result scene.")]
    [SerializeField] private float resultDelay = 1.8f;

    public GameState State { get; private set; }
    public MissionConfig Mission { get; private set; }
    public TerrainTrack Track { get; private set; }
    public int Score { get; private set; }
    public int Coins { get; private set; }
    public int TotalCoins { get; private set; }
    public float Distance { get; private set; }
    public float TrackLength { get; private set; }

    private float startX;
    private float elapsedTime;

    private void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
        LoadMission();
    }

    private void LoadMission()
    {
        Mission = missions[GameSession.MissionIndex];
        GameSession.MissionName = Mission.missionName;

        Track = Instantiate(Mission.trackPrefab);
        jeep.transform.position = Track.StartPosition;
        startX = Track.StartPosition.x;
        TrackLength = Track.FinishPosition.x - startX;

        foreach (Collectible item in Track.GetComponentsInChildren<Collectible>())
            if (item.Type == Collectible.ItemType.Coin) TotalCoins++;

        fuelSystem.Setup(Mission.fuelCapacity, Mission.fuelUsePerSecond);
        skyRenderer.sprite = Mission.skySprite;
        farLayer.SetSprite(Mission.farSprite);
        nearLayer.SetSprite(Mission.nearSprite);
        cameraFollow.SnapToTarget();
    }

    private void Update()
    {
        if (State != GameState.Playing) return;
        elapsedTime += Time.deltaTime;
        Distance = Mathf.Clamp(Mathf.Max(Distance, jeep.transform.position.x - startX), 0f, TrackLength);
    }

    public void CollectCoin()
    {
        Coins++;
        Score += Mission.coinValue;
    }

    public void CollectFuel() => fuelSystem.Refill(Mission.fuelPerCan);

    public void HitObstacle()
    {
        Score = Mathf.Max(0, Score - Mission.obstaclePenalty);
        cameraFollow.Shake(0.2f);
    }

    public void CompleteMission()
    {
        if (State != GameState.Playing) return;
        Distance = TrackLength;
        GameSession.Stars = GameSession.CalculateStars(Coins, TotalCoins);
        EndRun(true, "");
        GameSession.SaveBestResult();
    }

    public void FailMission(string reason)
    {
        if (State != GameState.Playing) return;
        GameSession.Stars = 0;
        EndRun(false, reason);
    }

    private void EndRun(bool won, string reason)
    {
        State = GameState.Finished;
        jeep.StopDriving();
        GameSession.Won = won;
        GameSession.FailReason = reason;
        GameSession.Score = Score;
        GameSession.Coins = Coins;
        GameSession.TotalCoins = TotalCoins;
        GameSession.Distance = Distance;
        GameSession.TrackLength = TrackLength;
        GameSession.TimeTaken = elapsedTime;

        AudioManager.Play(won ? AudioManager.Sound.Win : AudioManager.Sound.Crash);
        if (!won) cameraFollow.Shake(0.5f);
        Invoke(nameof(OpenResultScene), resultDelay);
    }

    private void OpenResultScene() => SceneManager.LoadScene(GameSession.ResultScene);

    // ---- Pause menu ----
    public void TogglePause()
    {
        if (State == GameState.Playing) SetPaused(true);
        else if (State == GameState.Paused) SetPaused(false);
    }

    private void SetPaused(bool paused)
    {
        State = paused ? GameState.Paused : GameState.Playing;
        Time.timeScale = paused ? 0f : 1f;   // physics, animations and fuel all stop at 0
    }

    public void Retry() => LoadScene(GameSession.GameplayScene);
    public void BackToMenu() => LoadScene(GameSession.MenuScene);

    private void LoadScene(string sceneName)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }
}
