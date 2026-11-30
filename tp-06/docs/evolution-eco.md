# Évolution : éco-participation détaillée par ligne

## Demande

Le nouvel ERP exige, pour chaque ligne du fichier d'import, le montant d'éco-participation de la ligne.
Aujourd'hui il est calculé globalement dans `CalculateurCommande` (`commande.eco_participation`) et perdu au niveau des lignes.

## Impacts

| Couche | Fichier | Changement |
|---|---|---|
| C# — calcul | `commandes/EcoParticipation.cs` (nouveau) | `DeLaLigne(ligne, article)` = éco-participation de l'article × quantité, arrondie au centime |
| C# — calcul | `commandes/CalculateurCommande.cs` | le total d'éco-participation devient la somme des lignes |
| C# — enregistrement | `commandes/DepotCommandes.cs`, `Program.cs` | `Enregistrer` reçoit le catalogue et écrit l'éco-participation de chaque ligne |
| Base | `base/schema.sql`, `base/donnees.sql` | colonne `ligne_commande.eco_participation` |
| Export | `export/exporteur.py` | colonne `eco_participation` en fin de ligne |
| Tests | `test_caracterisation.py` | à mettre à jour : le format du fichier change volontairement |

## Risques

- **Commandes déjà enregistrées** : la colonne vaut 0 → script de reprise `base/migrations/001_eco_participation_par_ligne.sql`.
- La remise ne s'applique pas à l'éco-participation (règle à confirmer avec le métier ; testée).
- L'ordre des colonnes du fichier change : prévenir l'équipe qui paramètre l'import dans le nouvel ERP.

## Stratégie

1. Calcul C# par ligne, tests d'abord (`EcoParticipationTests`).
2. Colonne en base, puis export, test `test_export_eco.py`.
3. Mise à jour du test de caractérisation, reprise des données existantes.
