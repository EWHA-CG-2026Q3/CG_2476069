using UnityEngine;

/// <summary>Tube surface sampled along a straight stem and rounded hook; all vertices and UVs are generated in code.</summary>
[ExecuteAlways, RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public sealed class ChristmasCurvedCandyCane : MonoBehaviour
{
    [Range(6, 48)] public int radialSegments = 12;
    [Range(12, 128)] public int curveSegments = 48;
    [Min(.01f)] public float tubeRadius = .055f;
    public float stemHeight = .75f;
    public float hookRadius = .23f;
    public Material material;
    private Mesh generated;

    private void OnEnable() => Rebuild();
    private void OnValidate() { if (radialSegments < 3) radialSegments = 3; Rebuild(); }
    public void Rebuild()
    {
        if (generated != null) { if (Application.isPlaying) Destroy(generated); else DestroyImmediate(generated); }
        int rings = curveSegments + 1;
        var verts = new Vector3[rings * radialSegments];
        var uvs = new Vector2[verts.Length];
        var tris = new int[curveSegments * radialSegments * 6];
        for (int i = 0; i < rings; i++)
        {
            float t = (float)i / curveSegments;
            Vector3 center, tangent;
            if (t < .62f)
            {
                float u = t / .62f;
                center = new Vector3(0, stemHeight * u, 0); tangent = Vector3.up;
            }
            else
            {
                float u = (t - .62f) / .38f;
                float a = Mathf.PI - u * Mathf.PI;
                center = new Vector3(hookRadius + hookRadius * Mathf.Cos(a), stemHeight + hookRadius * Mathf.Sin(a), 0);
                tangent = new Vector3(Mathf.Sin(a), -Mathf.Cos(a), 0).normalized;
            }
            Vector3 side = Vector3.Cross(tangent, Vector3.forward).normalized;
            if (side.sqrMagnitude < .1f) side = Vector3.right;
            Vector3 binormal = Vector3.Cross(tangent, side).normalized;
            for (int j = 0; j < radialSegments; j++)
            {
                float a = j * Mathf.PI * 2f / radialSegments;
                Vector3 n = side * Mathf.Cos(a) + binormal * Mathf.Sin(a);
                int k = i * radialSegments + j;
                verts[k] = center + n * tubeRadius;
                uvs[k] = new Vector2((float)j / radialSegments, t * 6f);
            }
        }
        int p = 0;
        for (int i = 0; i < curveSegments; i++) for (int j = 0; j < radialSegments; j++)
        {
            int n = (j + 1) % radialSegments, a = i * radialSegments + j, b = i * radialSegments + n, c = (i + 1) * radialSegments + n, d = (i + 1) * radialSegments + j;
            tris[p++] = a; tris[p++] = d; tris[p++] = b; tris[p++] = b; tris[p++] = d; tris[p++] = c;
        }
        generated = new Mesh { name = "CandyCane_Curved_Tube_Mesh" };
        generated.vertices = verts; generated.uv = uvs; generated.triangles = tris;
        generated.RecalculateNormals(); generated.RecalculateTangents(); generated.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = generated;
        if (material != null) GetComponent<MeshRenderer>().sharedMaterial = material;
    }
}
