# Maison Lumen — saisie et export des commandes

Solution de transition entre l'ancien ERP et le nouvel ERP : le module C# calcule et enregistre les commandes,
le script Python les exporte au format d'import du nouvel ERP.

## Installation

Prérequis : Python 3.11 ou plus, SDK .NET 10.

```powershell
python -m pip install -r requirements.txt
dotnet restore
python -m base          # crée base/lumen.db avec le jeu de démonstration
```

## Utilisation

| Action | Commande |
|---|---|
| Enregistrer la commande de démonstration 1004 | `dotnet run --project commandes` |
| Produire le fichier d'import | `python -m export` → `sortie/import_erp.csv` |
| Lancer tous les tests | `python -m pytest` puis `dotnet test` |

`python -m export <base> <fichier>` accepte une autre base et un autre fichier de sortie.

## Architecture

```mermaid
flowchart LR
    saisie["commandes (C#)"] -->|commande + lignes| base[("base/lumen.db")]
    base --> export["export (Python)"] -->|import_erp.csv| erp["Nouvel ERP"]
```

| Dossier | Contenu |
|---|---|
| `commandes/` | `CalculateurCommande` (total), `FraisLivraison`, `EcoParticipation`, `DepotCommandes` (SQLite) |
| `commandes.Tests/` | tests xUnit du calcul |
| `base/` | `schema.sql`, `donnees.sql`, `migrations/` |
| `export/` | `exporteur.py` et ses tests (pytest) |
| `export/config.ini` | paramètres d'envoi FTP ; contient un mot de passe : à sortir du dépôt |
| `docs/` | cartographie, analyse d'évolution, procédure d'exploitation |

Règles métier détaillées : `docs/cartographie.md`. Exploitation : `docs/exploitation.md`.
