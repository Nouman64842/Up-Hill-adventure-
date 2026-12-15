using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

/// Play Mode tests. They drive the real scenes with simulated keys and button clicks.
/// Open them with Window > General > Test Runner > PlayMode.
public class GameplayTests
{
    private Keyboard keyboard;
    private int[] savedStars, savedScores;

    [OneTimeSetUp]
    public void PrepareInput()
    {
        // Input must also work while the editor window has no focus.
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        keyboard = InputSystem.AddDevice<Keyboard>("TestKeyboard");
        savedStars = Enumerable.Range(0, 3).Select(GameSession.GetBestStars).ToArray();
        savedScores = Enumerable.Range(0, 3).Select(GameSession.GetBestScore).ToArray();
    }

    [OneTimeTearDown]
    public void RestoreBestResults()
    {
        InputSystem.RemoveDevice(keyboard);
        for (int i = 0; i < 3; i++)
        {
            PlayerPrefs.SetInt("BestStars" + i, savedStars[i]);
            PlayerPrefs.SetInt("BestScore" + i, savedScores[i]);
        }
        PlayerPrefs.Save();
        Time.timeScale = 1f;
    }

    private void Press(params Key[] keys) => InputSystem.QueueStateEvent(keyboard, new KeyboardState(keys));

    private static void Click(string buttonName)
    {
        Button button = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b => b.name == buttonName);
        ExecuteEvents.Execute(button.gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
    }

    private IEnumerator LoadMission(int mission)
    {
        Press();
        GameSession.MissionIndex = mission;
        SceneManager.LoadScene(GameSession.GameplayScene);
        yield return null;
        yield return null;
    }

    private static IEnumerator WaitForScene(string scene, float seconds = 15f)
    {
        float limit = Time.realtimeSinceStartup + seconds;
        while (SceneManager.GetActiveScene().name != scene && Time.realtimeSinceStartup < limit) yield return null;
        Assert.AreEqual(scene, SceneManager.GetActiveScene().name);
        yield return null;
    }

    /// Saves a 1920x1080 picture of the game view (world and UI) into Docs/Screenshots.
    private static IEnumerator Screenshot(string fileName)
    {
        Camera camera = Camera.main;
        RenderTexture target = new RenderTexture(1920, 1080, 24);
        camera.targetTexture = target;
        yield return null;
        yield return null;
        Canvas.ForceUpdateCanvases();
        camera.Render();
        RenderTexture.active = target;
        Texture2D picture = new Texture2D(1920, 1080, TextureFormat.RGB24, false);
        picture.ReadPixels(new Rect(0, 0, 1920, 1080), 0, 0);
        RenderTexture.active = null;
        camera.targetTexture = null;
        string folder = Path.Combine(Application.dataPath, "../Docs/Screenshots");
        Directory.CreateDirectory(folder);
        File.WriteAllBytes(Path.Combine(folder, fileName + ".png"), picture.EncodeToPNG());
        Object.Destroy(picture);
        target.Release();
    }

    /// Plays like a careful person: gas on the ground, level the jeep in the air.
    private IEnumerator DriveToFinish(int mission, string[] pictures, float[] pictureDistances)
    {
        yield return LoadMission(mission);
        GameManager game = GameManager.Instance;
        VehicleController jeep = Object.FindFirstObjectByType<VehicleController>();
        FuelSystem fuel = jeep.GetComponent<FuelSystem>();
        Rigidbody2D body = jeep.GetComponent<Rigidbody2D>();
        float clock = 0f, lowestFuel = 1f, topSpeed = 0f, airTime = 0f;
        int nextPicture = 0;

        while (game.State == GameManager.GameState.Playing && clock < 150f)
        {
            Time.timeScale = 2f;
            float x = body.position.x;
            float lookAhead = jeep.IsGrounded ? 1.5f : Mathf.Max(2f, body.linearVelocity.x * 0.6f);
            float slope = Mathf.Atan2(game.Track.GetHeight(x + lookAhead + 0.8f) - game.Track.GetHeight(x + lookAhead - 0.8f), 1.6f) * Mathf.Rad2Deg;
            float noseUp = Mathf.DeltaAngle(slope, body.rotation) + body.angularVelocity * 0.25f;

            if (jeep.IsGrounded) Press(noseUp > 38f || jeep.Speed > 13f ? System.Array.Empty<Key>() : new[] { Key.RightArrow });
            else if (noseUp > 10f) Press(Key.A);
            else if (noseUp < -10f) Press(Key.D);
            else Press();

            lowestFuel = Mathf.Min(lowestFuel, fuel.FuelPercent);
            topSpeed = Mathf.Max(topSpeed, jeep.Speed);
            if (!jeep.IsGrounded) airTime += Time.deltaTime;
            clock += Time.deltaTime;

            if (nextPicture < pictures.Length && game.Distance > pictureDistances[nextPicture])
                yield return Screenshot(pictures[nextPicture++]);
            yield return null;
        }
        Press();
        Debug.Log($"TEST mission {mission + 1}: won={GameSession.Won} reason='{GameSession.FailReason}' time={clock:0.0}s distance={game.Distance:0}/{game.TrackLength:0} " +
                  $"coins={game.Coins}/{game.TotalCoins} score={game.Score} lowestFuel={lowestFuel:P0} topSpeed={topSpeed:0.0} airTime={airTime:0.0}s");
        Assert.IsTrue(game.State == GameManager.GameState.Finished && GameSession.Won, "Mission not completed: " + GameSession.FailReason);
        Assert.Greater(game.Coins, 0);
        Assert.Less(lowestFuel, 1f);
        Time.timeScale = 1f;
        yield return WaitForScene(GameSession.ResultScene);
        Assert.IsNotNull(GameObject.Find("MissionCompletePanel"));
        yield return new WaitForSeconds(1.6f);
    }

    [UnityTest, Timeout(400000)]
    public IEnumerator Mission1_CanBeCompleted()
    {
        yield return DriveToFinish(0, new[] { "04_Mission1_Start", "05_Mission1_HillTraining" }, new[] { 6f, 120f });
        yield return Screenshot("11_MissionComplete");
        Click("NEXTButton");
        yield return WaitForScene(GameSession.GameplayScene);
        Assert.AreEqual(1, GameSession.MissionIndex);
    }

    [UnityTest, Timeout(400000)]
    public IEnumerator Mission2_CanBeCompleted() => DriveToFinish(1, new[] { "06_Mission2_FuelChallenge", "07_Mission2_FuelCan" }, new[] { 34f, 160f });

    [UnityTest, Timeout(400000)]
    public IEnumerator Mission3_CanBeCompleted()
    {
        yield return DriveToFinish(2, new[] { "08_Mission3_MountainAdventure", "09_Mission3_Jump", "09b_Mission3_Peak" }, new[] { 47f, 76f, 290f });
        yield return Screenshot("11b_AllMissionsComplete");
    }

    [UnityTest, Timeout(120000)]
    public IEnumerator FuelChallenge_FailsWithoutFuelCans()
    {
        yield return LoadMission(1);
        foreach (Collectible item in Object.FindObjectsByType<Collectible>(FindObjectsSortMode.None))
            if (item.Type == Collectible.ItemType.Fuel) Object.Destroy(item.gameObject);
        // Press both pedals in turns on the flat start so the jeep stays safe while the fuel burns.
        float clock = 0f;
        while (GameManager.Instance.State == GameManager.GameState.Playing && clock < 60f)
        {
            Time.timeScale = 3f;
            Press(Mathf.Repeat(clock, 1f) < 0.4f ? Key.RightArrow : Key.LeftArrow);
            clock += Time.deltaTime;
            yield return null;
        }
        Press();
        Time.timeScale = 1f;
        Assert.AreEqual("You ran out of fuel!", GameSession.FailReason);
        yield return WaitForScene(GameSession.ResultScene);
        Assert.IsNotNull(GameObject.Find("GameOverPanel"));
        yield return Screenshot("12_GameOver");
        Click("RETRYButton");
        yield return WaitForScene(GameSession.GameplayScene);
        Assert.AreEqual(1f, Object.FindFirstObjectByType<FuelSystem>().FuelPercent, 0.05f);
    }

    [UnityTest, Timeout(60000)]
    public IEnumerator LandingOnTheRoof_IsGameOver()
    {
        yield return LoadMission(0);
        Transform jeep = Object.FindFirstObjectByType<VehicleController>().transform;
        jeep.position += Vector3.up * 2f;
        jeep.rotation = Quaternion.Euler(0, 0, 180);
        yield return new WaitForSeconds(3f);
        Assert.AreEqual(GameManager.GameState.Finished, GameManager.Instance.State);
        Assert.IsFalse(GameSession.Won);
        Assert.AreEqual("The driver hit the ground!", GameSession.FailReason);
    }

    [UnityTest, Timeout(60000)]
    public IEnumerator OnScreenPedals_DriveAndReverse()
    {
        yield return LoadMission(0);
        Rigidbody2D body = Object.FindFirstObjectByType<VehicleController>().GetComponent<Rigidbody2D>();
        GameObject gas = GameObject.Find("RightGasPedal"), brake = GameObject.Find("LeftBrakePedal");
        PointerEventData pointer = new PointerEventData(EventSystem.current);
        yield return new WaitForSeconds(0.5f);
        ExecuteEvents.Execute(gas, pointer, ExecuteEvents.pointerDownHandler);
        yield return new WaitForSeconds(1.2f);
        Assert.Greater(body.linearVelocity.x, 2f, "RIGHT pedal must accelerate");
        float angle = Object.FindFirstObjectByType<VehicleController>().transform.Find("RearWheel").eulerAngles.z;
        yield return new WaitForFixedUpdate();
        yield return null;
        Assert.AreNotEqual(angle, Object.FindFirstObjectByType<VehicleController>().transform.Find("RearWheel").eulerAngles.z, "Wheels must rotate");
        ExecuteEvents.Execute(gas, pointer, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(brake, pointer, ExecuteEvents.pointerDownHandler);
        yield return new WaitForSeconds(2.5f);
        Assert.Less(body.linearVelocity.x, 0f, "LEFT pedal must brake and reverse");
        ExecuteEvents.Execute(brake, pointer, ExecuteEvents.pointerUpHandler);
    }

    [UnityTest, Timeout(60000)]
    public IEnumerator Obstacle_CostsScore()
    {
        yield return LoadMission(0);
        GameManager.Instance.CollectCoin();
        Rigidbody2D body = Object.FindFirstObjectByType<VehicleController>().GetComponent<Rigidbody2D>();
        Obstacle rock = Object.FindObjectsByType<Obstacle>(FindObjectsSortMode.None).Where(o => o.name == "Rock").OrderBy(o => o.transform.position.x).First();
        body.transform.position = new Vector3(rock.transform.position.x - 4f, GameManager.Instance.Track.GetHeight(rock.transform.position.x - 4f) + 1.4f);
        yield return new WaitForFixedUpdate();
        Press(Key.D);
        yield return new WaitForSeconds(2f);
        Press();
        MissionConfig mission = GameManager.Instance.Mission;
        Assert.AreEqual(GameManager.Instance.Coins * mission.coinValue - mission.obstaclePenalty, GameManager.Instance.Score);
    }

    [UnityTest, Timeout(60000)]
    public IEnumerator Pause_StopsAndResumesTheGame()
    {
        yield return LoadMission(0);
        Press(Key.Escape);
        yield return null;
        yield return null;
        Press();
        Assert.AreEqual(GameManager.GameState.Paused, GameManager.Instance.State);
        Assert.AreEqual(0f, Time.timeScale);
        yield return Screenshot("10_PauseMenu");
        Click("RESUMEButton");
        Assert.AreEqual(GameManager.GameState.Playing, GameManager.Instance.State);
        Assert.AreEqual(1f, Time.timeScale);
        Click("PauseButton");
        yield return null;
        Click("MAINMENUButton");
        yield return WaitForScene(GameSession.MenuScene);
    }

    [UnityTest, Timeout(60000)]
    public IEnumerator Menu_ButtonsOpenEveryScreen()
    {
        SceneManager.LoadScene(GameSession.MenuScene);
        yield return WaitForScene(GameSession.MenuScene);
        yield return Screenshot("01_MainMenu");
        Click("HOWTOPLAYButton");
        yield return null;
        Assert.IsNotNull(GameObject.Find("HowToPlayPanel"));
        yield return Screenshot("03_HowToPlay");
        Click("MISSIONSButton");
        yield return null;
        Assert.AreEqual(3, Object.FindObjectsByType<MissionCard>(FindObjectsSortMode.None).Length);
        yield return Screenshot("02_MissionSelect");
        GameObject card = GameObject.Find("MissionCard3");
        ExecuteEvents.Execute(card.GetComponentInChildren<Button>().gameObject, new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
        yield return WaitForScene(GameSession.GameplayScene);
        Assert.AreEqual("Mountain Adventure", GameManager.Instance.Mission.missionName);
    }

    /// Moves a simulated mouse onto the button and clicks, exactly like a player does.
    private static IEnumerator MouseClick(Mouse mouse, string buttonName)
    {
        Button button = Object.FindObjectsByType<Button>(FindObjectsSortMode.None).First(b => b.name == buttonName);
        Vector2 position = Camera.main.WorldToScreenPoint(button.transform.position);
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position }.WithButton(MouseButton.Left));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(mouse, new MouseState { position = position });
        yield return null;
        yield return null;
    }

    [UnityTest, Timeout(90000)]
    public IEnumerator MouseClicks_WorkInEveryScene()
    {
        Mouse mouse = InputSystem.AddDevice<Mouse>("TestMouse");
        SceneManager.LoadScene(GameSession.MenuScene);
        yield return WaitForScene(GameSession.MenuScene);
        GameSession.MissionIndex = 0;
        yield return MouseClick(mouse, "PLAYButton");
        yield return WaitForScene(GameSession.GameplayScene);
        GameSession.MissionIndex = 0;
        GameManager.Instance.CompleteMission();
        yield return WaitForScene(GameSession.ResultScene);
        yield return new WaitForSeconds(2f);
        yield return MouseClick(mouse, "NEXTButton");
        yield return WaitForScene(GameSession.GameplayScene);
        GameManager.Instance.FailMission("Test");
        yield return WaitForScene(GameSession.ResultScene);
        yield return MouseClick(mouse, "MAINMENUButton");
        yield return WaitForScene(GameSession.MenuScene);
        InputSystem.RemoveDevice(mouse);
    }
}
