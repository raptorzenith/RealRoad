# Dépannage

## Le mod n'apparaît pas

- Vérifiez que `manifest.json` est dans le dossier racine du mod.
- Vérifiez que `RealRoads.dll` est présent.
- Vérifiez que `0Harmony.dll` est présent.
- Redémarrez complètement le jeu.

## Les modèles 3D sont absents

Vérifiez que ce chemin existe dans l'installation du mod :

```text
AssetBundles/realroads_surfaces
```

Ne copiez pas uniquement les DLL. Installez tout le dossier de build.

## Les pièces sont verrouillées

Recherchez d'abord **Béton avancé**, puis **Construction routière**.

## Les camions n'utilisent pas les routes

- Placez un accès à chaque extrémité du trajet.
- Orientez chaque accès vers le terrain libre à l'extérieur.
- Laissez cinq cases libres devant l'accès extérieur.
- Vérifiez qu'il existe une route continue entre les deux jonctions.

## Erreur de compilation sur les DLL du jeu

Définissez `COI_MANAGED_DIR` sur le dossier `Captain of Industry_Data/Managed` de l'installation actuelle.

```powershell
dotnet build RealRoads.csproj -c Release
```

## Erreur concernant les DLL Unity

Le `.csproj` référence les DLL Unity nécessaires depuis le dossier Managed du jeu. Vérifiez que vous utilisez les fichiers de la version supportée `0.8.8d`.
