# Sentinel for OVHcloud

**Sentinel for OVHcloud** est un projet communautaire **non officiel**. Il n’est ni développé, ni affilié, ni approuvé par OVHcloud.

Il utilise l’API publique OVHcloud pour surveiller l’état de vos services.

> 🚧 Projet en cours de développement : le MVP (inventaire des services, vérifications HTTP/TCP, alertes Discord et e-mail, installation Docker) est en construction.

## Architecture

Solution .NET 10 (`ServiceSentinel.slnx`) :

| Projet | Rôle |
| --- | --- |
| `ServiceSentinel.Core` | Modèles du domaine et abstractions, sans dépendance technique |
| `ServiceSentinel.Ovh` | Client de l’API OVHcloud (SDK officiel `csharp-ovh`) et configuration |
| `ServiceSentinel.Checks` | Vérifications de disponibilité (HTTP, TCP) |
| `ServiceSentinel.Storage` | Persistance SQLite (EF Core) |
| `ServiceSentinel.Notifications` | Canaux d’alerte (Discord, e-mail) |
| `ServiceSentinel.Worker` | Service de surveillance, destiné à tourner dans un conteneur Docker |

Les projets `Core` ne dépendent d’aucun projet d’hébergement ou d’interface.

## Configuration

Les identifiants OVHcloud sont fournis **uniquement** par variables d’environnement. Ils ne sont jamais écrits dans les logs.

| Variable | Obligatoire | Défaut | Description |
| --- | --- | --- | --- |
| `OVH_ENDPOINT` | non | `ovh-eu` | `ovh-eu`, `ovh-ca`, `ovh-us`, `kimsufi-eu`, `kimsufi-ca`, `soyoustart-eu`, `soyoustart-ca` ou une URL https |
| `OVH_APPLICATION_KEY` | oui | | Application key |
| `OVH_APPLICATION_SECRET` | oui | | Application secret |
| `OVH_CONSUMER_KEY` | oui | | Consumer key |
| `OVH_REQUEST_TIMEOUT_SECONDS` | non | `30` | Délai maximal d’un appel API (1 à 300) |
| `OVH_MAX_RETRIES` | non | `3` | Nombre de nouvelles tentatives après une erreur temporaire (0 à 10) |

Les clés se créent sur <https://eu.api.ovh.com/createToken/> (ou l’équivalent de votre région). Sentinel n’a besoin que de droits en lecture (`GET`), par exemple `GET /me`, `GET /vps*`, `GET /dedicated/server*`.

Si une variable obligatoire manque ou est invalide, le worker refuse de démarrer et indique la variable à corriger.

## Développement

Prérequis : SDK .NET 10.

```bash
dotnet build
dotnet test

export OVH_APPLICATION_KEY=... OVH_APPLICATION_SECRET=... OVH_CONSUMER_KEY=...
dotnet run --project src/ServiceSentinel.Worker
```

## Licence

MIT, voir [LICENSE](LICENSE).
