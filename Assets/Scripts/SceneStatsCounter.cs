using System.Collections.Generic;
using UnityEngine;

public class SceneStatsCounter : MonoBehaviour
{
    public int ActiveObjects { get; private set; }
    public int ActiveRenderers { get; private set; }
    public int ActiveColliders { get; private set; }
    public long Triangles { get; private set; }
    public long Vertices { get; private set; }
    public long ApproxTextureMemoryBytes { get; private set; }

    public void Refresh()
    {
        CountObjects();
        CountMeshStats();
        CountTextureMemory();
    }

    private void CountObjects()
    {
        ActiveObjects = FindObjectsByType<GameObject>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        ).Length;

        ActiveRenderers = FindObjectsByType<Renderer>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        ).Length;

        ActiveColliders = FindObjectsByType<Collider>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        ).Length;
    }

    private void CountMeshStats()
    {
        Triangles = 0;
        Vertices = 0;

        MeshFilter[] meshFilters = FindObjectsByType<MeshFilter>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );

        foreach (MeshFilter meshFilter in meshFilters)
        {
            Mesh mesh = meshFilter.sharedMesh;

            if (mesh == null)
                continue;

            Vertices += mesh.vertexCount;
            Triangles += mesh.triangles.Length / 3;
        }
    }

    private void CountTextureMemory()
    {
        ApproxTextureMemoryBytes = 0;

        HashSet<Texture> uniqueTextures = new HashSet<Texture>();

        Renderer[] renderers = FindObjectsByType<Renderer>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
        );

        foreach (Renderer renderer in renderers)
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material == null)
                    continue;

                AddTextureIfExists(material, "_BaseMap", uniqueTextures);
                AddTextureIfExists(material, "_MainTex", uniqueTextures);
                AddTextureIfExists(material, "_BumpMap", uniqueTextures);
                AddTextureIfExists(material, "_EmissionMap", uniqueTextures);
                AddTextureIfExists(material, "_MetallicGlossMap", uniqueTextures);
            }
        }

        foreach (Texture texture in uniqueTextures)
        {
            ApproxTextureMemoryBytes += UnityEngine.Profiling.Profiler.GetRuntimeMemorySizeLong(texture);
        }
    }

    private static void AddTextureIfExists(Material material, string propertyName, HashSet<Texture> textures)
    {
        if (!material.HasProperty(propertyName))
            return;

        Texture texture = material.GetTexture(propertyName);

        if (texture != null)
            textures.Add(texture);
    }

    public string GetFormattedTextureMemory()
    {
        float megabytes = ApproxTextureMemoryBytes / (1024f * 1024f);
        return megabytes.ToString("F2") + " MB";
    }
}
