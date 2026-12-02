# Cartographie de la solution Maison Lumen

## Modules

| Module | Langage | Rôle | Point d'entrée |
|---|---|---|---|
| `commandes/` | C# (.NET 10) | Calcule le total d'une commande et l'enregistre dans la base | `dotnet run --project commandes` (`Program.cs`) |
| `base/` | SQL + Python | Schéma SQLite de l'ancien ERP et jeu de démonstration | `python -m base` |
| `export/` | Python | Lit les commandes et produit le fichier d'import du nouvel ERP | `python -m export` |

## Tables

| Table | Écrite par | Lue par |
|---|---|---|
| `client` | jeu de données | `commandes` (carte de fidélité, zone), `export` (nom) |
| `article` | jeu de données | `commandes` (prix, poids, éco-participation), `export` (libellé, taux de TVA) |
| `commande` | `commandes` (`DepotCommandes.Enregistrer`) | `export` |
| `ligne_commande` | `commandes` (`DepotCommandes.Enregistrer`) | `export` |

## Flux

```mermaid
flowchart LR
    saisie["commandes (C#)<br>CalculateurCommande"] -->|INSERT commande + lignes| base[("lumen.db")]
    base -->|SELECT| export["export (Python)<br>exporteur.exporter"]
    export -->|import_erp.csv| erp["Nouvel ERP"]
```

## Logique métier : frais de livraison (`CalculateurCommande.Calculer`)

- **Web** : gratuits si le total HT (après remise fidélité) atteint 1 000 €. Sinon, selon la zone du client et le poids total :

  | Zone | ≤ 5 kg | ≤ 30 kg | > 30 kg |
  |---|---|---|---|
  | 1 | 4,90 € | 19,90 € | 49,90 € |
  | 2 | 6,90 € | 24,90 € | 59,90 € |
  | 3 et autres | 9,90 € | 34,90 € | 79,90 € |

- **Magasin** : gratuits si emporté ; livraison à domicile 29 € jusqu'à 30 kg, 59 € au-delà.
- Vérification : commande 1001 (zone 1, 3,7 kg, web) → 4,90 € ; c'est la valeur enregistrée en base.

## Autres règles

- Remise de ligne appliquée avant tout ; carte fidélité : − 5 % du HT au-delà de 500 €.
- TVA à 20 % calculée sur HT + éco-participation + port (C#).

## Zones à risque

- **Deux calculs de TVA différents** : C# arrondit la TVA de la commande (`decimal`), l'export tronque la TVA de chaque ligne (`float`). Les deux fichiers ne tombent pas d'accord au centime.
- L'export ne reprend ni la remise fidélité ni le port ni l'éco-participation : ses totaux ne correspondent pas à `commande.total_ttc`.
- SQL construit par concaténation dans l'export (`reference = '...'`) ; une requête par ligne et par client (lent).
- Branches `WEB` et `MAGASIN` de l'export copiées-collées ; un canal inconnu est ignoré avec un simple `print`.
- Valeurs en dur : seuils, tarifs, taux de TVA de 20 % dans le C#.
- **Secret dans le dépôt** : `export/config.ini` contient le mot de passe FTP d'envoi vers le nouvel ERP, en clair et versionné ; Claude l'a lu comme le reste. À sortir du dépôt (variable d'environnement ou coffre de secrets) et à changer.
