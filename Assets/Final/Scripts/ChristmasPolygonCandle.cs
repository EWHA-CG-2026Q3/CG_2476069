using UnityEngine;

/// <summary>Code generated, flat shaded polygon pillar with explicit UVs and tangents.</summary>
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class ChristmasPolygonCandle : MonoBehaviour
{
    [Range(3, 32)] public int sides = 8;
    [Min(0.05f)] public float height = 0.55f;
    [Min(0.02f)] public float radius = 0.13f;
    public Material material;
    private Mesh generated;
    private int oldSides;
    private float oldHeight, oldRadius;

    private void OnEnable() => Rebuild();
    private void OnValidate()
    {
        sides = Mathf.Max(3, sides);
        if (oldSides != sides || !Mathf.Approximately(oldHeight, height) || !Mathf.Approximately(oldRadius, radius)) Rebuild();
    }

    public void Rebuild()
    {
        oldSides = sides; oldHeight = height; oldRadius = radius;
        var mf = GetComponent<MeshFilter>();
        if (generated != null)
        {
            if (Application.isPlaying) Destroy(generated); else DestroyImmediate(generated);
        }
        generated = new Mesh { name = "Candle_Faceted_UV_Mesh" };
        var v = new System.Collections.Generic.List<Vector3>();
        var uv = new System.Collections.Generic.List<Vector2>();
        var tri = new System.Collections.Generic.List<int>();
        for (int i = 0; i < sides; i++)
        {
            float a0 = i * Mathf.PI * 2f / sides, a1 = (i + 1) * Mathf.PI * 2f / sides;
            int s = v.Count;
            v.Add(new Vector3(Mathf.Cos(a0) * radius, 0, Mathf.Sin(a0) * radius));
            v.Add(new Vector3(Mathf.Cos(a1) * radius, 0, Mathf.Sin(a1) * radius));
            v.Add(new Vector3(Mathf.Cos(a1) * radius, height, Mathf.Sin(a1) * radius));
            v.Add(new Vector3(Mathf.Cos(a0) * radius, height, Mathf.Sin(a0) * radius));
            uv.Add(new Vector2((float)i / sides, 0)); uv.Add(new Vector2((float)(i + 1) / sides, 0));
            uv.Add(new Vector2((float)(i + 1) / sides, 1)); uv.Add(new Vector2((float)i / sides, 1));
            tri.AddRange(new[] { s, s + 2, s + 1, s, s + 3, s + 2 });
        }
        int bottomCenter = v.Count; v.Add(Vector3.zero); uv.Add(new Vector2(.5f, .5f));
        int topCenter = v.Count; v.Add(new Vector3(0, height, 0)); uv.Add(new Vector2(.5f, .5f));
        int bottomStart = v.Count;
        for (int i = 0; i < sides; i++) { float a = i * Mathf.PI * 2f / sides; v.Add(new Vector3(Mathf.Cos(a) * radius, 0, Mathf.Sin(a) * radius)); uv.Add(new Vector2(.5f + Mathf.Cos(a) * .5f, .5f + Mathf.Sin(a) * .5f)); }
        int topStart = v.Count;
        for (int i = 0; i < sides; i++) { float a = i * Mathf.PI * 2f / sides; v.Add(new Vector3(Mathf.Cos(a) * radius, height, Mathf.Sin(a) * radius)); uv.Add(new Vector2(.5f + Mathf.Cos(a) * .5f, .5f + Mathf.Sin(a) * .5f)); }
        for (int i = 0; i < sides; i++)
        {
            int n = (i + 1) % sides;
            tri.AddRange(new[] { bottomCenter, bottomStart + n, bottomStart + i, topCenter, topStart + i, topStart + n });
        }
        generated.SetVertices(v); generated.SetUVs(0, uv); generated.SetTriangles(tri, 0);
        generated.RecalculateNormals(); generated.RecalculateTangents(); generated.RecalculateBounds();
        mf.sharedMesh = generated;
        if (material != null) GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}
