using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public static partial class ProjectAuthoring
{
    static readonly Color Ink = new Color32(34, 48, 79, 255), Orange = new Color32(224, 106, 10, 255), Yellow = new Color32(255, 214, 80, 255), Grey = new Color32(90, 102, 140, 255);
    static readonly Vector2 Mid = new Vector2(.5f, .5f), TL = new Vector2(0, 1), TR = new Vector2(1, 1), TC = new Vector2(.5f, 1), BL = new Vector2(0, 0), BR = new Vector2(1, 0), BC = new Vector2(.5f, 0), LC = new Vector2(0, .5f);
    const TextAlignmentOptions Center = TextAlignmentOptions.Center, Left = TextAlignmentOptions.Left;
    static TMP_FontAsset title, body; static Material outline;
    static GameObject buttonPrefab, cardPrefab, pedalPrefab;

    static RectTransform Rect(string n, Transform p, Vector2 anchor, float x, float y, float w, float h)
    { var g = new GameObject(n, typeof(RectTransform)) { layer = 5 }; var r = (RectTransform)g.transform; r.SetParent(p, false); r.anchorMin = r.anchorMax = r.pivot = anchor; r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h); return r; }
    static RectTransform Stretch(string n, Transform p) { var r = Rect(n, p, Mid, 0, 0, 0, 0); r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; return r; }
    static Image Img(string n, Transform p, string sprite, Vector2 a, float x, float y, float w, float h, Color? c = null, bool ray = false)
    { var i = Rect(n, p, a, x, y, w, h).gameObject.AddComponent<Image>(); if (sprite != null) { i.sprite = Spr(sprite); if (i.sprite.border != Vector4.zero) i.type = Image.Type.Sliced; } i.color = c ?? Color.white; i.raycastTarget = ray; return i; }
    static TextMeshProUGUI Txt(string n, Transform p, string s, Vector2 a, float x, float y, float w, float h, float size, Color c, bool isTitle = false, TextAlignmentOptions al = Center, bool outlined = false)
    {
        var t = Rect(n, p, a, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>(); t.font = isTitle ? title : body; if (outlined) t.fontSharedMaterial = outline;
        t.text = s; t.fontSize = size; t.color = c; t.alignment = al; t.raycastTarget = false; t.enableAutoSizing = true; t.fontSizeMax = size; t.fontSizeMin = size * .6f; if (isTitle) t.characterSpacing = 3; return t;
    }
    static Button Btn(Transform p, string label, string color, Vector2 a, float x, float y, float w, float h, UnityAction act, string icon = null)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(buttonPrefab, p); g.name = label.Replace(" ", "") + "Button"; var r = (RectTransform)g.transform; r.anchorMin = r.anchorMax = a; r.pivot = Mid; r.anchoredPosition = new Vector2(x, y); r.sizeDelta = new Vector2(w, h);
        g.GetComponent<Image>().sprite = Spr("UI/Button" + color); var t = g.GetComponentInChildren<TextMeshProUGUI>(); t.text = label; var ic = g.transform.Find("Icon").GetComponent<Image>();
        if (icon != null) { ic.sprite = Spr("UI/Icon" + icon); t.rectTransform.offsetMin = new Vector2(h * .74f, 14); } else ic.gameObject.SetActive(false);
        var b = g.GetComponent<Button>(); if (act != null) UnityEventTools.AddPersistentListener(b.onClick, act); return b;
    }

    static void UIPrefabs()
    {
        System.IO.Directory.CreateDirectory("Assets/Prefabs/UI");
        string fonts = "TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/"; title = Load<TMP_FontAsset>(fonts + "Bangers SDF.asset"); body = Load<TMP_FontAsset>(fonts + "Roboto-Bold SDF.asset");
        outline = Load<Material>("Materials/TitleOutline.mat");
        var b = Img("MenuButton", null, "UI/ButtonOrange", Mid, 0, 0, 380, 110, null, true); b.gameObject.AddComponent<Button>().navigation = new Navigation { mode = Navigation.Mode.None }; b.gameObject.AddComponent<UIButtonEffect>();
        var t = Txt("Label", b.transform, "BUTTON", Mid, 0, 0, 0, 0, 50, Color.white, true, Center, true); var tr = t.rectTransform; tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(26, 14); tr.offsetMax = new Vector2(-26, -6);
        var ic = Img("Icon", b.transform, "UI/IconPlay", LC, 28, 5, 54, 54); ic.preserveAspect = true;
        buttonPrefab = SavePrefab(b.gameObject, "Prefabs/UI/MenuButton");

        var pd = Img("PedalButton", null, "UI/PedalGas", Mid, 0, 0, 270, 238, null, true); pd.gameObject.AddComponent<PedalButton>(); pedalPrefab = SavePrefab(pd.gameObject, "Prefabs/UI/PedalButton");

        var card = Img("MissionCard", null, "UI/Panel", Mid, 0, 0, 500, 690, null, true);
        var frame = Img("PictureFrame", card.transform, "UI/RoundedWhite", TC, 0, -34, 436, 254, Ink); frame.pixelsPerUnitMultiplier = 3; var pic = Img("Picture", frame.transform, null, Mid, 0, 0, 420, 238);
        var nm = Txt("MissionName", card.transform, "Mission", TC, 0, -298, 440, 60, 52, Ink, true);
        var pill = Img("DifficultyPill", card.transform, "UI/RoundedWhite", TC, 0, -364, 190, 46, Orange); pill.pixelsPerUnitMultiplier = 1.8f; var df = Txt("Difficulty", pill.transform, "EASY", Mid, 0, 0, 180, 44, 28, Color.white, true);
        var ob = Txt("Objective", card.transform, "Objective", TC, 0, -418, 420, 76, 25, Ink); var st = Rect("Stars", card.transform, TC, 0, -500, 220, 60);
        var stars = Enumerable.Range(0, 3).Select(i => Img("Star" + (i + 1), st, "UI/StarEmpty", Mid, (i - 1) * 70, 0, 62, 62)).ToArray(); var bs = Txt("BestScore", card.transform, "BEST SCORE 0", TC, 0, -562, 400, 28, 21, Grey);
        Set(card.gameObject.AddComponent<MissionCard>(), "picture", pic, "nameText", nm, "difficultyText", df, "objectiveText", ob, "bestScoreText", bs, "stars", stars, "fullStar", Spr("UI/StarFull"), "emptyStar", Spr("UI/StarEmpty"));
        cardPrefab = SavePrefab(card.gameObject, "Prefabs/UI/MissionCard");
    }

    static Camera Cam(float size)
    {
        var g = New("Main Camera", null, new Vector3(0, 0, -10)); g.tag = "MainCamera"; var c = g.AddComponent<Camera>(); c.orthographic = true; c.orthographicSize = size;
        c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color32(110, 200, 246, 255); g.AddComponent<AudioListener>(); return c;
    }
    static Transform Canvas(Camera cam)
    {
        var g = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)) { layer = 5 }; var c = g.GetComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 5; c.sortingOrder = 100;
        var s = g.GetComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = .5f;
        var e = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)); UIInput(e.GetComponent<InputSystemUIInputModule>()); return g.transform;
    }
    static void UIInput(InputSystemUIInputModule m)
    {
        const string path = "Packages/com.unity.inputsystem/InputSystem/Plugins/PlayerInput/DefaultInputActions.inputactions";
        var refs = AssetDatabase.LoadAllAssetsAtPath(path).OfType<UnityEngine.InputSystem.InputActionReference>().ToArray();
        UnityEngine.InputSystem.InputActionReference R(string n) => refs.First(r => r.action.actionMap.name == "UI" && r.action.name == n);
        m.actionsAsset = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(path);
        m.point = R("Point"); m.leftClick = R("Click"); m.rightClick = R("RightClick"); m.middleClick = R("MiddleClick"); m.scrollWheel = R("ScrollWheel"); m.move = R("Navigate"); m.submit = R("Submit"); m.cancel = R("Cancel");
        EditorUtility.SetDirty(m);
    }
    static void Backdrop(Transform canvas, float dim)
    {
        var i = Stretch("Background", canvas).gameObject.AddComponent<Image>(); i.sprite = Spr("Sprites/Backgrounds/MenuBackground"); i.raycastTarget = false;
        var f = i.gameObject.AddComponent<AspectRatioFitter>(); f.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent; f.aspectRatio = 16f / 9;
        if (dim > 0) { var d = Stretch("Dim", canvas).gameObject.AddComponent<Image>(); d.color = new Color(.08f, .13f, .28f, dim); d.raycastTarget = false; }
    }
    static void Ribbon(Transform p, string s, Vector2 a, float x, float y, float w)
    { var r = Img("TitleRibbon", p, "UI/Ribbon", a, x, y, w, 124); Txt("Title", r.transform, s, Mid, 0, 9, w - 170, 84, 66, Color.white, true, Center, true); }
    static Image Shade(RectTransform p, float a = .55f) { var i = Stretch("Shade", p).gameObject.AddComponent<Image>(); i.color = new Color(.08f, .13f, .28f, a); return i; }
    static AnimatorController ScaleClip(string name, bool loop, float[] xy, float end)
    { var T = typeof(Transform); return Clip(name, loop, ("", T, "localScale.x", xy), ("", T, "localScale.y", xy), ("", T, "localScale.z", new[] { 0, 1f, end, 1f })); }

    static void MenuScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam = Cam(5); var cv = Canvas(cam); Backdrop(cv, 0); Spawn(audioPrefab, null, Vector3.zero);
        var ctl = New("MainMenuController", null).AddComponent<MainMenuController>();

        var main = Stretch("MainPanel", cv); var logo = Rect("Logo", main, new Vector2(.28f, 1), 0, -64, 860, 330); logo.pivot = new Vector2(.5f, 1);
        Txt("GameTitle", logo, "HILL CLIMB", TC, 0, 0, 860, 200, 190, Yellow, true, Center, true);
        Ribbon(logo, "MINI ADVENTURE", TC, 0, -196, 660);
        Animate(logo.gameObject, ScaleClip("LogoPulse", true, new[] { 0, 1f, 1.1f, 1.035f, 2.2f, 1f }, 2.2f));
        var c = new Vector2(.28f, .5f);
        Btn(main, "PLAY", "Green", c, 0, 50, 440, 132, ctl.PlayNextMission, "Play"); Btn(main, "MISSIONS", "Orange", c, 0, -90, 440, 116, ctl.ShowMissions, "Flag");
        Btn(main, "HOW TO PLAY", "Blue", c, 0, -216, 440, 116, ctl.ShowHowToPlay); Btn(main, "EXIT", "Red", c, 0, -342, 440, 116, ctl.ExitGame);

        var ms = Stretch("MissionsPanel", cv); Shade(ms); Ribbon(ms, "SELECT MISSION", TC, 0, -36, 760);
        string[] cols = { "Green", "Orange", "Red" }; Color[] pill = { new Color32(52, 168, 74, 255), new Color32(236, 124, 20, 255), new Color32(222, 62, 72, 255) };
        for (int i = 0; i < 3; i++)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(cardPrefab, ms); g.name = "MissionCard" + (i + 1); ((RectTransform)g.transform).anchoredPosition = new Vector2((i - 1) * 560, 8);
            Set(g.GetComponent<MissionCard>(), "mission", missions[i], "missionIndex", i); g.transform.Find("DifficultyPill").GetComponent<Image>().color = pill[i];
            var b = Btn(g.transform, "START", cols[i], BC, 0, 62, 280, 84, null, "Play"); UnityEventTools.AddIntPersistentListener(b.onClick, ctl.PlayMission, i);
        }
        Btn(ms, "MAIN MENU", "Blue", BC, -230, 84, 400, 110, ctl.ShowMain, "Home"); Btn(ms, "HOW TO PLAY", "Orange", BC, 230, 84, 400, 110, ctl.ShowHowToPlay);

        var how = HowTo(cv, ctl);
        Set(ctl, "mainPanel", main.gameObject, "missionsPanel", ms.gameObject, "howToPlayPanel", how);
        ms.gameObject.SetActive(false); how.SetActive(false);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    static GameObject HowTo(Transform cv, MainMenuController ctl)
    {
        var p = Stretch("HowToPlayPanel", cv); Shade(p); var box = Img("Box", p, "UI/Panel", Mid, 0, 12, 1660, 800).transform; Ribbon(p, "HOW TO PLAY", TC, 0, -30, 700);
        void Head(string s, float x, float y) => Txt(s, box, s, TL, x, y, 740, 46, 40, Orange, true, Left);
        void Row(string icon, float x, float y, float iw, float ih, string s, float h = 76)
        { var im = Img("Icon", box, icon, TL, x + 45 - iw / 2, y - h / 2 + ih / 2, iw, ih); im.preserveAspect = true; Txt("Text", box, s, TL, x + 112, y, 636, h, 26, Ink, false, Left); }
        Head("CONTROLS", 60, -84);
        Row("UI/PedalGas", 60, -136, 90, 80, "<b>Right Arrow / D</b> or the green RIGHT button = accelerate. Hold it down.");
        Row("UI/PedalBrake", 60, -222, 90, 80, "<b>Left Arrow / A</b> or the red LEFT button = brake, then reverse.");
        Head("BALANCE THE JEEP", 60, -316);
        Row("UI/AppIcon", 60, -368, 84, 84, "In the air, accelerate lifts the nose and brake lowers it. Land on the wheels and never on your head!", 92);
        Head("YOU LOSE IF...", 60, -478);
        Txt("Fail", box, "-  the driver's head hits the ground\n-  the jeep stays flipped on its roof\n-  the fuel tank stays empty", TL, 72, -528, 700, 118, 26, Ink, false, TextAlignmentOptions.TopLeft);
        Txt("PauseHelp", box, "Press <b>Esc</b> or <b>P</b> to pause.", TL, 72, -660, 700, 40, 26, Grey, false, Left);
        Head("COLLECT AND WATCH", 870, -84);
        Row("Sprites/Items/Coin", 870, -136, 66, 66, "<b>Coins</b> raise your score. Collect 50% for 2 stars and 80% for 3 stars.");
        Row("Sprites/Items/FuelCan", 870, -222, 70, 76, "<b>Fuel cans</b> refill the tank. The fuel bar turns red when it is low.");
        Row("Sprites/Items/Rock", 870, -308, 84, 60, "<b>Rocks and crates</b> slow you down and cost score.");
        Row("Sprites/Items/FinishFlag", 870, -394, 88, 56, "The <b>distance bar</b> shows how far the finish flag is.");
        Head("MISSIONS", 870, -478);
        Txt("MissionsText", box, "<b>1  Hill Training:</b> learn to drive on easy hills.\n<b>2  Fuel Challenge:</b> reach the flag before the fuel runs out.\n<b>3  Mountain Adventure:</b> steep peaks, jumps and balance.", TL, 882, -528, 720, 130, 26, Ink, false, TextAlignmentOptions.TopLeft);
        Btn(p, "MAIN MENU", "Blue", BC, -230, 72, 400, 110, ctl.ShowMain, "Home"); Btn(p, "MISSIONS", "Green", BC, 230, 72, 400, 110, ctl.ShowMissions, "Play");
        return p.gameObject;
    }

    static Slider Bar(string n, Transform p, Vector2 a, float x, float y, float w, float h, Color fill, out Image fillImg)
    {
        var bg = Img(n, p, "UI/RoundedWhite", a, x, y, w, h, Ink); bg.pixelsPerUnitMultiplier = 80f / h; var area = Stretch("FillArea", bg.transform); area.offsetMin = new Vector2(5, 5); area.offsetMax = new Vector2(-5, -5);
        fillImg = Img("Fill", area, "UI/RoundedWhite", Mid, 0, 0, 0, 0, fill); fillImg.pixelsPerUnitMultiplier = 80f / (h - 10);
        var s = bg.gameObject.AddComponent<Slider>(); s.interactable = false; s.transition = Selectable.Transition.None; s.fillRect = fillImg.rectTransform; s.value = 1; return s;
    }

    static void GameplayScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam = Cam(5.8f); var cv = Canvas(cam); Spawn(audioPrefab, null, Vector3.zero);
        var jeep = Spawn(jeepPrefab, null, new Vector3(0, 1.1f)); var fuel = jeep.GetComponent<FuelSystem>(); var vehicle = jeep.GetComponent<VehicleController>();
        var follow = cam.gameObject.AddComponent<CameraFollow>(); Set(follow, "target", jeep.transform);

        // background
        var bg = New("Background", null).transform; var sky = Rend(New("Sky", cam.transform, new Vector3(0, 0, 10)), "Sprites/Backgrounds/Meadow_Sky", -50); sky.transform.localScale = new Vector3(60, 2.7f, 1);
        Rend(New("Sun", cam.transform, new Vector3(6.2f, 2.2f, 10)), "Sprites/Backgrounds/Sun", -45);
        var clouds = New("Clouds", cam.transform, new Vector3(0, 0, 10)); float[] cl = { -9, 2.6f, .8f, -3, 1.6f, .55f, 2.5f, 3f, .65f, 10, 1.8f, .75f };
        for (int i = 0; i < 4; i++) { var cg = Rend(New("Cloud" + (i + 1), clouds.transform, new Vector3(cl[i * 3], cl[i * 3 + 1])), "Sprites/Backgrounds/Cloud", -44); cg.transform.localScale = Vector3.one * cl[i * 3 + 2]; cg.color = new Color(1, 1, 1, .92f); }
        var T = typeof(Transform);
        Animate(clouds, Clip("CloudDrift", true, ("", T, "localPosition.x", new[] { 0, -2f, 20f, 2f, 40f, -2f }), ("", T, "localPosition.y", new[] { 0, 0f, 40f, 0f }), ("", T, "localPosition.z", new[] { 0, 10f, 40f, 10f })));
        ParallaxLayer Layer(string n, string s, int order, float sc, float h)
        {
            var r = Rend(New(n, bg), s, order); r.drawMode = SpriteDrawMode.Tiled; r.tileMode = SpriteTileMode.Continuous; r.size = new Vector2(r.sprite.bounds.size.x * 3, r.sprite.bounds.size.y); r.transform.localScale = Vector3.one * 1.15f;
            var l = r.gameObject.AddComponent<ParallaxLayer>(); Set(l, "cameraTransform", cam.transform, "spriteRenderer", r, "scrollSpeed", sc, "height", h); return l;
        }
        var far = Layer("FarMountains", "Sprites/Backgrounds/Meadow_Far", -40, .08f, -.6f); var near = Layer("NearHills", "Sprites/Backgrounds/Meadow_Near", -30, .25f, -2.4f);

        var gm = New("GameManager", null).AddComponent<GameManager>();
        Set(gm, "missions", missions, "jeep", vehicle, "fuelSystem", fuel, "cameraFollow", follow, "skyRenderer", sky, "farLayer", far, "nearLayer", near);

        // HUD
        var hud = Stretch("HUD", cv);
        var cp = Img("CoinCounter", hud, "UI/HudPill", TL, 32, -28, 300, 84); Img("CoinIcon", cp.transform, "Sprites/Items/Coin", LC, 14, 0, 62, 62); var coinT = Txt("CoinText", cp.transform, "0/0", LC, 92, 0, 190, 64, 50, Color.white, true, Left);
        var scoreT = Txt("ScoreText", hud, "SCORE 0", TL, 350, -38, 300, 64, 50, Yellow, true, Left, true);
        var fp = Img("FuelGauge", hud, "UI/HudPill", TL, 32, -126, 470, 84); Img("FuelIcon", fp.transform, "Sprites/Items/FuelCan", LC, 16, 0, 58, 64);
        var fuelBar = Bar("FuelBar", fp.transform, LC, 90, 0, 264, 40, Color.green, out var fuelFill); var fuelT = Txt("FuelText", fp.transform, "100%", new Vector2(1, .5f), -14, 0, 92, 60, 38, Color.white, true);
        var dp = Img("DistancePanel", hud, "UI/HudPill", TC, 60, -28, 600, 100); var distT = Txt("DistanceText", dp.transform, "0 m / 0 m", TC, 0, -8, 520, 44, 38, Color.white, true);
        var prog = Bar("ProgressBar", dp.transform, BC, -18, 16, 470, 26, new Color32(255, 178, 40, 255), out _); Img("FlagIcon", dp.transform, "UI/IconFlag", BR, -22, 12, 42, 42);
        var pause = Btn(hud, "", "Orange", TR, -92, -82, 120, 116, gm.TogglePause, "Pause"); pause.name = "PauseButton"; pause.transform.Find("Label").gameObject.SetActive(false);
        var pi = (RectTransform)pause.transform.Find("Icon"); pi.anchorMin = pi.anchorMax = pi.pivot = Mid; pi.anchoredPosition = new Vector2(0, 5); pi.sizeDelta = new Vector2(60, 60);
        PedalButton Pedal(string n, string s, Vector2 a, float x)
        { var g = (GameObject)PrefabUtility.InstantiatePrefab(pedalPrefab, hud); g.name = n; g.GetComponent<Image>().sprite = Spr(s); var r = (RectTransform)g.transform; r.anchorMin = r.anchorMax = a; r.pivot = Mid; r.anchoredPosition = new Vector2(x, 158); return g.GetComponent<PedalButton>(); }
        var brake = Pedal("LeftBrakePedal", "UI/PedalBrake", BL, 178); var gas = Pedal("RightGasPedal", "UI/PedalGas", BR, -178); Set(vehicle, "gasPedal", gas, "brakePedal", brake);

        var warn = Img("WarningBox", hud, "UI/RoundedWhite", TC, 60, -150, 560, 84, new Color32(226, 58, 70, 235)); var warnT = Txt("WarningText", warn.transform, "LOW FUEL!", Mid, 0, 0, 520, 74, 50, Color.white, true);
        var ban = Img("MissionBanner", hud, "UI/Panel", Mid, 0, 110, 900, 230); var banT = Txt("MissionTitle", ban.transform, "Mission", TC, 0, -30, 820, 84, 76, Orange, true); var banO = Txt("MissionObjective", ban.transform, "Objective", TC, 0, -118, 800, 78, 32, Ink);
        Animate(ban.gameObject, ScaleClip("BannerPop", false, new[] { 0, 0f, .3f, 1.1f, .45f, 1f, 3.7f, 1f, 4f, 0f }, 4));

        // pause menu
        var pp = Stretch("PausePanel", cv); Shade(pp, .62f); var pb = Img("Box", pp, "UI/Panel", Mid, 0, -10, 640, 640).transform; Ribbon(pp, "PAUSED", Mid, 0, 300, 560);
        Btn(pb, "RESUME", "Green", Mid, 0, 130, 440, 124, gm.TogglePause, "Play"); Btn(pb, "RETRY", "Orange", Mid, 0, -16, 440, 124, gm.Retry, "Retry"); Btn(pb, "MAIN MENU", "Blue", Mid, 0, -162, 440, 124, gm.BackToMenu, "Home");

        var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(new Color32(240, 66, 74, 255), .15f), new GradientColorKey(new Color32(255, 190, 40, 255), .45f), new GradientColorKey(new Color32(86, 210, 92, 255), .7f) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 1) });
        Set(cv.gameObject.AddComponent<HUDController>(), "coinText", coinT, "scoreText", scoreT, "distanceText", distT, "progressBar", prog, "fuelSystem", fuel, "fuelBar", fuelBar, "fuelFill", fuelFill, "fuelText", fuelT, "fuelColors", gr,
            "crashDetector", jeep.GetComponentInChildren<CrashDetector>(), "warningBox", warn.gameObject, "warningText", warnT, "missionBanner", ban.gameObject, "missionTitle", banT, "missionObjective", banO, "pausePanel", pp.gameObject, "pauseAction", Action("Pause"));
        warn.gameObject.SetActive(false); pp.gameObject.SetActive(false); EditorSceneManager.SaveScene(scene, "Assets/Scenes/Gameplay.unity");
    }

    static void ResultScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam = Cam(5); var cv = Canvas(cam); Backdrop(cv, .45f); Spawn(audioPrefab, null, Vector3.zero);
        var ctl = New("ResultScreenController", null).AddComponent<ResultScreenController>();
        TextMeshProUGUI Stats(Transform box, float y)
        { Txt("StatLabels", box, "SCORE\nCOINS\nDISTANCE\nTIME", TC, -170, y, 300, 224, 46, Orange, true, TextAlignmentOptions.TopLeft); return Txt("StatValues", box, "0\n0\n0\n0", TC, 160, y, 340, 224, 46, Ink, true, TextAlignmentOptions.TopRight); }

        var win = Stretch("MissionCompletePanel", cv); var wb = Img("Box", win, "UI/Panel", Mid, 0, 0, 900, 790).transform; Ribbon(win, "MISSION COMPLETE!", Mid, 0, 392, 860);
        var wm = Txt("MissionName", wb, "Mission", TC, 0, -84, 760, 60, 52, Ink, true); var st = Rect("Stars", wb, TC, 0, -150, 560, 180);
        var stars = Enumerable.Range(0, 3).Select(i => Img("Star" + (i + 1), st, "UI/StarFull", Mid, (i - 1) * 180, i == 1 ? 12 : -8, i == 1 ? 180 : 150, i == 1 ? 180 : 150)).ToArray();
        var pop = Enumerable.Range(0, 3).SelectMany(i => new[] { "x", "y", "z" }.Select(ax => ("Star" + (i + 1), typeof(Transform), "localScale." + ax, new[] { 0, 0f, .25f + i * .35f, 0f, .5f + i * .35f, 1.25f, .65f + i * .35f, 1f }))).ToArray();
        Animate(st.gameObject, Clip("StarsPop", false, pop));
        var ws = Stats(wb, -346); var all = Txt("AllMissionsComplete", wb, "ALL MISSIONS COMPLETE!", BC, 0, 172, 760, 46, 42, new Color32(52, 168, 74, 255), true);
        Btn(wb, "RETRY", "Orange", BC, -280, 100, 260, 116, ctl.Retry, "Retry"); Btn(wb, "MENU", "Blue", BC, 0, 100, 260, 116, ctl.BackToMenu, "Home"); var nx = Btn(wb, "NEXT", "Green", BC, 280, 100, 260, 116, ctl.NextMission, "Play");
        var cf = New("Confetti", null, new Vector3(0, 6, -6)); var ps = Particles(cf, new Color32(255, 201, 51, 255), new Color32(242, 84, 91, 255), 4f, 1.5f, .34f, .25f, 120);
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(20, .2f, .1f); sh.rotation = new Vector3(90, 0, 0); var em = ps.emission; em.rateOverTime = 30; cf.transform.SetParent(win, true);

        var over = Stretch("GameOverPanel", cv); var ob = Img("Box", over, "UI/Panel", Mid, 0, 0, 860, 680).transform; Ribbon(over, "GAME OVER", Mid, 0, 336, 700);
        var fr = Txt("FailReason", ob, "Reason", TC, 0, -100, 760, 70, 54, new Color32(222, 62, 72, 255), true);
        var fs = Stats(ob, -190); Txt("Tip", ob, "Tip: ease off the pedal at the top of a hill to keep the jeep level.", TC, 0, -430, 740, 40, 26, Grey);
        Btn(ob, "RETRY", "Green", BC, -190, 110, 340, 124, ctl.Retry, "Retry"); Btn(ob, "MAIN MENU", "Blue", BC, 190, 110, 340, 124, ctl.BackToMenu, "Home");
        Set(ctl, "winPanel", win.gameObject, "gameOverPanel", over.gameObject, "winMissionText", wm, "winStatsText", ws, "stars", stars, "fullStar", Spr("UI/StarFull"), "emptyStar", Spr("UI/StarEmpty"),
            "nextMissionButton", nx.gameObject, "allCompleteText", all.gameObject, "failReasonText", fr, "failStatsText", fs);
        over.gameObject.SetActive(false); EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameOverWinning.unity");
    }

    public static void All()
    {
        Prefabs(); Missions();
        string op = "Assets/Materials/TitleOutline.mat"; AssetDatabase.DeleteAsset(op);
        var om = new Material(Load<Material>("TextMesh Pro/Examples & Extras/Resources/Fonts & Materials/Bangers SDF - Outline.mat")); om.SetColor("_OutlineColor", Ink); om.SetFloat("_OutlineWidth", .22f); om.SetFloat("_FaceDilate", .18f); AssetDatabase.CreateAsset(om, op);
        UIPrefabs(); MenuScene(); GameplayScene(); ResultScene();
        EditorBuildSettings.scenes = new[] { "MainMenu", "Gameplay", "GameOverWinning" }.Select(s => new EditorBuildSettingsScene("Assets/Scenes/" + s + ".unity", true)).ToArray();
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown, new[] { Load<Texture2D>("UI/AppIcon.png") }, IconKind.Any);
        EditorSceneManager.OpenScene("Assets/Scenes/MainMenu.unity");
        AssetDatabase.SaveAssets(); Debug.Log("AUTHORING all done");
    }
}
