using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CreateCone : MonoBehaviour
{
    [SerializeField] private float height = 0.5f;
    [SerializeField] private float radius = 0.25f;
    [SerializeField] private int segments = 16;

    private void OnEnable()
    {
        GenerateCone();
    }

    private void OnValidate()
    {
        GenerateCone();
    }

    private void GenerateCone()
    {
        Mesh mesh = new Mesh();
        mesh.name = "ProceduralCone";

        int segs = Mathf.Max(3, segments);
        Vector3[] vertices = new Vector3[segs + 2];
        int[] triangles = new int[segs * 6];

        vertices[0] = new Vector3(0f, height, 0f); // Apex
        vertices[segs + 1] = Vector3.zero;          // Base center

        for (int i = 0; i < segs; i++)
        {
            float angle = i * 2f * Mathf.PI / segs;
            vertices[i + 1] = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
        }

        int t = 0;
        for (int i = 0; i < segs; i++)
        {
            int next = (i + 1) % segs + 1;

            // Outward-facing side triangle
            triangles[t++] = 0;
            triangles[t++] = next;
            triangles[t++] = i + 1;

            // Bottom cap triangle
            triangles[t++] = segs + 1;
            triangles[t++] = i + 1;
            triangles[t++] = next;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}