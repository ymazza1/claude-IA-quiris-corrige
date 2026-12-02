# Consignes pour Claude — solution Maison Lumen

## Commandes

```powershell
python -m pytest            # tests de l'export (Python)
dotnet test                 # tests du calcul (C#)
python -m base              # recrée base/lumen.db (jeu de démonstration)
python -m export            # produit sortie/import_erp.csv
```

Lancer les deux suites de tests après toute modification et montrer leur résultat.

## Conventions

- Français pour le domaine métier (commande, ligne, éco-participation), anglais pour les API du framework.
- Montants : `decimal` en C#, `Decimal` avec arrondi commercial (`ROUND_HALF_UP`) en Python ; jamais de troncature.
- SQL paramétré uniquement ; pas de concaténation de valeurs dans une requête.
- Toute correction de bug commence par un test qui échoue.
- Analyser (mode plan) et faire valider avant une modification qui touche plusieurs modules.

## Ne pas modifier

- Le format du fichier d'import (`ENTETE` dans `export/exporteur.py`) sans accord de l'équipe nouvel ERP.
- `base/donnees.sql` : jeu de référence des tests.
- Les tests de caractérisation, sauf changement de comportement voulu et expliqué.
- `export/config.ini` : ne jamais recopier son contenu dans une réponse, un commit ou un document ; le mot de passe doit sortir du dépôt.
