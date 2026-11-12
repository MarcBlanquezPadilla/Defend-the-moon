using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Calcula normales suavizadas (promedio por posicion) y las guarda en el canal UV4 (TEXCOORD3).
/// Evita que la silueta se parta en las aristas duras (cubos, objetos low poly).
/// Ponlo en el objeto y activa "Usar normales suavizadas" en el material del contorno.
/// </summary>
public class SmoothNormalsBaker : MonoBehaviour
{
    private void Awake()
    {
        foreach (var mf in GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh != null)
                Bake(mf.mesh); // .mesh crea una copia propia para no tocar el asset
        }

        foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (smr.sharedMesh == null) continue;
            var copy = Instantiate(smr.sharedMesh);
            Bake(copy);
            smr.sharedMesh = copy;
        }
    }

    private static void Bake(Mesh mesh)
    {
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        if (normals.Length != vertices.Length) return;

        // Suma de normales de todos los vertices que comparten posicion
        var sums = new Dictionary<Vector3, Vector3>();
        for (int i = 0; i < vertices.Length; i++)
        {
            sums.TryGetValue(vertices[i], out Vector3 acc);
            sums[vertices[i]] = acc + normals[i];
        }

        var smooth = new List<Vector3>(vertices.Length);
        for (int i = 0; i < vertices.Length; i++)
            smooth.Add(sums[vertices[i]].normalized);

        mesh.SetUVs(3, smooth);
    }
}
