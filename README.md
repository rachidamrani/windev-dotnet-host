# windev-dotnet-host

Héberger un **Generic Host .NET** (injection de dépendances, services de fond, configuration) dans une application **WinDev 26** (.NET Framework 4.7.2), via une bibliothèque C# consommée par WinDev.

## Objectif

WinDev sait appeler des classes .NET, mais ne gère pas l'injection de dépendances ni un vrai cycle de vie applicatif .NET. Ce projet montre comment :

- démarrer et arrêter un `Microsoft.Extensions.Hosting` depuis WinDev ;
- exposer une **API publique minimale** via des classes `Managers` ;
- garder toute la logique métier en **internal** dans la DLL ;
- déployer automatiquement les DLL NuGet dans `WindevApp\Exe\` ;
- journaliser dans `Exe\temp\`.

## Architecture

```
WinDev (WLanguage)
    │
    ▼
Managers/          ← seules classes publiques (façade WinDev)
    │
    ▼
WinDevHostRunner   ← Generic Host interne (singleton)
    │
    ├── Services/       ← logique métier (DI, internal)
    ├── DemoBackgroundService
    └── configuration embarquée (appsettings.Development.json)
```

| Composant | Rôle |
|-----------|------|
| `WinDevHostManager` | Démarrer / arrêter le host .NET |
| `PostgresConnectionManager` | Tester la connexion PostgreSQL via Dapper |
| `WinDevHostBootstrap` | Résout les DLL NuGet depuis le dossier `Exe\` |
| `AppPaths` / `AppLogger` | Chemins et logs centralisés dans `Exe\temp\` |
| `EmbeddedAppSettings` | Charge la config JSON embarquée dans la DLL |

## Structure du dépôt

```
csharp-host-in-windev-app/
├── CsharpHostDemo/              # Bibliothèque C# (net472)
│   ├── Managers/                # API publique pour WinDev
│   ├── Services/                # Services internes (DI)
│   ├── WinDevHostRunner.cs      # Host .NET interne
│   ├── WinDevHostBootstrap.cs   # AssemblyResolve pour WinDev
│   ├── DemoBackgroundService.cs # Service de fond (démo)
│   └── appsettings.Development.json
├── WindevApp/                   # Projet WinDev 26
│   └── Exe/                     # Cible de déploiement des DLL
├── docker-compose.yml           # PostgreSQL 16 pour les tests
└── .env                         # Variables PostgreSQL
```

## Prérequis

- **WinDev 26** (mode .NET 4 / .NET Framework 4.7.2)
- **.NET SDK** (pour compiler la bibliothèque C#)
- **Docker** (optionnel, pour PostgreSQL local)

## Compilation

```bash
dotnet build CsharpHostDemo/WindevCsharpHostDemo.csproj -c Debug
```

Le post-build copie automatiquement toutes les DLL dans `WindevApp\Exe\` et crée le dossier `Exe\temp\`.

> Fermez WinDev / `WDTst.exe` avant de rebuilder, sinon les DLL peuvent être verrouillées.

## Utilisation depuis WinDev

### 1. Démarrer le host (idéalement à l'init de l'application Windev)

```windev
WinDevHostManager.Start()
```

### 2. Appeler un manager métier

```windev
x_db est un PostgresConnectionManager
SI x_db.TestConnection() ALORS
    Info("Connexion PostgreSQL OK")
SINON
    Erreur("Connexion PostgreSQL échouée")
FIN
```

### 3. Arrêter le host à la fermeture de l'application

```windev
WinDevHostManager.Stop()
```

## PostgreSQL (Docker)

```bash
docker compose up -d
```

La base `windevapp` est créée automatiquement. Paramètres par défaut (fichier `.env`) :

| Variable | Valeur |
|----------|--------|
| `POSTGRES_USER` | `postgres` |
| `POSTGRES_PASSWORD` | `postgres` |
| `POSTGRES_DB` | `windevapp` |
| `POSTGRES_PORT` | `5432` |

La chaîne de connexion est embarquée dans `appsettings.Development.json` (ressource intégrée à la DLL).

## Logs

Tous les logs sont écrits dans **`WindevApp\Exe\temp\`** :

| Fichier | Source |
|---------|--------|
| `windev_host_startup.log` | Démarrage / arrêt du host |
| `background_service.log` | Service de fond (tick toutes les 10 s) |
| `postgres_connection.log` | Tests de connexion PostgreSQL |

Le chemin est résolu via l'emplacement de `WindevCsharpHostDemo.dll`, pas via `AppDomain.BaseDirectory` (qui pointe vers le framework WinDev en mode test).

## Choix techniques

| Sujet | Décision |
|-------|----------|
| Framework cible | `net472` (compatible WinDev .NET 4) |
| Hosting | `Microsoft.Extensions.Hosting` 6.0.1 |
| Accès PostgreSQL | Dapper + Npgsql 6.0.11 |
| API WinDev | Classes `Managers` publiques, reste `internal` |
| Configuration | JSON embarqué en `EmbeddedResource` |
| Déploiement | `CopyLocalLockFileAssemblies` + copie post-build vers `Exe\` |
| Binding redirects | `WindevApp.exe.config` copié avec les DLL |

## Étendre le projet

1. Créer une interface + service dans `Services/` (internal).
2. Enregistrer le service dans `WinDevHostRunner.ConfigureServices()`.
3. Exposer une méthode publique dans un nouveau manager sous `Managers/`.

WinDev n'appelle jamais directement les services internes : seuls les managers sont publics.