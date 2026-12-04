# Real Road Network

## English

The Roads menu includes urban and highway T-junctions and crossroads. Rotate a T-junction to choose its three open branches. Junctions allow straight travel and turns between the open branches. Road tiles use native concrete floor surfaces underneath the visible asphalt to suppress grass.

To let trucks enter and leave a road, place the matching access pieces from the Roads menu at both ends. Rotate each access so its outer end faces open terrain and its inner end meets the road. Keep five tiles clear in front of the outer end to leave room for truck approaches.

This independent Captain of Industry mod targets game version 0.8.8d. After Advanced Concrete, it adds a road-construction research node above Custom Surfaces, spaced by the same grid distance as Custom Surfaces and Retaining Walls. It unlocks an urban road and a four-lane highway. The urban road has two lanes; the highway has four lanes and a higher speed limit. Both use generated native road geometry and appear in the Roads construction category.

The game generates lane geometry and loads the textured road models as Unity prefabs from `AssetBundles/realroads_surfaces`. Blender and OBJ source models are kept under `Assets/RealRoads/Models/`.

Each urban road piece costs 5 concrete slabs, 2 construction parts, and 1 iron. Each highway piece costs 10 concrete slabs, 4 construction parts, and 2 iron. Vehicles prefer available roads and can drive over terrain to reach destinations. Both road types have a 90-degree bend that can be rotated in four directions.

The project is configured for the game installation at the default Steam path. Override `COI_MANAGED_DIR` when building from another installation:

```powershell
dotnet build RealRoads.csproj -c Release
```

Install the complete build output folder, including AssetBundles.

## Français

Le menu Routes comprend des carrefours en T et en croix pour les routes urbaines et les autoroutes. Fais pivoter un carrefour en T pour orienter ses trois branches ouvertes. Les carrefours permettent de continuer tout droit et de tourner entre les branches ouvertes. Une surface native en béton sous la chaussée asphaltée supprime l’herbe des cases occupées.

Pour que les camions puissent entrer sur une route et en sortir, place les accès correspondants du menu Routes aux deux extrémités. Oriente chaque accès avec son côté extérieur vers le terrain libre et son côté intérieur raccordé à la route. Laisse cinq cases dégagées devant le côté extérieur pour l’approche des camions.

Ce mod indépendant pour Captain of Industry cible la version 0.8.8d. Après « Béton avancé », il place « Construction routière » au-dessus de « Surfaces personnalisées », à la même distance sur la grille que celle qui sépare « Surfaces personnalisées » de « Murs de soutènement ». Elle débloque une route urbaine à deux voies et une autoroute à quatre voies plus rapide. Leur géométrie utilise le générateur de routes natif et elles apparaissent dans la catégorie de construction Routes.

Le jeu génère la géométrie des voies et charge les modèles texturés comme prefabs Unity depuis `AssetBundles/realroads_surfaces`. Les modèles source Blender et OBJ se trouvent dans `Assets/RealRoads/Models/`.

Chaque pièce de route urbaine coûte 5 dalles en béton, 2 pièces de construction et 1 fer. Chaque pièce autoroutière coûte 10 dalles en béton, 4 pièces de construction et 2 fer. Les véhicules privilégient les routes et peuvent rouler sur le terrain pour rejoindre leur destination. Les deux types de routes proposent un virage à 90 degrés orientable dans les quatre sens.

Le projet utilise par défaut le chemin Steam du jeu. Pour une autre installation, remplace `COI_MANAGED_DIR` lors de la compilation :

```powershell
dotnet build RealRoads.csproj -c Release
```

Installe le contenu complet du dossier de compilation, y compris AssetBundles.

## Documentation / Documentation

- [Wiki local](Wiki/Home.md)
- [Installation](Wiki/Installation.md)
- [Guide utilisateur](Wiki/User-Guide.md)
- [Construction des routes](Wiki/Building-Roads.md)
- [Dépannage](Wiki/Troubleshooting.md)
- [Guide développeur](Wiki/Developer-Guide.md)
- [Compilation et assets](Wiki/Building.md)

