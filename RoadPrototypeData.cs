using System;
using System.Collections.Generic;
using System.Linq;
using Mafi;
using Mafi.Base;
using Mafi.Base.Prototypes.Trains;
using Mafi.Collections.ImmutableCollections;
using Mafi.Curves;
using Mafi.Core;
using Mafi.Core.Economy;
using Mafi.Core.Entities.Dynamic;
using Mafi.Core.Entities.Static;
using Mafi.Core.Entities.Static.Layout;
using Mafi.Core.Maintenance;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;
using Mafi.Core.Research;
using Mafi.Core.Roads;
using Mafi.Core.Terrain;

namespace RealRoads
{
    internal sealed class RoadPrototypeData : IModData
    {
        private static readonly StaticEntityProto.ID UrbanRoadId = new StaticEntityProto.ID("realroads_urban");
        private static readonly StaticEntityProto.ID HighwayId = new StaticEntityProto.ID("realroads_highway");
        private static readonly StaticEntityProto.ID UrbanCornerId = new StaticEntityProto.ID("realroads_urban_corner");
        private static readonly StaticEntityProto.ID HighwayCornerId = new StaticEntityProto.ID("realroads_highway_corner");
        private static readonly StaticEntityProto.ID UrbanAccessId = new StaticEntityProto.ID("realroads_urban_access");
        private static readonly StaticEntityProto.ID HighwayAccessId = new StaticEntityProto.ID("realroads_highway_access");
        private static readonly StaticEntityProto.ID UrbanTeeId = new StaticEntityProto.ID("realroads_urban_tee");
        private static readonly StaticEntityProto.ID UrbanCrossId = new StaticEntityProto.ID("realroads_urban_cross");
        private static readonly StaticEntityProto.ID HighwayTeeId = new StaticEntityProto.ID("realroads_highway_tee");
        private static readonly StaticEntityProto.ID HighwayCrossId = new StaticEntityProto.ID("realroads_highway_cross");
        private static readonly ToolbarCategoryProto.ID RoadsCategoryId = new ToolbarCategoryProto.ID("RealRoads.Roads");
        private const double CornerRadius = 3.0;
        private const double QuarterCircleControl = 0.5522847498307936;
        // The largest stock truck uses a five-tile clearance square centred on the connection tile.
        private const int TerrainApproachDistance = 3;
        private static readonly ResearchNodeProto.ID RoadConstructionResearchId =
            new ResearchNodeProto.ID("realroads_road_construction");

        private static readonly RoadLaneType BasicLane =
            RoadLaneType.MaskAllowAll | RoadLaneType.BasicLaneFlag;
        private static readonly CubicBezierCurve2f FlatHeight = Curve(
            (0.0, 0.0),
            (0.25, 0.0),
            (0.75, 0.0),
            (1.0, 0.0));

        public void RegisterData(ProtoRegistrator registrator)
        {
            var database = registrator.PrototypesDb;
            var roadsCategory = database.Add(new ToolbarCategoryProto(
                RoadsCategoryId,
                Proto.CreateStr(RoadsCategoryId, "Roads / Routes", "Build roads and highways.", "RealRoads"),
                order: 90f,
                iconPath: "Assets/RealRoads/Icons/road-construction.png"));
            var toolbarEntries = ImmutableArray.Create(
                new ToolbarEntryData(roadsCategory, doesNotUnlock: false, order: 0));
            var urbanOffsets = new[] { -0.5, 0.5 };
            var highwayOffsets = new[] { -1.5, -0.5, 0.5, 1.5 };

            var urbanRoad = CreateRoad(
                registrator,
                UrbanRoadId,
                "Urban road / Route urbaine",
                "A two-lane road for local traffic. / Une route à deux voies pour la circulation locale.",
                CreateLanes(urbanOffsets, StraightCurve),
                maxSpeedTilesPerTick: 1.4,
                CreateGraphics(toolbarEntries, "Assets/RealRoads/Models/route.prefab"));
            var highway = CreateRoad(
                registrator,
                HighwayId,
                "Highway / Autoroute",
                "A four-lane road for faster traffic. / Une route à quatre voies pour une circulation plus rapide.",
                CreateLanes(highwayOffsets, StraightCurve),
                maxSpeedTilesPerTick: 2.8,
                CreateGraphics(toolbarEntries, "Assets/RealRoads/Models/autoroute.prefab"));

            database.Add(urbanRoad, lockOnInit: true);
            database.Add(highway, lockOnInit: true);
            database.Add(CreateRoad(
                registrator, UrbanAccessId,
                "Urban road access / Accès à la route urbaine",
                "Connect the road to open terrain. / Relie la route au terrain libre.",
                CreateLanes(urbanOffsets, StraightCurve, terrainAccess: true),
                maxSpeedTilesPerTick: 1.4,
                CreateGraphics(toolbarEntries, "Assets/RealRoads/Models/route.prefab"),
                terrainOffsets: urbanOffsets), lockOnInit: true);
            database.Add(CreateRoad(
                registrator, HighwayAccessId,
                "Highway access / Accès à l’autoroute",
                "Connect the highway to open terrain. / Relie l’autoroute au terrain libre.",
                CreateLanes(highwayOffsets, StraightCurve, terrainAccess: true),
                maxSpeedTilesPerTick: 2.8,
                CreateGraphics(toolbarEntries, "Assets/RealRoads/Models/autoroute.prefab"),
                terrainOffsets: highwayOffsets), lockOnInit: true);
            database.Add(CreateRoad(
                registrator,
                UrbanCornerId,
                "Urban road bend / Virage de route urbaine",
                "A 90-degree bend for a two-lane road. / Un virage à 90 degrés pour une route à deux voies.",
                CreateLanes(urbanOffsets, CornerCurve),
                maxSpeedTilesPerTick: 1.4,
                CreateGraphics(toolbarEntries, "Assets/RealRoads/Models/route-corner.prefab")), lockOnInit: true);
            database.Add(CreateRoad(
                registrator,
                HighwayCornerId,
                "Highway bend / Virage d’autoroute",
                "A 90-degree bend for a four-lane road. / Un virage à 90 degrés pour une route à quatre voies.",
                CreateLanes(highwayOffsets, CornerCurve),
                maxSpeedTilesPerTick: 2.8,
                CreateGraphics(toolbarEntries, "Assets/RealRoads/Models/autoroute-corner.prefab")), lockOnInit: true);

            RegisterIntersection(registrator, UrbanTeeId, "Urban T-junction / Carrefour urbain en T",
                urbanOffsets, new[] { 0, 1, 2 }, toolbarEntries);
            RegisterIntersection(registrator, UrbanCrossId, "Urban crossroads / Carrefour urbain en croix",
                urbanOffsets, new[] { 0, 1, 2, 3 }, toolbarEntries);
            RegisterIntersection(registrator, HighwayTeeId, "Highway T-junction / Carrefour autoroutier en T",
                highwayOffsets, new[] { 0, 1, 2 }, toolbarEntries);
            RegisterIntersection(registrator, HighwayCrossId, "Highway crossroads / Carrefour autoroutier en croix",
                highwayOffsets, new[] { 0, 1, 2, 3 }, toolbarEntries);

            var concreteResearch = database.GetOrThrow<ResearchNodeProto>(Ids.Research.ConcreteAdvanced);
            var customSurfacesResearch = database.GetOrThrow<ResearchNodeProto>(Ids.Research.CustomSurfaces);
            var retainingWallsResearch = database.GetOrThrow<ResearchNodeProto>(Ids.Research.RetainingWalls);
            registrator.ResearchNodeProtoBuilder
                .Start(
                    "Road construction / Construction routière",
                    RoadConstructionResearchId,
                    costMonths: 6,
                    translationComment: "Unlocks urban roads and highways.")
                .Description(
                    "Unlocks straight roads, bends and terrain access pieces in the Roads construction menu. / Débloque les lignes droites, les virages et les accès au terrain dans le menu Routes.",
                    "RealRoads")
                .AddIcon("Assets/RealRoads/Icons/road-construction.png")
                .AddIcon("Assets/RealRoads/Textures/urban-road.png")
                .AddIcon("Assets/RealRoads/Icons/highway.png")
                .AddParents(concreteResearch)
                .AddLayoutEntityToUnlock(UrbanRoadId, hideInUi: false)
                .AddLayoutEntityToUnlock(HighwayId, hideInUi: false)
                .AddLayoutEntityToUnlock(UrbanCornerId, hideInUi: false)
                .AddLayoutEntityToUnlock(HighwayCornerId, hideInUi: false)
                .AddLayoutEntityToUnlock(UrbanAccessId, hideInUi: false)
                .AddLayoutEntityToUnlock(HighwayAccessId, hideInUi: false)
                .AddLayoutEntityToUnlock(UrbanTeeId, hideInUi: false)
                .AddLayoutEntityToUnlock(UrbanCrossId, hideInUi: false)
                .AddLayoutEntityToUnlock(HighwayTeeId, hideInUi: false)
                .AddLayoutEntityToUnlock(HighwayCrossId, hideInUi: false)
                .SetGridPosition(FindResearchPosition(
                    database,
                    customSurfacesResearch,
                    retainingWallsResearch))
                .BuildAndAdd();
        }

        private static RoadEntityProtoBase.Gfx CreateGraphics(
            ImmutableArray<ToolbarEntryData> toolbarEntries,
            string prefabPath)
        {
            return new RoadEntityProtoBase.Gfx(
                prefabPath: prefabPath,
                categories: toolbarEntries,
                prefabOrigin: RelTile3f.Zero,
                yawForGeneratedIcon: null,
                useInstancedRendering: false);
        }

        private static RoadEntityProtoBase CreateRoad(
            ProtoRegistrator registrator,
            StaticEntityProto.ID id,
            string name,
            string description,
            ImmutableArray<RoadLaneSpec> lanes,
            double maxSpeedTilesPerTick,
            RoadEntityProtoBase.Gfx graphics,
            double[] terrainOffsets = null,
            bool isIntersection = false,
            bool isHighwayIntersection = false)
        {
            var strings = Proto.CreateStr(id, name, description, "RealRoads");
            if (!RoadEntityProto.TryCreateProto(
                    id,
                    strings,
                    lanes,
                    graphics,
                    new EntityLayoutParser(registrator.PrototypesDb),
                    out var generated,
                    out var error,
                    segmentsPer10Tiles: 8))
            {
                throw new InvalidOperationException("Could not create road prototype '" + id + "': " + error);
            }

            var isHighway = lanes.Length == 4 || isHighwayIntersection;
            var costMultiplier = isHighway ? 2 : 1;
            var constructionCost =
                AssetValue.FromProductId(Ids.Products.ConcreteSlab, 5 * costMultiplier, registrator.PrototypesDb)
                + AssetValue.FromProductId(Ids.Products.ConstructionParts, 2 * costMultiplier, registrator.PrototypesDb)
                + AssetValue.FromProductId(Ids.Products.Iron, costMultiplier, registrator.PrototypesDb);
            var costs = new EntityCosts(constructionCost, 0, 0, MaintenanceCosts.Empty);

            // TryCreateProto translates the lanes to the generated layout's origin.
            // The road mesh uses the input lane coordinates.
            var inputStart = lanes[0].TrajectoryCurve[0];
            var inputOrigin = new RelTile3f(inputStart.X, inputStart.Y, Fix32.Zero);
            var meshOffset = generated.LanesData[0].StartPosition - inputOrigin;
            var alignedGraphics = new RealRoadGraphics(graphics, meshOffset, terrainOffsets != null, isIntersection);
            // DrivingData and IRoadGraphEntityProto use tiles per simulation tick.
            var speed = maxSpeedTilesPerTick.Tiles();
            foreach (var vehicle in registrator.PrototypesDb.All(typeof(DrivingEntityProto)).OfType<DrivingEntityProto>())
                speed = speed.Max(vehicle.DrivingData.MaxForwardsSpeed);
            var floor = registrator.PrototypesDb.GetOrThrow<TerrainTileSurfaceProto>(Ids.TerrainTileSurfaces.DefaultConcrete);
            var layout = CreateRoadFootprint(generated, floor);

            if (terrainOffsets != null)
            {
                var connections = new LaneTerrainConnectionSpec[terrainOffsets.Length];
                for (var index = 0; index < connections.Length; index++)
                {
                    var lane = generated.LanesData[index];
                    var endpoint = index < connections.Length / 2 ? lane.StartPosition : lane.EndPosition;
                    var layoutOrigin = layout.TransformRelative(RelTile2i.Zero, TileTransform.Identity);
                    var column = (endpoint.X - layoutOrigin.X).ToIntFloored() - TerrainApproachDistance;
                    var row = (endpoint.Y - layoutOrigin.Y).ToIntFloored();
                    // Keep the truck's entire clearance square outside the road footprint.
                    connections[index] = new LaneTerrainConnectionSpec(
                        new RelTile2i(column, row), index,
                        isAtLaneStart: index < connections.Length / 2);
                }

                return new RoadEntranceEntityProto(
                    id, strings, layout, costs, speed,
                    generated.LanesSpecs, generated.LanesData, generated.LanesTrajectories,
                    ImmutableArray.Create(connections), alignedGraphics,
                    useTerrainHeightForVehicles: true,
                    cannotBeBuiltByPlayer: false, cannotBeDestroyedByFlood: false);
            }

            return new RoadEntityProto(
                id,
                strings,
                layout,
                costs,
                speed,
                generated.LanesSpecs,
                generated.LanesData,
                generated.LanesTrajectories,
                alignedGraphics,
                cannotBeBuiltByPlayer: false,
                cannotBeDestroyedByFlood: false,
                useTerrainHeightForVehicles: true);
        }

        private static EntityLayout CreateRoadFootprint(RoadEntityProto generated, TerrainTileSurfaceProto floor)
        {
            var original = generated.Layout;
            var tiles = new List<LayoutTile>();
            var vertexTiles = new Dictionary<RelTile2i, List<int>>();
            foreach (var tile in original.LayoutTiles)
            {
                var position = original.TransformRelative(tile.Coord, TileTransform.Identity);
                var x = position.X + 0.5;
                var y = position.Y + 0.5;
                if (!IsOnRoad(x, y, generated.LanesTrajectories))
                    continue;

                var tileIndex = tiles.Count;
                // Reserve the pavement below grade, leaving clearance above it for terrain driving.
                tiles.Add(new LayoutTile(
                    tile.Coord, tile.SourceStrIndex, new ThicknessIRange(-1, 0),
                    tile.TerrainHeight, tile.MinTerrainHeight, tile.MaxTerrainHeight,
                    tile.Constraint, tile.TerrainMaterialProto, floor, hasVehicleSurface: true));
                foreach (var corner in new[] { new RelTile2i(0, 0), new RelTile2i(1, 0),
                    new RelTile2i(0, 1), new RelTile2i(1, 1) })
                {
                    var coordinate = tile.Coord + corner;
                    if (!vertexTiles.TryGetValue(coordinate, out var contributors))
                    {
                        contributors = new List<int>();
                        vertexTiles.Add(coordinate, contributors);
                    }
                    contributors.Add(tileIndex);
                }
            }

            var vertices = new List<TerrainVertexRel>();
            foreach (var vertex in original.TerrainVertices)
            {
                if (!vertexTiles.TryGetValue(vertex.Coord, out var contributors))
                    continue;

                var lowestTile = contributors.OrderBy(index => tiles[index].OccupiedThickness.From).First();
                vertices.Add(new TerrainVertexRel(
                    vertex.Coord, new ThicknessIRange(-1, 0), vertex.Constraint, vertex.TerrainMaterial,
                    vertex.TerrainHeight, vertex.MinTerrainHeight, vertex.MaxTerrainHeight,
                    ThicknessTilesF.Zero, contributors.Count, lowestTile));
            }
            return new EntityLayout(
                original.SourceLayoutStr, ImmutableArray.Create(tiles.ToArray()), ImmutableArray.Create(vertices.ToArray()),
                original.Ports, original.LayoutParams, original.CollapseVerticesThreshold,
                original.OriginTile, (original.CoreMin, original.CoreMax, original.LayoutSize));
        }

        private static void RegisterIntersection(
            ProtoRegistrator registrator, StaticEntityProto.ID id, string name, double[] offsets,
            int[] arms, ImmutableArray<ToolbarEntryData> toolbarEntries)
        {
            var lanes = new List<RoadLaneSpec>();
            foreach (var entrance in arms)
            {
                foreach (var exit in arms)
                {
                    if (entrance == exit)
                        continue;

                    for (var index = 0; index < offsets.Length / 2; index++)
                    {
                        var start = RotateIntersectionPoint(-3, offsets[index], entrance);
                        var control1 = RotateIntersectionPoint(-1, offsets[index], entrance);
                        var end = RotateIntersectionPoint(-3, -offsets[index], exit);
                        var control2 = RotateIntersectionPoint(-1, -offsets[index], exit);
                        lanes.Add(new RoadLaneSpec(Curve(start, control1, control2, end),
                            RelTile1f.Zero, FlatHeight, BasicLane, BasicLane));
                    }
                }
            }
            var highway = offsets.Length == 4;
            registrator.PrototypesDb.Add(CreateRoad(
                registrator, id, name,
                "Connect roads on each open arm. / Raccorde les routes à chaque branche ouverte.",
                ImmutableArray.Create(lanes.ToArray()), highway ? 2.8 : 1.4,
                CreateGraphics(toolbarEntries, highway
                    ? "Assets/RealRoads/Models/autoroute.prefab"
                    : "Assets/RealRoads/Models/route.prefab"),
                isIntersection: true, isHighwayIntersection: highway), lockOnInit: true);
        }

        private static (double X, double Y) RotateIntersectionPoint(double x, double y, int turns)
        {
            for (var turn = 0; turn < turns; turn++)
            {
                var previousX = x;
                x = -y;
                y = previousX;
            }
            return (x, y);
        }

        private static bool IsOnRoad(double x, double y, ImmutableArray<RoadLaneTrajectory> lanes)
        {
            // Cover the half-tile lanes, allowing for their diagonal passage through grid tiles.
            const double tileCoverageRadius = 0.7071067811865476;
            foreach (var lane in lanes)
            {
                var samples = lane.LaneCenterSamples;
                for (var index = 1; index < samples.Length; index++)
                {
                    var start = samples[index - 1];
                    var end = samples[index];
                    var dx = (end.X - start.X).ToDouble();
                    var dy = (end.Y - start.Y).ToDouble();
                    var lengthSquared = dx * dx + dy * dy;
                    var t = 0.0;
                    if (lengthSquared > 0)
                    {
                        var projection = ((x - start.X.ToDouble()) * dx + (y - start.Y.ToDouble()) * dy) / lengthSquared;
                        t = Math.Max(0, Math.Min(1, projection));
                    }
                    var distanceX = x - start.X.ToDouble() - t * dx;
                    var distanceY = y - start.Y.ToDouble() - t * dy;
                    if (distanceX * distanceX + distanceY * distanceY < tileCoverageRadius * tileCoverageRadius)
                        return true;
                }
            }
            return false;
        }

        private static ImmutableArray<RoadLaneSpec> CreateLanes(
            double[] offsets, Func<double, bool, CubicBezierCurve2f> createCurve, bool terrainAccess = false)
        {
            var lanes = new RoadLaneSpec[offsets.Length];
            for (var index = 0; index < offsets.Length; index++)
            {
                var reverse = index >= offsets.Length / 2;
                var terrainLane = terrainAccess
                    ? RoadLaneType.MaskAllowAll | RoadLaneType.TerrainConnectionFlag
                    : BasicLane;
                lanes[index] = new RoadLaneSpec(
                    createCurve(offsets[index], reverse),
                    RelTile1f.Zero, FlatHeight,
                    reverse ? BasicLane : terrainLane,
                    reverse ? terrainLane : BasicLane);
            }
            return ImmutableArray.Create(lanes);
        }

        private static CubicBezierCurve2f CornerCurve(double offset, bool reverse)
        {
            var radius = CornerRadius - offset;
            var tangent = radius * QuarterCircleControl;
            var start = (0.0, offset);
            var control1 = (tangent, offset);
            var control2 = (radius, CornerRadius - tangent);
            var end = (radius, CornerRadius);
            return reverse ? Curve(end, control2, control1, start) : Curve(start, control1, control2, end);
        }

        private static CubicBezierCurve2f StraightCurve(double y, bool reverse)
        {
            return reverse
                ? Curve((1.0, y), (2.0 / 3.0, y), (1.0 / 3.0, y), (0.0, y))
                : Curve((0.0, y), (1.0 / 3.0, y), (2.0 / 3.0, y), (1.0, y));
        }

        private static CubicBezierCurve2f Curve(
            (double X, double Y) start,
            (double X, double Y) control1,
            (double X, double Y) control2,
            (double X, double Y) end)
        {
            return TrainTracksData.CreateCurve(start, control1, control2, end);
        }

        private static Vector2i FindResearchPosition(
            ProtosDb database,
            ResearchNodeProto reference,
            ResearchNodeProto adjacentReference)
        {
            if (reference == null)
            {
                throw new ArgumentNullException(nameof(reference));
            }

            if (adjacentReference == null)
            {
                throw new ArgumentNullException(nameof(adjacentReference));
            }

            if (reference.GridPosition.Equals(adjacentReference.GridPosition))
            {
                throw new InvalidOperationException(
                    "Custom Surfaces and Retaining Walls share the same GridPosition; the mirrored Road construction slot cannot be computed.");
            }

            var mirroredPosition = new Vector2i(
                reference.GridPosition.X * 2 - adjacentReference.GridPosition.X,
                reference.GridPosition.Y * 2 - adjacentReference.GridPosition.Y);

            foreach (var node in database.All(typeof(ResearchNodeProto)).OfType<ResearchNodeProto>())
            {
                if (node.GridPosition.Equals(mirroredPosition))
                {
                    throw new InvalidOperationException(
                        "Could not place Road construction at the mirrored position above Custom Surfaces because that research-tree position is occupied by '" +
                        node.Id + "' at " + node.GridPosition + ".");
                }
            }

            return mirroredPosition;
        }
    }
}
