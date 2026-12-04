using System;
using System.IO;
using UnityEditor;
using UnityEngine;

internal static class BuildRoadAssets
{
    private const string AssetRoot = "Assets/RealRoads";
    private const float MetersPerTile = 2f;
    private const float CornerRadius = 3f;
    private const float QuarterCircleControl = 0.55228475f;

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
            CreatePrefab("autoroute", "highway", 4f, 149f / 768f, 621f / 768f, shader),
            CreatePrefab("route", "urban-road", 2f, 200f / 768f, 570f / 768f, shader, isCorner: true),
            CreatePrefab("autoroute", "highway", 4f, 149f / 768f, 621f / 768f, shader, isCorner: true)
        };
        var bundle = new AssetBundleBuild { assetBundleName = "realroads_surfaces", assetNames = prefabs };
        if (BuildPipeline.BuildAssetBundles(output, new[] { bundle },
                BuildAssetBundleOptions.ChunkBasedCompression, BuildTarget.StandaloneWindows64) == null)
            throw new InvalidOperationException("Could not build the Real Roads AssetBundle.");
    }

    private static string CreatePrefab(
        string modelName, string textureName, float width, float uMin, float uMax, Shader shader,
        bool isCorner = false)
    {
        var modelPath = $"{AssetRoot}/Models/{modelName}";
        var texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{AssetRoot}/Textures/{textureName}.png");
        var mesh = isCorner ? CreateCornerMesh(width) : CreateStraightMesh(modelPath, width);
        var prefabPath = modelPath + (isCorner ? "-corner" : "");

        var uv = mesh.uv;
        for (var i = 0; i < uv.Length; i++)
            uv[i].x = Mathf.Lerp(uMin, uMax, uv[i].x);
        mesh.uv = uv;
        mesh.RecalculateBounds();
        mesh.RecalculateNormals();
        mesh.RecalculateTangents();
        AssetDatabase.CreateAsset(mesh, prefabPath + ".asset");

        var material = new Material(shader) { mainTexture = texture };
        material.SetFloat("_Glossiness", 0.1f);
        AssetDatabase.CreateAsset(material, prefabPath + ".mat");

        var road = new GameObject(modelName);
        try
        {
            road.AddComponent<MeshFilter>().sharedMesh = mesh;
            road.AddComponent<MeshRenderer>().sharedMaterial = material;
            var assetPath = prefabPath + ".prefab";
            if (PrefabUtility.SaveAsPrefabAsset(road, assetPath) == null)
                throw new InvalidOperationException($"Could not save {assetPath}.");
            return assetPath;
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(road);
        }
    }

    private static Mesh CreateStraightMesh(string modelPath, float width)
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath + ".obj");
        var mesh = UnityEngine.Object.Instantiate(model.GetComponentInChildren<MeshFilter>().sharedMesh);
        var bounds = mesh.bounds;
        var vertices = mesh.vertices;
        for (var i = 0; i < vertices.Length; i++)
        {
            var vertex = vertices[i] - bounds.center;
            vertices[i] = new Vector3(
                (vertex.z / bounds.size.z + 0.5f) * MetersPerTile,
                vertices[i].y - bounds.min.y + 0.02f,
                -vertex.x / bounds.size.x * width * MetersPerTile);
        }
        mesh.vertices = vertices;
        return mesh;
    }

    private static Mesh CreateCornerMesh(float width)
    {
        const int segments = 24;
        var vertices = new Vector3[(segments + 1) * 2];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[segments * 6];
        for (var index = 0; index <= segments; index++)
        {
            var t = index / (float)segments;
            var s = 1f - t;
            var x = 3f * s * s * t * QuarterCircleControl + 3f * s * t * t + t * t * t;
            var z = 3f * s * t * t * (1f - QuarterCircleControl) + t * t * t;
            var first = index * 2;
            for (var side = 0; side < 2; side++)
            {
                var offset = (side - 0.5f) * width;
                var radius = CornerRadius - offset;
                vertices[first + side] = new Vector3(
                    radius * x * MetersPerTile, 0.02f, (offset + radius * z) * MetersPerTile);
                uv[first + side] = new Vector2(side, t);
            }
            if (index == segments)
                break;

            var triangle = index * 6;
            triangles[triangle] = first;
            triangles[triangle + 1] = first + 1;
            triangles[triangle + 2] = first + 2;
            triangles[triangle + 3] = first + 2;
            triangles[triangle + 4] = first + 1;
            triangles[triangle + 5] = first + 3;
        }
        return new Mesh { vertices = vertices, uv = uv, triangles = triangles };
    }
}
