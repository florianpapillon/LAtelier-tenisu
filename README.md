# Tenisu — statistiques de joueurs de tennis

API REST (Azure Functions) et application web (Blazor) pour consulter et enrichir les statistiques de joueurs de tennis.

## Architecture

```
Navigateur ──(SignalR)──▶ Blazor Server ──(HTTPS + clé Function)──▶ Azure Functions ──(identité managée)──▶ Blob Storage
                           App Service F1 (gratuit)                 Flex Consumption                        players.json
                                └── clé lue dans Key Vault
```

| Répertoire | Contenu | Techno |
|---|---|---|
| `backend/` | `Tenisu.Api` et ses tests | Azure Functions v4, **.NET 8 Isolated**, NUnit |
| `frontend/` | `Tenisu.Web` et ses tests | Blazor (rendu serveur), **.NET 8**, NUnit + bUnit |
| `infrastructure/` | Modèles et script de déploiement | Bicep, PowerShell |

Chaque partie a sa solution : `backend/Tenisu.Backend.sln` et `frontend/Tenisu.Frontend.sln`.

Dans le backend, les responsabilités sont séparées : `Functions` (HTTP) → `Services` (règles métier) → `Repositories` (stockage).
La validation (`Validation`) utilise FluentValidation, et toutes les erreurs passent par un unique middleware.

### Choix techniques

- **Un blob JSON plutôt qu'une base de données** : le volume est faible. Les écritures sont protégées par l'ETag du blob (avec reprise en cas de conflit), pour ne perdre aucun ajout simultané.
- **Initialisation automatique** : au premier appel, le blob est créé à partir des données de référence (`backend/Tenisu.Api/Data/players.json`).
- **Blazor en rendu serveur** : les fonctions exigent une clé (`AuthorizationLevel.Function`). Avec Blazor WebAssembly, cette clé serait lisible dans le navigateur.
- **Aucun secret dans le code** : accès au stockage par identité managée, clé Function conservée dans Key Vault.

## Lancer en local

### Prérequis

- SDK .NET 8 ou supérieur, et runtimes .NET 8 (.NET et ASP.NET Core)
- [Azure Functions Core Tools v4](https://learn.microsoft.com/azure/azure-functions/functions-run-local)
- [Azurite](https://learn.microsoft.com/azure/storage/common/storage-use-azurite) (`npm install -g azurite`)

### Démarrage (3 terminaux, depuis la racine)

```powershell
# 1. Émulateur de stockage
azurite --skipApiVersionCheck --location .azurite

# 2. API sur http://localhost:7071
cd backend/Tenisu.Api
Copy-Item local.settings.sample.json local.settings.json   # la première fois
func start

# 3. Application web sur http://localhost:5056
dotnet run --project frontend/Tenisu.Web --launch-profile http
```

En local, la clé Function n'est pas exigée par le runtime.

## Tester

```powershell
dotnet test backend/Tenisu.Backend.sln
dotnet test frontend/Tenisu.Frontend.sln
```

Les tests reprennent l'arborescence des projets testés et ne nécessitent ni Azure ni Azurite.
Des requêtes prêtes à l'emploi sont disponibles dans [`backend/requests.http`](backend/requests.http).

## API

| Méthode | Route | Description | Succès | Erreurs |
|---|---|---|---|---|
| GET | `/api/players` | Joueurs, du meilleur au moins bon. Filtres : `sex=M\|F`, `country=USA` | 200 | 400 |
| GET | `/api/players/{id}` | Un joueur | 200 | 404 |
| GET | `/api/statistics` | Meilleur pays, IMC moyen, taille médiane | 200 | |
| POST | `/api/players` | Ajoute un joueur (identifiant attribué par l'API) | 201 + `Location` | 400, 409, 415 |
| DELETE | `/api/players/{id}` | Supprime un joueur *(bonus)* | 204 | 404 |

Toutes les routes peuvent en plus répondre `429` (quota dépassé), `503` (stockage inaccessible) ou `500`.
Les erreurs suivent la [RFC 7807](https://www.rfc-editor.org/rfc/rfc7807) (`application/problem+json`).

Sur Azure, la clé est à transmettre dans l'en-tête `x-functions-key` (ou le paramètre `code`).

### Limite de débit

L'API accepte **3 appels par minute**, quota partagé par toutes les routes et tous les appelants (fenêtre fixe, `Microsoft.Extensions.Resilience`).
Au-delà, elle répond `429` avec l'en-tête `Retry-After`, et l'application web affiche un message d'erreur.

- Chaque affichage de page consomme un appel ; un ajout en consomme deux (création puis affichage de la fiche).
- Le quota se règle avec `RateLimiting__PermitLimit` et `RateLimiting__WindowSeconds` (utile en développement).
- Le compteur est en mémoire : la Function App est limitée à une instance, et un redémarrage le remet à zéro.

### Exemple de statistiques (données initiales)

```json
{
  "bestCountry": { "code": "SRB", "picture": "https://…/Serbie.png", "winRatio": 1, "wins": 5, "matches": 5 },
  "averageBmi": 23.36,
  "medianHeight": 185
}
```

### Règles retenues (à valider avec le client)

- « Du meilleur au moins bon » = `data.rank` croissant, puis points décroissants. Les classements hommes et femmes étant distincts, le filtre `sex` permet de les séparer.
- Ratio d'un pays = victoires ÷ matchs de l'ensemble de ses joueurs (champ `last`). À égalité : le plus de matchs, puis l'ordre alphabétique.
- `weight` est en grammes et `height` en centimètres ; l'IMC moyen est la moyenne des IMC individuels.
- Deux joueurs de même prénom, nom et sexe sont considérés comme des doublons.

## Déployer sur Azure

Prérequis : Azure CLI, un abonnement, et le droit d'attribuer des rôles (`Owner`, ou `Contributor` + `User Access Administrator`).

```powershell
az login
./infrastructure/deploy.ps1 -ResourceGroup rg-tenisu -Location francecentral
```

Le script crée le groupe de ressources, déploie le Bicep, publie les deux applications puis affiche leurs URL.

Le zip du backend est envoyé directement à l'API de déploiement de la Function App, ce qui fonctionne aussi avec une Azure CLI antérieure à 2.60. Pour renvoyer uniquement le backend :

```powershell
./infrastructure/publish-function-zip.ps1 -ResourceGroup rg-tenisu -ZipPath publish/api.zip
```

### Coût

Le frontend est hébergé sur le plan **gratuit F1** d'App Service. Les autres ressources (Functions Flex Consumption, stockage, Key Vault, Application Insights) sont facturées à l'usage : pour une démonstration, le coût attendu est nul ou de quelques centimes.
Supprimer l'environnement après usage : `az group delete --name rg-tenisu`.

Contreparties du plan F1 :

- le site s'endort après une période d'inactivité : la première page peut mettre plusieurs dizaines de secondes à s'afficher ;
- 60 minutes de CPU par jour, au-delà le site est arrêté jusqu'au lendemain ;
- environ 5 connexions WebSocket simultanées : suffisant pour une démonstration, pas pour de la production.

Pour récupérer la clé de l'API :

```powershell
az functionapp keys list --resource-group rg-tenisu --name <nom-de-la-function-app> --query functionKeys.default -o tsv
```

## Limites et évolutions

- **.NET 8 n'est plus pris en charge par Microsoft depuis le 10 novembre 2026.** Le backend et le frontend le ciblent à la demande du client ; une migration vers .NET 10 est recommandée.
- L'application web n'a pas d'authentification : tout visiteur peut ajouter un joueur. Activer Microsoft Entra ID avant une mise en production.
- Le blob unique convient à quelques milliers de joueurs au plus ; au-delà, passer à Table Storage ou Cosmos DB (seul `IPlayerRepository` est à réimplémenter).
- Évolutions possibles : pagination, modification d'un joueur, spécification OpenAPI, déploiement continu.
