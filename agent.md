# Real Road Network — passation de projet

Ce document est destiné à un autre agent ou développeur qui reprend le projet sur un autre ordinateur. Il décrit l’objectif, les décisions prises, l’état réel du code et les validations encore nécessaires. Les informations spécifiques à l’ordinateur d’origine sont des exemples : ne pas supposer que ces chemins ou cette version du jeu sont ceux de la nouvelle machine.

## 1. Concept et objectif

Créer un mod indépendant pour **Captain of Industry** ajoutant un réseau de routes constructibles et un routage de véhicules plus proche de la circulation routière réelle :

- Les véhicules ordinaires doivent emprunter le réseau de routes et ne pas couper à travers le terrain hors route.
- Ajouter une route urbaine à deux voies et une autoroute à quatre voies, plus rapide.
- Débloquer ces routes par une recherche dans l’arbre de recherche.
- Les faire apparaître dans les catégories de construction **Transports** et **Infrastructure**.
- Facturer, par segment d’une tuile, **200 dalles en béton, 100 pièces de construction et 50 fer**.
- Ne pas imposer le routage strict aux véhicules affectés aux mines, à l’abattage/récolte d’arbres ou aux stations-service.
- Présenter les textes en anglais d’abord, puis en français.

Le nom du mod est **Real Road Network**, identifiant `RealRoads`. Le manifeste attribue le mod à `Raptor_zenith`; préserver cet auteur.

## 2. Historique des décisions et des problèmes

1. Le projet a commencé comme un mod qui force les véhicules à suivre les routes, plutôt que de traverser librement le terrain. Un mod indépendant a été choisi.
2. Le patch Harmony cible le pathfinder du jeu. Une erreur de chargement `Could not load file or assembly '0Harmony'` a été résolue en déclarant `0Harmony.dll` avant `RealRoads.dll` dans `manifest.json`.
3. Les exceptions demandées pour les véhicules affectés aux mines, à l’abattage des arbres et aux stations-service ont été ajoutées au patch de routage.
4. Les coûts de construction ont été précisés comme s’appliquant **à chaque dalle/segment d’une tuile**.
5. Une première tentative de réutiliser un prototype de route natif a été abandonnée : aucun prototype de route au sol n’était disponible comme modèle convenable.
6. Le code actuel génère donc les prototypes via `RoadEntityProto.TryCreateProto`, à partir de courbes de voies et des API du jeu. Les décalages de voies doivent respecter une grille de 0,5 tuile.
7. La recherche « Road construction / Construction routière » a été ajoutée pour débloquer les deux prototypes. Elle coûte actuellement six mois. À la demande de l’utilisateur, elle doit être une recherche enfant de « Advanced Concrete / Béton avancé » (`Ids.Research.ConcreteAdvanced`).
8. Les builds Release précédents ont réussi. Un test par réflexion a confirmé que `TryCreateLanes` accepte les configurations de deux et quatre voies.
9. Le test Harmony qui échouait parce qu’il essayait de résoudre l’assembly par son nom a été corrigé : en chargeant `0Harmony.dll` depuis son chemin, un préfixe a été observé puis retiré sans erreur.
10. Le jeu a été lancé jusqu’au menu principal sur l’ordinateur d’origine. **Cela ne valide pas** le chargement effectif des prototypes dans une partie, leur rendu ou leur placement.
11. Une erreur de chargement en jeu sur la version `0.2.0` indiquait que `FindResearchPosition` ne trouvait pas `ResearchNodeProto.GridPosition`. Le champ est public dans les assemblies du jeu : le code utilise désormais l’accès direct `parent.GridPosition` / `node.GridPosition`, sans réflexion. La version corrigée `0.2.1` a été compilée et installée; la DLL installée correspond au hash de la sortie Release.
12. La recherche parente a ensuite été changée de « Vehicle and Mining » à « Advanced Concrete / Béton avancé » à l’aide de l’identifiant natif confirmé `Ids.Research.ConcreteAdvanced`. Cette modification est en version `0.2.2`.
13. L’utilisateur a demandé que le nœud « Road construction » soit placé au-dessus de « Custom Surfaces / Surfaces personnalisées ». Le code utilise `Ids.Research.CustomSurfaces` comme référence et choisit la case immédiatement au-dessus; le prérequis de recherche demeure Advanced Concrete. L’axe Y de l’arbre s’affichant dans le sens opposé à la première hypothèse, la coordonnée utilisée est `GridPosition.Y - 1`. Si cette case est occupée, l’enregistrement échoue explicitement au lieu de déplacer silencieusement le nœud. Version `0.2.4`.
14. Les cinq images générées fournies par l’utilisateur ont été copiées sous `Assets/RealRoads/`: icône de mod, icône de recherche, icône d’autoroute et deux textures de chaussée. Le `.csproj` les copie dans la sortie. Les trois icônes de recherche sont ajoutées via `ResearchNodeProtoBuilder.AddIcon`; les textures PNG sont empaquetées, mais ne sont pas encore utilisées comme matériaux visibles des routes, car un PNG seul ne remplace pas un prefab/material Unity. Version `0.2.5`.
15. L’utilisateur a demandé que la distance entre « Road construction » et « Custom Surfaces » soit égale à la distance entre « Custom Surfaces » et « Retaining Walls ». Le code récupère ces deux prototypes natifs et place la recherche routière au point miroir de Retaining Walls autour de Custom Surfaces, avec `2 * custom.GridPosition - retainingWalls.GridPosition`; le parent de déblocage reste Advanced Concrete. Si le point miroir est occupé, l’enregistrement échoue explicitement. Version `0.2.6`.
16. Le projet a ensuite été inspecté pour détecter les erreurs de build réelles. La cause principale était la présence d’un dossier dupliqué `coiroadmod/` dans la racine du projet : le SDK compilait les mêmes fichiers `.cs` deux fois, créant des doublons de types et d’attributs. Le projet est désormais nettoyé pour ne compiler qu’une seule arborescence source.
17. Les maquettes sources Blender sont conservées sous `Assets/RealRoads/Models/`; des fichiers `.obj` ont aussi été ajoutés pour la préparation du rendu. Ils ne sont pas un asset directo runtime tant qu’ils n’ont pas été exportés vers un format pris en charge par le moteur du jeu ; le code les référence sous forme de `prefabPath` à des fins de test, mais le point de validation réel reste le chargement in-game.

## 3. État présent du code

### Déjà implémenté

- `StrictRoadPathPatch.cs` : patch du pathfinder strict et exceptions par fournisseur de job. Le préfixe laisse continuer si une connexion routière existe ou si le véhicule est exempté; sinon, il renvoie `false`.
- `RoadPrototypeData.cs` : enregistrement d’une route à deux voies et d’une autoroute à quatre voies, recherche de déblocage, catégories Transports + Infrastructure, vitesse et coût.
- `RealRoadsMod.cs` : installe Harmony au chargement du mod, enregistre les prototypes, puis retire les patches lors de `Dispose`.
- `manifest.json` : métadonnées bilingues, version minimale/dernière vérifiée `0.8.8d`, nom d’auteur conservé, et chargement de `0Harmony.dll` avant `RealRoads.dll`.
- `README.md` : explication anglaise et française du fonctionnement et des limites connues.

### Valeurs implémentées à vérifier

| Propriété | Route urbaine | Autoroute |
|---|---:|---:|
| Identifiant | `realroads_urban` | `realroads_highway` |
| Voies | 2, opposées | 4, deux par sens |
| Vitesse | 1,4 tuile/s | 2,8 tuiles/s |
| Coût par segment | 200 dalles + 100 pièces de construction + 50 fer | Identique |

Les coûts utilisent les identifiants natifs `ConcreteSlab`, `ConstructionParts` et `Iron`.

### Non validé / risques à traiter en priorité

- L’apparition réelle des routes dans les catégories Transports et Infrastructure, ainsi que leur placement dans une partie, ne sont pas confirmés.
- Le code utilise désormais des chemins de maillage depuis `Assets/RealRoads/Models/*.obj` pour tester le rendu. Ce point reste à valider in-game : le moteur du jeu peut accepter l’asset directement, ou au contraire nécessiter un prefab/mesh exporté selon son pipeline officiel.
- L’ajout de la catégorie Infrastructure a été tenté via `new ToolbarCategoryProto.ID("Infrastructure")` ; il faut confirmer le nom exact de la catégorie native de la version du jeu ciblée, car `Ids.ToolbarCategories` ne fournit pas forcément ce membre dans toutes les builds.
- Le README précise que les routes personnalisées nécessitent encore des prototypes et un comportement de placement propres. Examiner les API de construction, le rendu et les catégories natives de la version de jeu réellement installée avant de considérer les routes terminées.
- La position de la recherche est lue depuis le champ public `ResearchNodeProto.GridPosition` pour éviter toute dépendance à la réflexion.
- Le patch inspecte les types et champs internes du jeu par réflexion (`VehiclePathFinder.extendPath`, tâche courante, fournisseurs d’emplois). Il peut casser après une mise à jour. Les erreurs de type ou champ manquant sont volontairement explicites; ne pas les masquer avec des valeurs par défaut.
- Le routage strict peut rendre des travaux inaccessibles si les points de départ/d’arrivée ne se connectent pas à une route. Tester en partie les bâtiments, véhicules et types d’emplois pertinents, pas seulement la méthode Harmony.
- Les chaînes anglaises/françaises sont actuellement intégrées côte à côte dans les descriptions. Cela ne prouve pas une localisation native correcte selon la langue du jeu.
- La version de jeu à l’origine du projet est `0.8.8d` (le menu affichait `b633`); le manifeste ne garantit pas la compatibilité avec des versions ultérieures.
- Le build a été nettoyé d’un doublon de dossier projet. Un build passe ne prouve pas un chargement valide du mod ; il faut encore tester le chargement réel de la DLL et la présence des assets.

## 4. Fichiers importants

- `RoadPrototypeData.cs` — prototypes, voies, vitesses, coût, recherche et position de la recherche.
- `StrictRoadPathPatch.cs` — patch strict et exceptions.
- `RealRoadsMod.cs` — cycle de vie du mod et enregistrement des données.
- `RealRoads.csproj` — framework, références aux assemblies du jeu et dépendance Harmony.
- `manifest.json` — métadonnées et ordre de chargement des DLL.
- `README.md` — documentation utilisateur anglaise/française.
- `agent.md` — ce document de passation.

Le répertoire contient aussi `bin` et `obj` issus de compilations locales. Ne pas les traiter comme les seules sources : rebâtir depuis les fichiers du projet sur la machine cible.

## 5. Compilation et installation

Projet en **.NET Standard 2.1**, langage **C# 7.3**, avec Harmony `2.4.2`. .NET Standard 2.1 est choisi pour rester compatible avec le runtime Unity qui charge le mod; ne pas cibler .NET 8 ou ultérieur sans confirmation de la prise en charge par le jeu. La compilation Release :

```powershell
dotnet build RealRoads.csproj -c Release
```

Le projet cherche par défaut les assemblies du jeu à :

```text
C:\Program Files (x86)\Steam\steamapps\common\Captain of Industry\Captain of Industry_Data\Managed
```

Sur un autre ordinateur, remplacer ce chemin en passant la propriété MSBuild `COI_MANAGED_DIR` (adapter le chemin au dossier `Managed` réel) :

```powershell
dotnet build RealRoads.csproj -c Release -p:COI_MANAGED_DIR="D:\SteamLibrary\steamapps\common\Captain of Industry\Captain of Industry_Data\Managed"
```

La sortie est normalement `bin\Release\netstandard2.1`. Le projet copie `manifest.json` à la sortie et restaure Harmony via NuGet. Installer le contenu de sortie prévu par le manifeste dans le dossier du mod de l’utilisateur. Vérifier que les deux DLL figurent dans `primary_dlls`, dans cet ordre : `0Harmony.dll`, puis `RealRoads.dll`.

Sur l’ordinateur initial, le dossier d’installation utilisé était `%APPDATA%\Captain of Industry\Mods\RealRoads`. Confirmer le chemin attendu sur la machine cible plutôt que de supposer qu’il est identique.

Le projet n’était pas dans un dépôt Git au moment de la passation. Pour reprendre ailleurs, transférer tout le dossier source; ne pas compter sur les DLL locales de `bin` ou les assemblies installées localement.

À noter : le dossier `coiroadmod/` est un doublon accidentel et ne doit pas être inclus dans le projet. Si une erreur `CS0101` ou `CS0579` réapparaît sur un autre poste, supprimer ce sous-dossier puis relancer le build.

## 6. Parcours de reprise conseillé

1. Confirmer la version du jeu et repérer son répertoire `Captain of Industry_Data\Managed`.
2. Lire `README.md`, puis vérifier les signatures/API dans `RoadPrototypeData.cs` et `StrictRoadPathPatch.cs` contre les assemblies installées sur la machine.
3. Lancer le build Release. Corriger toute incompatibilité avant de copier le mod dans le dossier actif.
4. Tester sur une sauvegarde de test : erreurs de chargement, enregistrement de la recherche, présence des deux routes dans Transports et Infrastructure, déblocage, placement, visuel et quantités réellement débitées.
5. Tester des trajets avec et sans route ainsi que les quatre exceptions. Vérifier qu’aucun type de véhicule ou job utile ne reste bloqué.
6. En cas d’échec, consulter le journal du jeu, relever l’exception complète et corriger la cause. Ne pas considérer le test isolé de Harmony ou la compilation comme preuve du fonctionnement complet.
7. Mettre à jour le README, les traductions et la version de compatibilité du manifeste lorsque le comportement est confirmé.

## 7. Exigences utilisateur à préserver

- Le but reste un mod de routes réalistes que les véhicules suivent.
- Anglais en langue principale, français en deuxième langue.
- Garder les exemptions des affectations aux mines, à l’abattage des arbres et aux stations-service.
- Coût par tuile/segment : 200 dalles en béton, 100 pièces de construction, 50 fer.
- Les routes doivent être constructibles et débloquées par la recherche, pas seulement présentes comme prototypes internes.
