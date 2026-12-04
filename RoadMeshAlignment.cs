using System.Collections.Generic;
using HarmonyLib;
using Mafi;
using Mafi.Core;
using Mafi.Core.Roads;
using Mafi.Unity;
using Mafi.Unity.Roads;
using UnityEngine;

namespace RealRoads
{
    internal sealed class RealRoadGraphics : RoadEntityProtoBase.Gfx
    {
        public RelTile3f MeshOffset { get; }
        public bool IsTerrainAccess { get; }
        public bool IsIntersection { get; }

        public RealRoadGraphics(RoadEntityProtoBase.Gfx graphics, RelTile3f meshOffset,
            bool isTerrainAccess, bool isIntersection = false)
            : base(graphics.PrefabPath, graphics.Categories, RelTile3f.Zero,
                graphics.YawForGeneratedIcon, false)
        {
            MeshOffset = meshOffset;
            IsTerrainAccess = isTerrainAccess;
            IsIntersection = isIntersection;
        }
    }

    [HarmonyPatch(typeof(RoadsModelFactory), nameof(RoadsModelFactory.Create), typeof(RoadEntityProtoBase))]
    internal static class RoadMeshAlignment
    {
        private static void Postfix(RoadEntityProtoBase __0, GameObject __result)
        {
            if (!(__0.Graphics is RealRoadGraphics graphics) || __result == null)
                return;

            // The bundled road prefab has its surface mesh on the root.
            // Leave the root and its placement collider at the layout origin.
            var filter = __result.GetComponent<MeshFilter>();
            var renderer = __result.GetComponent<MeshRenderer>();
            if (filter == null || filter.sharedMesh == null || renderer == null)
                return;

            var surface = new GameObject("Road surface");
            surface.layer = __result.layer;
            surface.transform.SetParent(__result.transform, false);
            // TryCreateProto already converts lane positions to entity space.
            // The model root is at the layout centre in that same space.
            var layoutCenter = __0.Layout.GetCenter(TileTransform.Identity);
            surface.transform.localPosition = graphics.MeshOffset.ToVector3() - layoutCenter.ToVector3();
            surface.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
            var surfaceRenderer = surface.AddComponent<MeshRenderer>();
            surfaceRenderer.sharedMaterials = renderer.sharedMaterials;
            surfaceRenderer.shadowCastingMode = renderer.shadowCastingMode;
            surfaceRenderer.receiveShadows = renderer.receiveShadows;
            if (graphics.IsIntersection)
            {
                var mesh = CreateIntersectionSurface(__0);
                surface.transform.localPosition = Vector3.zero;
                surface.GetComponent<MeshFilter>().sharedMesh = mesh;
                surface.AddComponent<RoadArrowResources>().Mesh = mesh;
            }
            // Selection follows the thin surface instead of the full vehicle-clearance volume.
            foreach (var collider in __result.GetComponentsInChildren<Collider>())
                collider.enabled = false;
            var selection = surface.AddComponent<BoxCollider>();
            var bounds = surface.GetComponent<MeshFilter>().sharedMesh.bounds;
            selection.center = new Vector3(bounds.center.x, 0.01f, bounds.center.z);
            selection.size = new Vector3(bounds.size.x, 0.04f, bounds.size.z);
            if (graphics.IsTerrainAccess)
                AddAccessArrow(surface.transform, surfaceRenderer.sharedMaterial, bounds.size.z);
            renderer.enabled = false;
            filter.sharedMesh = null;
        }

        private static Mesh CreateIntersectionSurface(RoadEntityProtoBase proto)
        {
            var vertices = new List<Vector3>();
            var uv = new List<Vector2>();
            var triangles = new List<int>();
            var center = proto.Layout.GetCenter(TileTransform.Identity).ToVector3();
            foreach (var tile in proto.Layout.LayoutTiles)
            {
                var tilePosition = proto.Layout.TransformRelative(tile.Coord, TileTransform.Identity);
                var origin = new Vector3(tilePosition.X * 2f, 0.03f, tilePosition.Y * 2f) - center;
                var first = vertices.Count;
                vertices.Add(origin);
                vertices.Add(origin + new Vector3(0, 0, 2));
                vertices.Add(origin + new Vector3(2, 0, 2));
                vertices.Add(origin + new Vector3(2, 0, 0));
                // Sample asphalt away from the straight prefab's lane markings.
                uv.Add(new Vector2(0.35f, 0.32f));
                uv.Add(new Vector2(0.35f, 0.42f));
                uv.Add(new Vector2(0.45f, 0.42f));
                uv.Add(new Vector2(0.45f, 0.32f));
                triangles.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(vertices);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(triangles, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void AddAccessArrow(Transform parent, Material material, float width)
        {
            var arrow = new GameObject("Terrain access arrow");
            arrow.layer = parent.gameObject.layer;
            arrow.transform.SetParent(parent, false);
            var halfWidth = Mathf.Min(width * 0.35f, 1.2f);
            var mesh = new Mesh
            {
                vertices = new[]
                {
                    new Vector3(-0.7f, 0.06f, 0),
                    new Vector3(0.35f, 0.06f, halfWidth),
                    new Vector3(0.35f, 0.06f, halfWidth * 0.35f),
                    new Vector3(1.3f, 0.06f, halfWidth * 0.35f),
                    new Vector3(1.3f, 0.06f, -halfWidth * 0.35f),
                    new Vector3(0.35f, 0.06f, -halfWidth * 0.35f),
                    new Vector3(0.35f, 0.06f, -halfWidth)
                },
                triangles = new[] { 0, 1, 2, 0, 2, 5, 0, 5, 6, 2, 3, 4, 2, 4, 5 }
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            var paint = new Material(material);
            paint.mainTexture = null;
            paint.color = Color.yellow;
            arrow.AddComponent<MeshFilter>().sharedMesh = mesh;
            arrow.AddComponent<MeshRenderer>().sharedMaterial = paint;
            var resources = arrow.AddComponent<RoadArrowResources>();
            resources.Mesh = mesh;
            resources.Material = paint;
        }
    }

    public sealed class RoadArrowResources : MonoBehaviour
    {
        internal Mesh Mesh;
        internal Material Material;

        private void OnDestroy()
        {
            Destroy(Mesh);
            Destroy(Material);
        }
    }
}
