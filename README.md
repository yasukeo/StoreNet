# ?? MonMagasin - Application de Gestion de Magasin

Application web complète de gestion de magasin développée avec ASP.NET Core 10 et SQL Server.

## ?? Fonctionnalités

### ? Gestion des Stocks
- Enregistrement des produits (nom, code, prix, quantité)
- Catégorisation des produits
- **Alertes automatiques** pour stock faible ou rupture
- Seuil d'alerte configurable par produit

### ? Gestion des Ventes
- Enregistrement des ventes avec détails
- Génération automatique de **factures**
- Application de remises
- Mise à jour automatique du stock

### ? Gestion des Achats (Fournisseurs)
- Suivi des commandes fournisseurs
- Réception et enregistrement des produits
- Mise à jour du stock à la réception

### ? Gestion des Employés
- Enregistrement des employés
- Attribution de **rôles et permissions**
  - ?? **Admin** : Accès complet
  - ?? **Employé** : Gestion quotidienne
  - ?? **Client** : Boutique et commandes

### ? Boutique Client
- Catalogue des produits
- Passage de commandes en ligne
- Historique des commandes

## ??? Technologies

| Composant | Technologie |
|-----------|-------------|
| Backend | ASP.NET Core 10 (C#) |
| Base de données | SQL Server |
| ORM | Entity Framework Core 10 |
| Authentification | ASP.NET Core Identity |
| Frontend | Razor Views, Bootstrap 5 |
| Icônes | Bootstrap Icons |

## ?? Installation

### Prérequis
- Visual Studio 2022 (ou plus récent)
- .NET 10 SDK
- SQL Server (ou LocalDB)

### Étapes

1. **Cloner/Ouvrir le projet**
   ```bash
   git clone [url-du-repo]
   # ou ouvrir directement dans Visual Studio
   ```

2. **Configurer la connexion à la base de données**
   
   Modifier `appsettings.json` si nécessaire :
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=VOTRE_SERVEUR;Database=StoreDB;Trusted_Connection=True;TrustServerCertificate=True;"
     }
   }
   ```

3. **Appliquer les migrations**
   
   Dans la Console du Gestionnaire de Packages :
   ```powershell
   Update-Database
   ```
   
   Ou via le terminal :
   ```bash
   dotnet ef database update
   ```

4. **Lancer l'application**
   - Appuyer sur F5 dans Visual Studio
   - Ou : `dotnet run`

5. **Se connecter**
   
   Compte admin par défaut :
   - ?? Email : `admin@store.com`
   - ?? Mot de passe : `Admin123!`

## ?? Structure du Projet

```
Store/
??? Controllers/          # Contrôleurs MVC
?   ??? AccountController.cs# Authentification
?   ??? DashboardController.cs    # Dashboard admin
?   ??? ProduitsController.cs     # Gestion produits
?   ??? CategoriesController.cs   # Gestion catégories
?   ??? VentesController.cs       # Gestion ventes
?   ??? AchatsController.cs       # Achats fournisseurs
?   ??? CommandesController.cs    # Commandes clients
?   ??? FournisseursController.cs # Gestion fournisseurs
?   ??? EmployesController.cs     # Gestion employés
?   ??? BoutiqueController.cs     # Boutique client
??? Models/         # Entités
??? ViewModels/         # Modèles de vue
??? Views/      # Vues Razor
??? Data/               # DbContext
??? Migrations/           # Migrations EF
??? wwwroot/              # Fichiers statiques
??? Documentation/        # Rapport et présentation LaTeX
```

## ??? Base de Données

### Tables principales
- `Categories` - Catégories de produits
- `Produits` - Catalogue des produits
- `Fournisseurs` - Liste des fournisseurs
- `Ventes` / `LignesVente` - Ventes et détails
- `Achats` / `LignesAchat` - Achats et détails
- `Commandes` / `LignesCommande` - Commandes clients
- `AspNetUsers` / `AspNetRoles` - Utilisateurs et rôles (Identity)

### Serveur configuré
- Serveur : `LAPTOP-B6I30JNV`
- Base de données : `StoreDB`

## ?? Rôles et Permissions

| Fonctionnalité | Admin | Employé | Client |
|----------------|:-----:|:-------:|:------:|
| Dashboard | ? | ? | ? |
| Gestion Produits | ? | ? | ? |
| Gestion Ventes | ? | ? | ? |
| Gestion Achats | ? | ? | ? |
| Gestion Employés | ? | ? | ? |
| Boutique | ? | ? | ? |
| Mes Commandes | ? | ? | ? |

## ?? Aperçu

### Page d'accueil
- Présentation des fonctionnalités
- Liens vers la boutique et l'inscription

### Dashboard Admin
- Statistiques de ventes (jour/mois)
- Alertes de stock
- Commandes en attente
- Accès rapides

### Boutique
- Catalogue filtrable par catégorie
- Recherche de produits
- Tri par prix/nom

## ?? Documentation

Les fichiers LaTeX pour le rapport et la présentation sont dans le dossier `Documentation/` :
- `rapport.tex` - Rapport complet du projet
- `presentation.tex` - Slides Beamer pour la soutenance

Pour compiler :
```bash
pdflatex rapport.tex
pdflatex presentation.tex
```

## ?? Améliorations Futures

- [ ] Export PDF des factures
- [ ] Export Excel des rapports
- [ ] Système de paiement en ligne
- [ ] Notifications par email
- [ ] Application mobile
- [ ] Tableau de bord analytique avancé

## ????? Auteur

[Votre Nom]

## ?? Licence

Projet scolaire - [Votre École]
