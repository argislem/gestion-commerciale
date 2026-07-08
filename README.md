# Mini Projet de Gestion Commerciale

Application de gestion commerciale permettant de gérer des clients, des produits, des commandes et leurs lignes de commande, avec calcul automatique des totaux (HT/TTC) et mise à jour du stock à la validation d'une commande.

Développée dans le cadre d'un test technique pour **ISI Digital Intégration**.

## Stack technique

| Couche          | Technologie                              |
|-----------------|------------------------------------------|
| Back-end        | .NET 8                                   |
| Front-end       | Angular 22                               |
| Base de données | SQL Server                               |

## Structure du projet

```
GestionCommerciale/
├── GestionCommerciale.API/        # Back-end .NET 8
│   ├── Entities/                  # Modèles de données (Client, Produit, Commande, LigneCommande)
│   ├── DTOs/                      # Objets de transfert exposés par l'API
│   ├── Data/                      # AppDbContext (Entity Framework Core)
│   ├── Services/                  # Logique métier (règles de gestion)
│   ├── Controllers/                # Contrôleurs REST (endpoints)
│   ├── Middleware/                # Gestion globale des erreurs
│   └── Program.cs
│
└── gestion-commerciale-client/    # Front-end Angular
    └── src/app/
        ├── features/
        │   ├── clients/            # Liste, formulaire, détail client
        │   ├── produits/           # Liste, formulaire, détail produit
        │   └── commandes/          # Liste, formulaire, détail commande
        └── app.routes.ts
```

## Prérequis d'installation

Avant de commencer, installe les outils suivants :

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js](https://nodejs.org/) (version 24 ) et npm
- [Angular CLI](https://angular.dev/tools/cli) : `npm install -g @angular/cli`
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) 
- Un IDE : VS Code 

## 1. Lancer le back-end (API .NET)

### 1.1 Configurer la chaîne de connexion

Dans `GestionCommerciale.API/appsettings.json`, vérifie/adapte la chaîne de connexion à ton instance SQL Server :

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=GestionCommercialeDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

> Adapte `Server=` selon ton installation (ex: `localhost`, `.\SQLEXPRESS`, ou le nom de ton instance SQL Server).

### 1.2 Créer la base de données (migrations Entity Framework Core)

Depuis le dossier `GestionCommerciale.API` :

```bash
dotnet restore
dotnet ef database update
```

> Si `dotnet ef` n'est pas reconnu, installe l'outil au préalable :
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### 1.3 Lancer l'API

```bash
dotnet run
```

L'API démarre par défaut sur une adresse du type :
```
http://localhost:5259
```

> Note le port affiché dans la console (ligne `Now listening on:`) — il sera nécessaire pour configurer le front-end.

### 1.4 Documentation de l'API (Swagger)

Une fois l'API lancée, la documentation interactive Swagger est disponible sur :

```
http://localhost:5259/swagger
```

Elle permet de tester tous les endpoints (Clients, Produits, Commandes) directement depuis le navigateur.

### Endpoints principaux

| Ressource | Endpoints                                                                                   |
|-----------|---------------------------------------------------------------------------------------------|
| Clients   | `GET/POST /api/clients`, `GET/PUT/DELETE /api/clients/{id}`                                 |
| Produits  | `GET/POST /api/products`, `GET/PUT/DELETE /api/products/{id}`                               |
| Commandes | `GET/POST /api/orders`, `GET/PUT/DELETE /api/orders/{id}`, `POST /api/orders/{id}/validate` |

## 2. Lancer le front-end (Angular)

### 2.1 Installer les dépendances

Depuis le dossier `gestion-commerciale-client` :

```bash
npm install
```

### 2.2 Configurer l'URL de l'API

Dans `src/environments/environment.ts`, vérifie que le port correspond à celui de ton API back-end (voir étape 1.3) :

```typescript
export const environment = {
  production: false,
  apiUrl: 'http://localhost:5259/api'
};
```

### 2.3 Lancer l'application

```bash
ng serve
```

L'application est accessible sur :

```
http://localhost:4200
```

> ⚠️ Le back-end **doit être démarré en même temps** que le front-end pour que les données s'affichent .

## 3. Scénario de test recommandé

Pour vérifier que l'application fonctionne de bout en bout  :

1. Créer un client (`/clients/nouveau`)
2. Créer plusieurs produits avec du stock et un prix (`/produits/nouveau`)
3. Créer une commande pour ce client en ajoutant plusieurs produits (`/commandes/nouveau`)
4. Vérifier que les totaux HT/TTC se calculent automatiquement
5. Consulter le détail de la commande (`/commandes/{id}`) et cliquer sur **Valider la commande**
6. Vérifier que le stock des produits a bien diminué (`/produits`)
7. Consulter la liste des commandes et vérifier que le statut est passé à **Validée**

## 4. Règles de gestion implémentées

- Un client peut avoir plusieurs commandes ; une commande appartient à un seul client.
- Une commande peut contenir plusieurs produits ; un produit peut apparaître dans plusieurs commandes.
- Le total d'une ligne = Quantité × Prix unitaire.
- Le total HT de la commande = somme des lignes ; le total TTC applique une TVA fixe de 19 %.
- Impossible de créer une commande sans client.
- Impossible de créer une ligne de commande avec une quantité ≤ 0.
- Impossible de commander une quantité supérieure au stock disponible.
- Le stock des produits est mis à jour uniquement lors de la **validation** d'une commande.


## Captures d'écran

| Écran                        | Aperçu                                                                                                                              |
|------------------------------|-------------------------------------------------------------------------------------------------------------------------------------|
| Liste des clients            | <img width="1917" height="906" alt="image" src="https://github.com/user-attachments/assets/27fe672c-1f73-4b8a-9c89-8ae61ac038bf" /> |


| Formulaire de commande        | <img width="1919" height="915" alt="image" src="https://github.com/user-attachments/assets/d5da706a-d05d-418c-9541-f3e6e89bcba9" />|
|
| Détail d'une commande validée |<img width="1917" height="913" alt="image" src="https://github.com/user-attachments/assets/0d374621-986f-4c13-8b3c-b82a9fcda951" /> |
