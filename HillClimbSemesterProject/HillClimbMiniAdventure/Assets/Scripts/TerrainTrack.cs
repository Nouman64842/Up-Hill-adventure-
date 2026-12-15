using System.Collections.Generic;
using UnityEngine;

/// Turns a list of hill points into smooth terrain (two meshes and an EdgeCollider2D).
/// Move the points in the Inspector of a track prefab to redesign a mission.
[ExecuteAlways]
public class TerrainTrack : MonoBehaviour
{
    [Header("Hill shape (x must increase)")]
    [SerializeField] private Vector2[] hillPoints;
    [SerializeField] private float pointSpacing = 0.4f;

    [Header("Look")]
    [SerializeField] private MeshFilter soilMesh;
    [SerializeField] private MeshFilter grassMesh;
    [SerializeField] private float soilDepth = 30f;
    [SerializeField] private float grassThickness = 0.9f;
    [SerializeField] private float soilTextureSize = 2.6f;

    [Header("Gameplay")]
    [SerializeField] private EdgeCollider2D groundCollider;
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform finishPoint;

    private bool needsRebuild;

    public Vector3 StartPosition => startPoint.position;
    public Vector3 FinishPosition => finishPoint.position;

    private void OnEnable() => BuildTerrain();
    private void OnValidate() => needsRebuild = true;

    private void Update()
    {
        if (needsRebuild) BuildTerrain();
    }

    /// Height of the ground at a horizontal position (smooth Hermite curve between the hill points).
    public float GetHeight(float x)
    {
        int i = 0;
        while (i < hillPoints.Length - 2 && x > hillPoints[i + 1].x) i++;

        Vector2 a = hillPoints[i], b = hillPoints[i + 1];
        float width = b.x - a.x;
        float t = Mathf.Clamp01((x - a.x) / width);
        float t2 = t * t, t3 = t2 * t;
        return (2f * t3 - 3f * t2 + 1f) * a.y + (t3 - 2f * t2 + t) * width * GetSlope(i)
             + (3f * t2 - 2f * t3) * b.y + (t3 - t2) * width * GetSlope(i + 1);
    }

    /// Slope at one hill point, taken from its two neighbours.
    private float GetSlope(int i)
    {
        if (i == 0 || i == hillPoints.Length - 1) return 0f;
        Vector2 change = hillPoints[i + 1] - hillPoints[i - 1];
        return change.y / change.x;
    }

    public void BuildTerrain()
    {
        needsRebuild = false;
        if (hillPoints == null || hillPoints.Length < 2 || groundCollider == null) return;

        List<Vector2> surface = new List<Vector2>();
        float endX = hillPoints[hillPoints.Length - 1].x;
        for (float x = hillPoints[0].x; x <= endX; x += pointSpacing)
            surface.Add(new Vector2(x, GetHeight(x)));

        groundCollider.SetPoints(surface);
        soilMesh.sharedMesh = CreateSoilMesh(surface);
        grassMesh.sharedMesh = CreateGrassMesh(surface);
    }

    private Mesh CreateSoilMesh(List<Vector2> surface)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        foreach (Vector2 top in surface)
        {
            Vector2 bottom = top + Vector2.down * soilDepth;
            vertices.Add(top);
            vertices.Add(bottom);
            uvs.Add(top / soilTextureSize);
            uvs.Add(bottom / soilTextureSize);
        }
        return CreateStrip("Soil", vertices, uvs);
    }

    private Mesh CreateGrassMesh(List<Vector2> surface)
    {
        List<Vector3> vertices = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        float length = 0f;
        for (int i = 0; i < surface.Count; i++)
        {
            if (i > 0) length += Vector2.Distance(surface[i - 1], surface[i]);
            vertices.Add(surface[i]);
            vertices.Add(surface[i] + Vector2.down * grassThickness);
            float u = length / (grassThickness * 2.67f);   // the grass texture is 2.67 times wider than high
            uvs.Add(new Vector2(u, 1f));
            uvs.Add(new Vector2(u, 0f));
        }
        return CreateStrip("Grass", vertices, uvs);
    }

    /// Joins pairs of top and bottom vertices into a strip of triangles.
    private static Mesh CreateStrip(string meshName, List<Vector3> vertices, List<Vector2> uvs)
    {
        List<int> triangles = new List<int>();
        List<Color> colors = new List<Color>();
        for (int i = 0; i < vertices.Count; i++) colors.Add(Color.white);
        for (int i = 0; i + 3 < vertices.Count; i += 2)
            triangles.AddRange(new[] { i, i + 2, i + 1, i + 2, i + 3, i + 1 });

        Mesh mesh = new Mesh { name = meshName, hideFlags = HideFlags.DontSave };
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetColors(colors);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateBounds();
        return mesh;
    }
}
