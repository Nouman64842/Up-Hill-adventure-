using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

/// One-time authoring helper: saves settings, prefabs, animations, tracks and scenes as normal project assets.
public static partial class ProjectAuthoring
{
    const int GroundLayer = 8, VehicleLayer = 9, ObstacleLayer = 10;

    public static void Settings()
    {
        PlayerSettings.companyName = "Hill Climb Student Project";
        PlayerSettings.productName = "Hill Climb Mini Adventure";
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.defaultScreenWidth = 1920; PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.resizableWindow = true; PlayerSettings.allowFullscreenSwitch = true; PlayerSettings.runInBackground = false;
        EditorSettings.defaultBehaviorMode = EditorBehaviorMode.Mode2D;
        EditorSettings.serializationMode = SerializationMode.ForceText;
        var ps = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
        ps.FindProperty("activeInputHandler").intValue = 1; ps.ApplyModifiedProperties();
        var tm = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tm.FindProperty("layers");
        layers.GetArrayElementAtIndex(GroundLayer).stringValue = "Ground";
        layers.GetArrayElementAtIndex(VehicleLayer).stringValue = "Vehicle";
        layers.GetArrayElementAtIndex(ObstacleLayer).stringValue = "Obstacle";
        tm.ApplyModifiedProperties();
        ImportSprites();
        AssetDatabase.SaveAssets();
        Debug.Log("AUTHORING settings done");
    }

    static void ImportSprites()
    {
        var ppu = new Dictionary<string, float> { {"JeepBody",200},{"Wheel",222},{"Driver",217},{"Coin",230},{"FuelCan",190},{"Rock",330},{"Crate",230},{"FinishPole",118},{"FinishFlag",180},
            {"TreeRound",100},{"PineSnow",100},{"Cactus",120},{"Bush",130},{"ArrowSign",140},{"Dust",128} };
        var border = new Dictionary<string, Vector4> { {"Panel",new Vector4(60,64,60,60)},{"RoundedWhite",Vector4.one*40},{"HudPill",Vector4.one*44},{"Ribbon",new Vector4(84,0,84,0)} };
        foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Sprites", "Assets/UI" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid), name = Path.GetFileNameWithoutExtension(path);
            var ti = (TextureImporter)AssetImporter.GetAtPath(path);
            bool terrain = path.Contains("/Terrain/"), layer = name.EndsWith("_Far") || name.EndsWith("_Near");
            ti.textureType = terrain ? TextureImporterType.Default : TextureImporterType.Sprite;
            ti.mipmapEnabled = terrain; ti.alphaIsTransparency = true; ti.maxTextureSize = 2048;
            ti.textureCompression = TextureImporterCompression.CompressedHQ; ti.npotScale = TextureImporterNPOTScale.None;
            ti.wrapModeU = terrain || layer ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            ti.wrapModeV = name.EndsWith("_Soil") ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
            if (!terrain)
            {
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.spritePixelsPerUnit = layer ? 85 : ppu.TryGetValue(name, out float p) ? p : 100;
                var b = Vector4.zero; if (name.StartsWith("Button")) b = new Vector4(44, 46, 44, 46); else border.TryGetValue(name, out b);
                ti.spriteBorder = b;
                var s = new TextureImporterSettings(); ti.ReadTextureSettings(s); s.spriteMeshType = SpriteMeshType.FullRect;
                if (path.Contains("/Scenery/") || name == "FinishPole") { s.spriteAlignment = (int)SpriteAlignment.BottomCenter; }
                if (name == "FinishFlag") s.spriteAlignment = (int)SpriteAlignment.LeftCenter;
                ti.SetTextureSettings(s);
            }
            ti.SaveAndReimport();
        }
        foreach (string guid in AssetDatabase.FindAssets("t:AudioClip", new[] { "Assets/Audio" }))
        {
            var ai = (AudioImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
            var s = ai.defaultSampleSettings; bool music = ai.assetPath.Contains("Music");
            s.compressionFormat = music ? AudioCompressionFormat.Vorbis : AudioCompressionFormat.PCM; s.quality = .7f;
            s.loadType = music ? AudioClipLoadType.CompressedInMemory : AudioClipLoadType.DecompressOnLoad; ai.defaultSampleSettings = s; ai.SaveAndReimport();
        }
    }

    // ---------------------------------------------------------------- helpers
    static T Load<T>(string path) where T : Object { var a = AssetDatabase.LoadAssetAtPath<T>("Assets/" + path); if (a == null) throw new FileNotFoundException(path); return a; }
    static Sprite Spr(string p) => Load<Sprite>(p + ".png");
    static GameObject New(string name, Transform parent, Vector3 pos = default, int layer = 0)
    { var g = new GameObject(name) { layer = layer }; g.transform.SetParent(parent, false); g.transform.localPosition = pos; return g; }
    static SpriteRenderer Rend(GameObject g, string sprite, int order) { var r = g.AddComponent<SpriteRenderer>(); r.sprite = Spr(sprite); r.sortingOrder = order; return r; }

    /// Fills private [SerializeField] fields by name.
    static void Set(Object target, params object[] pairs)
    {
        var so = new SerializedObject(target);
        for (int i = 0; i < pairs.Length; i += 2)
        {
            var p = so.FindProperty((string)pairs[i]); object v = pairs[i + 1];
            if (p == null) throw new System.Exception(target.GetType() + " has no field " + pairs[i]);
            if (v is System.Array arr && !(v is string))
            {
                p.arraySize = arr.Length;
                for (int k = 0; k < arr.Length; k++)
                    if (arr.GetValue(k) is Vector2 v2) p.GetArrayElementAtIndex(k).vector2Value = v2; else p.GetArrayElementAtIndex(k).objectReferenceValue = (Object)arr.GetValue(k);
            }
            else if (v is LayerMask m) p.intValue = m.value;
            else if (v is int n) { if (p.propertyType == SerializedPropertyType.Enum) p.enumValueIndex = n; else p.intValue = n; }
            else if (v is float f) p.floatValue = f;
            else if (v is bool bo) p.boolValue = bo;
            else if (v is string s) p.stringValue = s;
            else if (v is Gradient gr) p.gradientValue = gr;
            else if (v is Vector2 vv) p.vector2Value = vv;
            else p.objectReferenceValue = (Object)v;
        }
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    static GameObject SavePrefab(GameObject g, string path)
    { var p = PrefabUtility.SaveAsPrefabAsset(g, "Assets/" + path + ".prefab"); Object.DestroyImmediate(g); return p; }
    static GameObject Spawn(GameObject prefab, Transform parent, Vector3 pos, float angle = 0, float scale = 1)
    {
        var g = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent); g.transform.localPosition = pos;
        g.transform.localRotation = Quaternion.Euler(0, 0, angle); if (scale != 1) g.transform.localScale = Vector3.one * scale; return g;
    }

    static AnimatorController Clip(string name, bool loop, params (string path, System.Type type, string prop, float[] tv)[] curves)
    {
        var clip = new AnimationClip { frameRate = 60 };
        foreach (var c in curves)
        {
            var curve = new AnimationCurve();
            for (int i = 0; i < c.tv.Length; i += 2) curve.AddKey(new Keyframe(c.tv[i], c.tv[i + 1]));
            for (int i = 0; i < curve.length; i++) { AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto); AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.ClampedAuto); }
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve(c.path, c.type, c.prop), curve);
        }
        var st = AnimationUtility.GetAnimationClipSettings(clip); st.loopTime = loop; AnimationUtility.SetAnimationClipSettings(clip, st);
        string p = "Assets/Animations/" + name; AssetDatabase.DeleteAsset(p + ".anim"); AssetDatabase.DeleteAsset(p + ".controller");
        AssetDatabase.CreateAsset(clip, p + ".anim");
        return AnimatorController.CreateAnimatorControllerAtPathWithClip(p + ".controller", clip);
    }
    static void Animate(GameObject g, AnimatorController c, bool unscaled = false)
    { var a = g.AddComponent<Animator>(); a.runtimeAnimatorController = c; a.applyRootMotion = false; if (unscaled) a.updateMode = AnimatorUpdateMode.UnscaledTime; }

    static Material Mat(string name, string texture)
    {
        string p = "Assets/Materials/" + name + ".mat"; AssetDatabase.DeleteAsset(p);
        var m = new Material(Shader.Find("Sprites/Default")) { mainTexture = Load<Texture2D>(texture + ".png") }; AssetDatabase.CreateAsset(m, p); return m;
    }

    static ParticleSystem Particles(GameObject g, Color a, Color b, float life, float speed, float size, float gravity, int order)
    {
        var ps = g.AddComponent<ParticleSystem>(); ps.Stop(); var m = ps.main;
        m.startLifetime = new ParticleSystem.MinMaxCurve(life * .6f, life); m.startSpeed = new ParticleSystem.MinMaxCurve(speed * .4f, speed); m.startSize = new ParticleSystem.MinMaxCurve(size * .5f, size);
        m.startColor = new ParticleSystem.MinMaxGradient(a, b); m.gravityModifier = gravity; m.simulationSpace = ParticleSystemSimulationSpace.World;
        var r = g.GetComponent<ParticleSystemRenderer>(); r.sharedMaterial = Load<Material>("Materials/Dust.mat"); r.sortingOrder = order;
        var s = ps.sizeOverLifetime; s.enabled = true; s.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.Linear(0, 1, 1, 0)); return ps;
    }

    // ---------------------------------------------------------------- prefabs
    static GameObject coin, fuelCan, rock, crate, finish, jeepPrefab, audioPrefab;

    static void Prefabs()
    {
        Mat("Dust", "Sprites/Items/Dust");
        foreach (string t in new[] { "Meadow", "Desert", "Mountain" }) { Mat(t + "Soil", "Sprites/Terrain/" + t + "_Soil"); Mat(t + "Grass", "Sprites/Terrain/" + t + "_Grass"); }
        var T = typeof(Transform);
        var spin = Clip("CoinSpin", true, ("Visual", T, "localScale.x", new[] { 0, 1f, .35f, .1f, .7f, 1f, 1.2f, 1f }), ("Visual", T, "localScale.y", new[] { 0, 1f, 1.2f, 1f }), ("Visual", T, "localScale.z", new[] { 0, 1f, 1.2f, 1f }), ("Visual", T, "localPosition.y", new[] { 0, 0f, .6f, .1f, 1.2f, 0f }));
        var bob = Clip("FuelCanBob", true, ("Visual", T, "localPosition.y", new[] { 0, 0f, .5f, .18f, 1f, 0f }), ("Visual", T, "localEulerAnglesRaw.z", new[] { 0, -7f, .5f, 7f, 1f, -7f }));
        var wave = Clip("FinishFlagWave", true, ("Flag", T, "localScale.x", new[] { 0, 1f, .3f, .88f, .6f, 1f }), ("Flag", T, "localScale.y", new[] { 0, 1f, .3f, 1.06f, .6f, 1f }), ("Flag", T, "localScale.z", new[] { 0, 1f, .6f, 1f }), ("Flag", T, "localEulerAnglesRaw.z", new[] { 0, -3f, .3f, 4f, .6f, -3f }));
        var drive = Clip("DriverBounce", true, ("", T, "localPosition.x", new[] { 0, -.05f, .4f, -.05f }), ("", T, "localPosition.y", new[] { 0, .55f, .2f, .575f, .4f, .55f }), ("", T, "localPosition.z", new[] { 0, 0f, .4f, 0f }));

        var fx = New("CollectEffect", null); var ps = Particles(fx, new Color(1, .95f, .5f), new Color(1, .75f, .2f), .55f, 4f, .32f, .6f, 30);
        var em = ps.emission; em.rateOverTime = 0; em.SetBursts(new[] { new ParticleSystem.Burst(0, 14) }); var mm = ps.main; mm.loop = false; mm.duration = .5f; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = .2f;
        var effect = SavePrefab(fx, "Prefabs/CollectEffect");

        GameObject Item(string name, string sprite, AnimatorController anim, int type, float radius)
        {
            var g = New(name, null); var col = g.AddComponent<CircleCollider2D>(); col.isTrigger = true; col.radius = radius;
            Rend(New("Visual", g.transform), sprite, 5); Animate(g, anim); Set(g.AddComponent<Collectible>(), "type", type, "collectEffect", effect); return SavePrefab(g, "Prefabs/" + name);
        }
        coin = Item("Coin", "Sprites/Items/Coin", spin, 0, .42f);
        fuelCan = Item("FuelCan", "Sprites/Items/FuelCan", bob, 1, .55f);

        var r = New("Rock", null, default, GroundLayer); Rend(r, "Sprites/Items/Rock", 4); var pc = r.AddComponent<PolygonCollider2D>();
        pc.points = new[] { new Vector2(-.34f, -.25f), new Vector2(-.27f, -.02f), new Vector2(-.15f, .13f), new Vector2(.02f, .19f), new Vector2(.17f, .12f), new Vector2(.28f, -.04f), new Vector2(.34f, -.25f) };
        r.AddComponent<Obstacle>(); rock = SavePrefab(r, "Prefabs/Rock");

        var c = New("Crate", null, default, ObstacleLayer); Rend(c, "Sprites/Items/Crate", 4); c.AddComponent<BoxCollider2D>().size = new Vector2(.66f, .66f);
        var crb = c.AddComponent<Rigidbody2D>(); crb.mass = .5f; crb.interpolation = RigidbodyInterpolation2D.Interpolate; Set(c.AddComponent<Obstacle>(), "breakEffect", effect, "breakable", true); crate = SavePrefab(c, "Prefabs/Crate");

        var f = New("FinishLine", null); var box = f.AddComponent<BoxCollider2D>(); box.isTrigger = true; box.size = new Vector2(.8f, 14); box.offset = new Vector2(0, 5);
        Rend(New("Pole", f.transform, new Vector3(0, -.15f)), "Sprites/Items/FinishPole", 3); Rend(New("Flag", f.transform, new Vector3(.08f, 3.5f)), "Sprites/Items/FinishFlag", 2);
        Animate(f, wave); f.AddComponent<FinishLine>(); finish = SavePrefab(f, "Prefabs/FinishLine");

        JeepPrefab(drive);

        var a = New("AudioManager", null); var music = a.AddComponent<AudioSource>(); music.clip = Load<AudioClip>("Audio/Music.wav"); music.loop = true; music.playOnAwake = false; music.volume = .28f;
        var sfx = a.AddComponent<AudioSource>(); sfx.playOnAwake = false; sfx.volume = .8f;
        Set(a.AddComponent<AudioManager>(), "musicSource", music, "effectSource", sfx, "clips", new[] { "Coin", "Fuel", "Bump", "Crash", "Win", "Lose", "Click" }.Select(n => Load<AudioClip>("Audio/" + n + ".wav")).ToArray());
        audioPrefab = SavePrefab(a, "Prefabs/AudioManager");
    }

    static InputActionReference Action(string name) => AssetDatabase.LoadAllAssetsAtPath("Assets/Input/JeepControls.inputactions").OfType<InputActionReference>().First(r => r.action.name == name);

    static void JeepPrefab(AnimatorController driverAnim)
    {
        LayerMask ground = (1 << GroundLayer) | (1 << ObstacleLayer), headHits = 1 << GroundLayer;
        PhysicsMaterial2D PMat(string n, float fr) { string p = "Assets/Materials/" + n + ".physicsMaterial2D"; AssetDatabase.DeleteAsset(p); var m = new PhysicsMaterial2D { friction = fr, bounciness = .02f }; AssetDatabase.CreateAsset(m, p); return m; }
        var tyre = PMat("Tyre", 1.3f); var metal = PMat("Metal", .25f);

        var j = New("Jeep", null, default, VehicleLayer); j.tag = "Player";
        Rigidbody2D Body(GameObject g, float mass) { var b = g.AddComponent<Rigidbody2D>(); b.mass = mass; b.gravityScale = 1.3f; b.interpolation = RigidbodyInterpolation2D.Interpolate; b.collisionDetectionMode = CollisionDetectionMode2D.Continuous; b.sleepMode = RigidbodySleepMode2D.NeverSleep; return b; }
        var body = Body(j, 10); body.angularDamping = .6f; body.linearDamping = .05f;
        var hull = j.AddComponent<PolygonCollider2D>(); hull.sharedMaterial = metal;
        hull.points = new[] { new Vector2(-1.4f, .13f), new Vector2(-1.42f, -.3f), new Vector2(-1.2f, -.48f), new Vector2(1.2f, -.48f), new Vector2(1.5f, -.3f), new Vector2(1.45f, .02f), new Vector2(.4f, .1f) };
        Rend(New("BodySprite", j.transform), "Sprites/Vehicle/JeepBody", 11);
        var d = New("DriverSprite", j.transform, new Vector3(-.05f, .55f)); Rend(d, "Sprites/Vehicle/Driver", 10); Animate(d, driverAnim);

        var head = New("DriverHead", j.transform, new Vector3(-.05f, .72f), VehicleLayer); head.tag = "Player"; var hc = head.AddComponent<CircleCollider2D>(); hc.radius = .27f; hc.isTrigger = true;
        Set(head.AddComponent<CrashDetector>(), "jeepBody", j.transform, "groundLayer", headHits);

        (WheelJoint2D, Collider2D) Wheel(string n, float x)
        {
            var w = New(n, j.transform, new Vector3(x, -.61f), VehicleLayer); w.tag = "Player"; Rend(w, "Sprites/Vehicle/Wheel", 12);
            var cc = w.AddComponent<CircleCollider2D>(); cc.radius = .44f; cc.sharedMaterial = tyre; var rb = Body(w, 1); rb.angularDamping = .3f;
            var jt = j.AddComponent<WheelJoint2D>(); jt.connectedBody = rb; jt.autoConfigureConnectedAnchor = false; jt.anchor = new Vector2(x, -.61f); jt.connectedAnchor = Vector2.zero;
            jt.suspension = new JointSuspension2D { angle = 90, frequency = 4.5f, dampingRatio = .7f }; return (jt, cc);
        }
        var rear = Wheel("RearWheel", -.94f); var front = Wheel("FrontWheel", .91f);

        var dust = New("WheelDust", j.transform, new Vector3(-1.15f, -.95f)); var ps = Particles(dust, new Color(1, 1, 1, .6f), new Color(.8f, .7f, .55f, .6f), .6f, 2f, .4f, -.05f, 13);
        var em = ps.emission; em.rateOverTime = 26; var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Cone; sh.angle = 22; sh.radius = .1f; sh.rotation = new Vector3(-25, -90, 0);

        var engine = j.AddComponent<AudioSource>(); engine.clip = Load<AudioClip>("Audio/Engine.wav"); engine.loop = true; engine.playOnAwake = true; engine.volume = .22f;
        var vc = j.AddComponent<VehicleController>(); var fuel = j.AddComponent<FuelSystem>();
        Set(fuel, "jeep", vc);
        Set(vc, "accelerateAction", Action("Accelerate"), "brakeAction", Action("Brake"), "body", body, "rearWheelJoint", rear.Item1, "frontWheelJoint", front.Item1,
            "rearWheelCollider", rear.Item2, "frontWheelCollider", front.Item2, "groundLayer", ground, "fuelSystem", fuel, "engineSound", engine, "wheelDust", ps);
        jeepPrefab = SavePrefab(j, "Prefabs/Jeep");
    }
}
