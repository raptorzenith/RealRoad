# Compiler le projet

## Prérequis

- SDK .NET compatible avec `netstandard2.1`
- DLL `Mafi` et Unity du jeu dans `Captain of Industry_Data/Managed`

Le projet cible .NET Standard 2.1 pour rester compatible avec le runtime Unity du jeu. Ne le ciblez pas sur .NET (Core) 8 ou ultérieur : le jeu charge la DLL du mod dans son propre runtime.

## Compilations

Debug :

```powershell
dotnet build RealRoads.csproj -c Debug
```

Release :

```powershell
dotnet build RealRoads.csproj -c Release
```

## Chemin Managed personnalisé

```powershell
$env:COI_MANAGED_DIR="C:\chemin\vers\Captain of Industry_Data\Managed"
dotnet build RealRoads.csproj -c Release
```

Le chemin par défaut dans le `.csproj` vise Steam sous `C:\Program Files (x86)\Steam\steamapps\common\Captain of Industry\Captain of Industry_Data\Managed`.

## Résultat

- Release : `bin/Release/netstandard2.1/`
- Debug : `bin/Debug/netstandard2.1/`

La sortie doit inclure les fichiers du manifeste, le changelog, les DLL et l'AssetBundle.

## Générer l'AssetBundle Unity

Le script `UnityTools/Editor/BuildRoadAssets.cs` crée les préfabs routiers dans Unity Editor.

Définissez `REALROADS_BUNDLE_OUTPUT` sur le dossier de destination contenant `AssetBundles/`, puis lancez la méthode `BuildRoadAssets.Build` depuis Unity.

Les textures attendues sont dans `Assets/RealRoads/Textures/` :

- `urban-road.png`
- `highway.png`

Les modèles OBJ source se trouvent dans `Assets/RealRoads/Models/`.
