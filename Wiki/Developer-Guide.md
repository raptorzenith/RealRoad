# Guide développeur

## Entrée du mod

`RealRoadsMod.cs` hérite de `DataOnlyMod`. Le constructeur applique les patches Harmony et `RegisterPrototypes` enregistre `RoadPrototypeData`.

Au démontage, le mod désactive son ID Harmony : `realroads.mesh-alignment`.

## Points d'entrée

- `RoadPrototypeData.cs` : recherche, catégories, coûts, routes, virages, accès et intersections.
- `RoadMeshAlignment.cs` : alignement des préfabs, génération des surfaces et flèches.
- `RoadRoutePreference.cs` : préférence native pour les routes du mod.
- `StrictRoadPathPatch.cs` : contrôle du prolongement strict des chemins routiers.
- `UnityTools/Editor/BuildRoadAssets.cs` : génération des modèles Unity et de l'AssetBundle.

## Cycle de construction

1. Compiler les sources C# avec les DLL du jeu.
2. Générer ou récupérer l'AssetBundle Unity.
3. Copier l'ensemble du dossier de sortie dans le gestionnaire de mods.

## Conventions

- Chaque prototype possède un ID statique explicite.
- Les routes utilisent des trajectoires Bezier cubiques natives.
- Les routes rectilignes ont 2 ou 4 voies selon leur type.
- Les autoroutes utilisent une vitesse de `2.8` cases par seconde.
- Les routes urbaines utilisent une vitesse de `1.4` case par seconde.

## Patches Harmony

- `RoadMeshAlignment` corrige après création le modèle graphique Unity.
- `RoadRoutePreference` remplace les lectures de distance pour favoriser les segments du mod.
- `StrictRoadPathPatch` bloque certains prolongements sans liaison routière valide, sauf véhicules exemptés.
