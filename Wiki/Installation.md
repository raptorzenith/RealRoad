# Installation

## Prérequis

- Captain of Industry `0.8.8d`
- Une copie complète du dossier de release du mod
- Pour compiler les sources : Visual Studio 2022 ou Build Tools, SDK .NET et les DLL du jeu

## Installer depuis une release

1. Fermez Captain of Industry.
2. Téléchargez une release contenant `RealRoads.dll`, `0Harmony.dll`, `manifest.json`, `changelog.txt`, `AssetBundles/` et `Assets/`.
3. Copiez le dossier du mod dans le dossier de mods configuré par Captain of Industry.
4. Lancez le jeu et activez **Real Road Network** dans le gestionnaire de mods.
5. Commencez une partie ou chargez une sauvegarde compatible.

La présence de `AssetBundles/realroads_surfaces` est obligatoire : elle contient les préfabs Unity des routes.

## Installer une build locale

Depuis la racine du projet :

```powershell
dotnet build RealRoads.csproj -c Release
```

Installez le contenu complet de `bin/Release/net48/`, et non uniquement le DLL.

Si le jeu n'est pas installé dans le chemin Steam par défaut, définissez temporairement :

```powershell
$env:COI_MANAGED_DIR="C:\chemin\vers\Captain of Industry_Data\Managed"
dotnet build RealRoads.csproj -c Release
```
