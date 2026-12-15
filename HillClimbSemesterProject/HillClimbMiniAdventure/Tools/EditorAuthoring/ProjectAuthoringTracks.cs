using System.Linq;
using UnityEditor;
using UnityEngine;

public static partial class ProjectAuthoring
{
    static MissionConfig[] missions;

    static Vector2[] Pts(params float[] v) => Enumerable.Range(0, v.Length / 2).Select(i => new Vector2(v[i * 2], v[i * 2 + 1])).ToArray();

    static TerrainTrack Track(string name, string theme, float finishX, Vector2[] pts, float[] coins, float[] cans, float[] rocks, float rockScale, float[] crates, string tree, float treeStep, int seed)
    {
        var root = New(name, null);
        var ground = New("Ground", root.transform, default, GroundLayer); var edge = ground.AddComponent<EdgeCollider2D>();
        edge.sharedMaterial = AssetDatabase.LoadAssetAtPath<PhysicsMaterial2D>("Assets/Materials/Tyre.physicsMaterial2D");
        MeshFilter Part(string n, string mat, int order) { var g = New(n, ground.transform, default, GroundLayer); var mf = g.AddComponent<MeshFilter>(); var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = Load<Material>("Materials/" + mat + ".mat"); mr.sortingOrder = order; return mf; }
        var soil = Part("Soil", theme + "Soil", 6); var grass = Part("Grass", theme + "Grass", 7);
        var start = New("StartPoint", root.transform); var end = New("FinishPoint", root.transform);
        var t = root.AddComponent<TerrainTrack>();
        Set(t, "hillPoints", pts, "soilMesh", soil, "grassMesh", grass, "groundCollider", edge, "startPoint", start.transform, "finishPoint", end.transform);
        t.BuildTerrain();
        float H(float x) => t.GetHeight(x);
        float Tilt(float x) => Mathf.Atan2(H(x + .4f) - H(x - .4f), .8f) * Mathf.Rad2Deg;
        start.transform.localPosition = new Vector3(0, H(0) + 1.1f); end.transform.localPosition = new Vector3(finishX, H(finishX));
        Spawn(finish, root.transform, end.transform.localPosition);

        // coins: groups of (start x, count, extra height of the arc)
        var cg = New("Coins", root.transform).transform;
        for (int i = 0; i < coins.Length; i += 3)
            for (int k = 0; k < (int)coins[i + 1]; k++)
            { float x = coins[i] + k * 1.25f, arc = Mathf.Sin((k + .5f) / coins[i + 1] * Mathf.PI) * coins[i + 2]; Spawn(coin, cg, new Vector3(x, H(x) + 1.05f + arc)); }
        var fg = New("FuelCans", root.transform).transform; foreach (float x in cans) Spawn(fuelCan, fg, new Vector3(x, H(x) + 1.1f));
        var og = New("Obstacles", root.transform).transform;
        foreach (float x in rocks) Spawn(rock, og, new Vector3(x, H(x) + .16f * rockScale), Tilt(x), rockScale);
        foreach (float x in crates) for (int k = 0; k < 2; k++) Spawn(crate, og, new Vector3(x, H(x) + .42f + k * .68f), k == 0 ? Tilt(x) : 0);

        var sg = New("Scenery", root.transform).transform; var rnd = new System.Random(seed); int count = 0;
        for (float x = -6; x < pts[pts.Length - 1].x - 4; x += treeStep * (.6f + .8f * (float)rnd.NextDouble()), count++)
        {
            if (Mathf.Abs(x - finishX) < 4 || Mathf.Abs(Tilt(x)) > 34) continue;
            string s = count % 3 == 1 && theme == "Meadow" ? "Bush" : tree;
            var g = New(s, sg, new Vector3(x, H(x) - .25f)); g.transform.localScale = Vector3.one * (.75f + .5f * (float)rnd.NextDouble()); Rend(g, "Sprites/Scenery/" + s, s == "Bush" ? 1 : 0);
        }
        foreach (float x in new[] { 4.5f, finishX - 12 }) Rend(New("ArrowSign", sg, new Vector3(x, H(x) - .1f)), "Sprites/Scenery/ArrowSign", 1);
        return SavePrefab(root, "Prefabs/Tracks/" + name).GetComponent<TerrainTrack>();
    }

    static void Missions()
    {
        System.IO.Directory.CreateDirectory("Assets/Prefabs/Tracks");
        var m1 = Track("Track1_HillTraining", "Meadow", 220, Pts(-16, 14, -11, 6, -7, 1, -3, 0, 4, 0, 12, .4f, 20, 1.8f, 28, .6f, 38, 2.8f, 50, 1, 60, 3.2f, 70, 3.4f, 82, 1, 95, 3.6f, 106, 2, 118, 4.8f, 130, 3, 142, 5.2f, 155, 2.6f, 168, 4.6f, 180, 3.2f, 192, 4.8f, 205, 4, 220, 4, 242, 4, 248, 7, 254, 13),
            new[] { 9f, 5, 0, 24, 5, 0, 36, 5, .8f, 58, 6, 0, 78, 5, 0, 93, 5, .8f, 116, 5, 1, 137, 5, 0, 152, 5, 0, 176, 5, 0, 190, 5, .8f, 206, 6, 0 },
            new[] { 112f }, new[] { 46f, 103, 163 }, .6f, new[] { 72f, 148 }, "TreeRound", 6, 1);
        var m2 = Track("Track2_FuelChallenge", "Desert", 318, Pts(-16, 14, -11, 6, -7, 1, -3, 0, 4, 0, 14, 1, 24, 4.6f, 34, 2, 44, 6.6f, 54, 3, 62, 4, 72, 9, 82, 6, 92, 10.6f, 104, 5, 114, 8, 122, 6.5f, 132, 12, 144, 8, 154, 12, 164, 10, 176, 4.5f, 188, 8.6f, 198, 6, 208, 11, 220, 7, 230, 10, 240, 8.5f, 252, 14, 264, 9, 274, 12, 286, 8.5f, 296, 11, 306, 10, 318, 10, 340, 10, 346, 13, 352, 19),
            new[] { 10f, 5, 0, 30, 5, 0, 42, 4, 1, 70, 5, 1, 90, 5, 1.2f, 102, 5, 0, 130, 5, 1.2f, 152, 5, 1, 172, 6, 0, 196, 4, 0, 206, 5, 1, 236, 5, 0, 250, 5, 1.2f, 272, 5, .8f, 284, 4, 0, 303, 6, 0 },
            new[] { 56f, 110, 166, 222, 278 }, new[] { 36f, 85, 146, 200, 266 }, .68f, new[] { 61f, 119, 184, 243 }, "Cactus", 8, 2);
        var m3 = Track("Track3_MountainAdventure", "Mountain", 356, Pts(-16, 14, -11, 6, -7, 1, -3, 0, 4, 0, 12, 2, 20, 6.5f, 28, 5, 37, 11, 45, 9.5f, 54, 16, 62, 14, 70, 18.4f, 74, 20.2f, 78, 17.5f, 88, 15, 98, 20, 108, 27, 116, 25, 126, 32, 136, 27, 144, 29.5f, 148, 31.3f, 152, 28.2f, 164, 22, 176, 26, 186, 33, 194, 31, 204, 38, 214, 34, 222, 36.5f, 226, 38.3f, 230, 35, 244, 27, 256, 31, 266, 38, 274, 36, 284, 43, 294, 39, 304, 43, 312, 41, 322, 47, 334, 43, 346, 45, 356, 45, 380, 45, 386, 48, 392, 55),
            new[] { 8f, 5, 0, 24, 5, 0, 41, 4, 0, 52, 4, 1, 74, 6, 2.2f, 90, 5, 0, 106, 5, 1, 124, 4, 1, 146, 6, 2.4f, 162, 5, 0, 184, 5, 1, 202, 4, 1, 224, 6, 2.4f, 242, 5, 0, 264, 5, 1, 282, 4, 1, 302, 5, .8f, 320, 4, 1, 344, 6, 0 },
            new[] { 63f, 117, 178, 240, 296 }, new[] { 30f, 86, 137, 195, 275, 313 }, .72f, new[] { 47f, 171, 254, 338 }, "PineSnow", 7, 3);

        MissionConfig C(string file, string n, string diff, string obj, string theme, TerrainTrack t, float use, float can, int coinValue, int penalty)
        {
            string p = "Assets/Missions/" + file + ".asset"; AssetDatabase.DeleteAsset(p); var c = ScriptableObject.CreateInstance<MissionConfig>();
            c.missionName = n; c.difficulty = diff; c.objective = obj; c.trackPrefab = t; c.fuelUsePerSecond = use; c.fuelPerCan = can; c.coinValue = coinValue; c.obstaclePenalty = penalty;
            c.cardPicture = Spr("UI/Card" + theme); c.skySprite = Spr("Sprites/Backgrounds/" + theme + "_Sky"); c.farSprite = Spr("Sprites/Backgrounds/" + theme + "_Far"); c.nearSprite = Spr("Sprites/Backgrounds/" + theme + "_Near");
            AssetDatabase.CreateAsset(c, p); return c;
        }
        missions = new[] {
            C("Mission1_HillTraining", "Hill Training", "EASY", "Learn to drive. Collect coins and reach the finish flag.", "Meadow", m1, 1.5f, 50, 10, 5),
            C("Mission2_FuelChallenge", "Fuel Challenge", "MEDIUM", "Your tank drains fast! Grab fuel cans and reach the finish flag.", "Desert", m2, 8f, 45, 15, 10),
            C("Mission3_MountainAdventure", "Mountain Adventure", "HARD", "Climb steep peaks, balance the jeep over the jumps and reach the flag.", "Mountain", m3, 4f, 45, 20, 15) };
    }
}
