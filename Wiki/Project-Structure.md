# Structure du projet

```text
coiroadmod/
├── agent.md
├── README.md
├── LICENSE
├── manifest.json
├── changelog.txt
├── RealRoads.csproj
├── RealRoadsMod.cs
├── RoadMeshAlignment.cs
├── RoadPrototypeData.cs
├── RoadRoutePreference.cs
├── StrictRoadPathPatch.cs
├── AssetBundles/
│   └── realroads_surfaces
├── Assets/RealRoads/
│   ├── Icons/
│   ├── Models/
│   └── Textures/
└── UnityTools/Editor/
    └── BuildRoadAssets.cs
```

## Fichiers principaux

- `manifest.json` : métadonnées du mod et versions supportées.
- `RealRoadsMod.cs` : chargement, Harmony et enregistrement des prototypes.
- `RoadPrototypeData.cs` : tout le contenu routier et la recherche.
- `RoadMeshAlignment.cs` : rendu des routes et jonctions.
- `RoadRoutePreference.cs` : préférence routière des véhicules.
- `StrictRoadPathPatch.cs` : correction du cheminement sur les réseaux incomplets.
- `AssetBundles/realroads_surfaces` : bundle Unity distribué.
- `UnityTools/Editor/BuildRoadAssets.cs` : outil de création des assets.
