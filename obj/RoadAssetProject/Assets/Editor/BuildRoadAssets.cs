using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class BuildRoadAssets
{
    private const string AssetRoot = "Assets/RealRoads";
    private const float MetersPerTile = 2f;

    public static void Build()
    {
        var output = Environment.GetEnvironmentVariable("REALROADS_BUNDLE_OUTPUT");
        Directory.CreateDirectory(output);

        var shader = Shader.Find("Standard");
        if (shader == null)
            throw new InvalidOperationException("Unity's Standard shader is unavailable.");

        var prefabs = new[]
        {
            CreatePrefab("route", "urban-road", 2f, 200f / 768f, 570f / 768f, shader),
            CreatePrefab("autoroute", "highway", 4f, 149f / 768f, 621f / 768f, shader)
        };
        var bundle = new AssetBundleBuild { assetBundleName = "realroads_surfaces", assetNames = prefabs };
        if (BuildPipeline.BuildAssetBundles(output, new[] { bundle },
                BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64) == null)
            throw new InvalidOperationException("Could not build the Real Roads AssetBundle.");
    }

    private static string CreatePrefab(
        string modelName, string textureName, float width, float uMin, float uMax, Shader shader)
    {
        var modelPath = $"{AssetRoot}/Models/{modelName}";
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath + ".obj");
        var sourceMesh = model.GetComponentInChildren<MeshFilter>().sharedMesh;
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{AssetRoot}/Textures/{textureName}.png");

        var mesh = UnityEngine.Object.Instantiate(sourceMesh);
        var bounds = mesh.bounds;
        var vertices = mesh.vertices;
        for (var i = 0; i < vertices.Length; i++)
        {
            var vertex = vertices[i] - bounds.center;
            // Road lane curves run from x=0 to x=1, with their width centred on z=0.
            vertices[i] = new Vector3(
                (vertex.z / bounds.size.z + 0.5f) * MetersPerTile,
                vertices[i].y - bounds.min.y + 0.02f,
                -vertex.x / bounds.size.x * width * MetersPerTile);
        }
        mesh.vertices = vertices;
        var uv = mesh.uv;
        for (var i = 0; i < uv.Length; i++)
            uv[i].x = Mathf.Lerp(uMin, uMax, uv[i].x);
        mesh.uv = uv;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        AssetDatabase.CreateAsset(mesh, modelPath + ".asset");

        var material = new Material(shader) { mainTexture = texture };
        material.SetFloat("_Glossiness", 0.1f);
        AssetDatabase.CreateAsset(material, modelPath + ".mat");

        var road = new GameObject(modelName);
        try
        {
            road.AddComponent<MeshFilter>().sharedMesh = mesh;
            road.AddComponent<MeshRenderer>().sharedMaterial = material;
            var prefabPath = modelPath + ".prefab";
            if (PrefabUtility.SaveAsPrefabAsset(road, prefabPath) == null)
                throw new InvalidOperationException($"Could not save {prefabPath}.");
            return prefabPath;
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(road);
        }
    }
}
