using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PyramidGenerator : MonoBehaviour
{
    public float baseSize = 2f;
    public float height = 2f;

    void Start()
    {
        Mesh mesh = new Mesh();
        GetComponent<MeshFilter>().mesh = mesh;

        float half = baseSize / 2f;

        // 5 vertices: 4 base corners + 1 top peak
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-half, 0, -half), // 0: Bottom-Left
            new Vector3( half, 0, -half), // 1: Bottom-Right
            new Vector3( half, 0,  half), // 2: Top-Right
            new Vector3(-half, 0,  half), // 3: Top-Left
            new Vector3(    0, height, 0) // 4: Peak
        };

        // Clockwise winding order for outward-facing normals
        int[] triangles = new int[]
        {
            // Base (2 triangles)
            0, 1, 2,
            0, 2, 3,
            // 4 Side faces
            0, 4, 1, // Front
            1, 4, 2, // Right
            2, 4, 3, // Back
            3, 4, 0  // Left
        };

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
    }
}
