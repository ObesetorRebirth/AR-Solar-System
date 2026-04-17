using UnityEngine;

/// <summary>
/// Creates a visual ring around a planet using a procedural mesh.
/// Attach to an empty child GameObject of your planet.
/// No external assets needed — pure code.
/// 
/// Usage: Add this script to an empty child object of Jupiter.
/// It will generate a flat ring mesh around the parent planet.
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PlanetRing : MonoBehaviour
{
    [Header("Ring Dimensions")]
    public float innerRadius = 0.09f;
    public float outerRadius = 0.14f;
    public int segments = 64;

    [Header("Appearance")]
    public Color ringColor = new Color(0.8f, 0.7f, 0.5f, 0.6f);

    void Start()
    {
        GenerateRingMesh();
        ApplyMaterial();
    }

    void GenerateRingMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "PlanetRing";

        Vector3[] vertices = new Vector3[segments * 2];
        int[] triangles = new int[segments * 6];
        Vector2[] uvs = new Vector2[segments * 2];

        for (int i = 0; i < segments; i++)
        {
            float angle = (float)i / segments * Mathf.PI * 2f;
            float cos = Mathf.Cos(angle);
            float sin = Mathf.Sin(angle);

            vertices[i * 2] = new Vector3(cos * innerRadius, 0f, sin * innerRadius);
            vertices[i * 2 + 1] = new Vector3(cos * outerRadius, 0f, sin * outerRadius);

            uvs[i * 2] = new Vector2(0f, (float)i / segments);
            uvs[i * 2 + 1] = new Vector2(1f, (float)i / segments);

            int next = (i + 1) % segments;
            int idx = i * 6;
            triangles[idx] = i * 2;
            triangles[idx + 1] = next * 2;
            triangles[idx + 2] = i * 2 + 1;
            triangles[idx + 3] = next * 2;
            triangles[idx + 4] = next * 2 + 1;
            triangles[idx + 5] = i * 2 + 1;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();

        GetComponent<MeshFilter>().mesh = mesh;
    }

    void ApplyMaterial()
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = ringColor;

        // Make ring semi-transparent
        mat.SetFloat("_Mode", 3); // Transparent mode
        mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_ALPHABLEND_ON");
        mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        mat.renderQueue = 3000;

        GetComponent<MeshRenderer>().material = mat;
    }
}
