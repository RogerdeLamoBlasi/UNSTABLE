using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class RopeCoilGenerator : MonoBehaviour
{
    [Header("Tamaño de la bobina")]
    public float coilRadius = 0.4f;
    public float ropeRadius = 0.035f;
    public int turns = 3;

    [Header("Calidad")]
    public int segmentsPerTurn = 40;
    public int sides = 8;

    [ContextMenu("Generate Coil")]
    public void GenerateCoil()
    {
        Mesh mesh = new Mesh();
        mesh.name = "Generated Rope Coil";

        List<Vector3> path = new List<Vector3>();

        int segments = turns * segmentsPerTurn;

        // Crear la espiral
        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;
            float angle = t * turns * Mathf.PI * 2f;

            float radius = Mathf.Lerp(
                ropeRadius * 1.5f,
                coilRadius,
                t
            );

            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );

            path.Add(point);
        }

        // Añadir un pequeño extremo suelto
        Vector3 last = path[path.Count - 1];
        Vector3 previous = path[path.Count - 2];
        Vector3 direction = (last - previous).normalized;

        for (int i = 1; i <= 12; i++)
        {
            path.Add(last + direction * (0.25f * i / 12f));
        }

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        // Crear el grosor de la cuerda
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 tangent;

            if (i == 0)
                tangent = (path[1] - path[0]).normalized;
            else if (i == path.Count - 1)
                tangent = (path[i] - path[i - 1]).normalized;
            else
                tangent = (path[i + 1] - path[i - 1]).normalized;

            Vector3 side = Vector3.Cross(
                tangent,
                Vector3.up
            ).normalized;

            for (int j = 0; j < sides; j++)
            {
                float angle = j * Mathf.PI * 2f / sides;

                Vector3 offset =
                    Vector3.up * Mathf.Cos(angle) * ropeRadius +
                    side * Mathf.Sin(angle) * ropeRadius;

                vertices.Add(path[i] + offset);

                uvs.Add(new Vector2(
                    (float)j / sides,
                    (float)i / segments
                ));
            }
        }

        // Crear las caras
        for (int i = 0; i < path.Count - 1; i++)
        {
            for (int j = 0; j < sides; j++)
            {
                int current = i * sides + j;
                int next = i * sides + (j + 1) % sides;

                int nextRow = (i + 1) * sides + j;
                int nextRowNext = (i + 1) * sides + (j + 1) % sides;

                triangles.Add(current);
                triangles.Add(next);
                triangles.Add(nextRow);

                triangles.Add(next);
                triangles.Add(nextRowNext);
                triangles.Add(nextRow);
            }
        }

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.SetUVs(0, uvs);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        MeshFilter filter = GetComponent<MeshFilter>();

        Mesh oldMesh = filter.sharedMesh;
        filter.sharedMesh = mesh;

        if (oldMesh != null && oldMesh.name == "Generated Rope Coil")
        {
            if (Application.isPlaying)
                Destroy(oldMesh);
            else
                DestroyImmediate(oldMesh);
        }
    }
}