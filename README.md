# Légendes Amazighes

[![CI](https://github.com/yanimohellebi26/Legendes_Amazighes/actions/workflows/ci.yml/badge.svg)](https://github.com/yanimohellebi26/Legendes_Amazighes/actions/workflows/ci.yml)

> **In English.** An early prototype of a 3D narrative game about Amazigh myths, in Unity and C#. The code covers the game states, an isometric player and camera, and the hub objects that each open a myth; the rules are tested without Unity. There is no playable scene, and the project is no longer developed. [Amazigh Odyssey](https://amazigh-odyssey.vercel.app), playable in the browser, takes over from it.

Prototype de jeu narratif 3D sur les mythes et les figures amazighes (berbères), avec Unity et C#.

Le joueur incarne un ancêtre, comme Jugurtha ou Dihya, et se déplace dans un Hub en vue isométrique. Chaque objet du Hub ouvre un mythe, joué dans sa propre scène.

> **État : prototype, pas encore jouable.** Le dépôt contient le code du jeu et la configuration du projet. Il manque le contenu : la seule scène est la scène vide du modèle URP, sans Hub, sans niveau, sans modèle 3D ni texte de mythe. C'est aussi pourquoi ce README n'a pas de capture d'écran.

## Ce que fait le code

| Partie | Rôle |
|---|---|
| `GameManager`, `GameStateMachine` | États du jeu (menu, Hub, niveau, pause) et chargement des scènes |
| `StoryData`, `StoryLaunch` | Fiche d'un mythe (nom, scène, verrouillage) et règle de lancement |
| `StoryInteractable` | Objet du Hub : surbrillance à l'approche, touche E pour lancer le mythe |
| `HeroDataSO`, `PlayerController` | Fiche d'un héros (modèle 3D, vitesse) et déplacement aligné sur la caméra |
| `IsometricCamera`, `CameraSmoothing` | Caméra à angle fixe, avec un lissage indépendant du nombre d'images par seconde |
| `DialogueData` | Lignes de dialogue avec personnage et portrait (aucun affichage pour l'instant) |
| `SceneLoader` | Chargement asynchrone d'une scène (pas encore utilisé par le `GameManager`) |

Les mythes, les héros et les dialogues sont des `ScriptableObject` : on en ajoute depuis l'éditeur, sans toucher au code.

```mermaid
flowchart LR
    Joueur[PlayerController] -->|entre dans la zone, touche E| Objet[StoryInteractable]
    Objet -->|StoryData| GM[GameManager]
    GM -->|déverrouillé ? scène présente ?| Regle[StoryLaunch]
    GM --> Etats[GameStateMachine]
    GM -->|charge| Scene[Scène du mythe]
```

## Ouvrir le projet

Version visée : **Unity 6.3 LTS** (`6000.3.31f1`), avec Universal Render Pipeline.

1. `git clone https://github.com/yanimohellebi26/Legendes_Amazighes.git`
2. Dans Unity Hub, choisir **Add project from disk**, puis le dossier `Amazigh/` (pas la racine du dépôt).
3. Ouvrir `Assets/Scenes/SampleScene.unity`.

L'ouverture dans l'éditeur n'a pas encore été vérifiée depuis que les fichiers `Packages/`, `ProjectSettings/` et `.meta` ont été ajoutés : la CI contrôle leur cohérence, mais ne lance pas Unity.

Pour essayer le code dans une scène :

1. Créer un héros et un mythe avec **Create > Légendes Amazighes**.
2. Ajouter un objet avec le tag `Player`, un `CharacterController` et `PlayerController`, puis lui donner le héros.
3. Ajouter un objet avec un collider en mode *trigger* et `StoryInteractable`, puis lui donner le mythe.
4. Ajouter un objet avec `GameManager`, et la scène du mythe dans la liste de build.

## Tests

Les règles du jeu ne dépendent pas de Unity. Les mêmes tests NUnit tournent donc dans l'éditeur (**Window > General > Test Runner**, onglet EditMode) et en ligne de commande avec le SDK .NET 8 :

```bash
dotnet test ci/Tests/Tests.csproj            # tests
dotnet build ci/Compile/Compile.csproj       # compile tous les scripts du jeu
python3 ci/check_unity_project.py            # .meta, GUID et réglages
```

La compilation utilise les assemblies de référence de Unity 2021.3 publiées sur NuGet, pas celles de Unity 6.

## Licence

Code sous licence [MIT](LICENSE). Les fichiers de `Amazigh/Assets/Settings`, `Amazigh/Assets/Scenes` et `Amazigh/ProjectSettings` viennent des modèles de projet de Unity et restent soumis aux conditions de Unity.
