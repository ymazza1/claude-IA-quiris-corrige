# RESOLUTION — tp-06 Documenter et capitaliser

Démo live sur `apprenant/tp-06`. Au départ : `test_documentation.py` → 3 rouges (README sans sections, `docs/exploitation.md` et `CLAUDE.md` absents).

## Étape 1 — README

> Réécris README.md pour un développeur qui découvre la solution : Installation (prérequis, commandes),
> Utilisation (tableau des commandes), Architecture (schéma Mermaid et rôle de chaque dossier). Appuie-toi sur
> docs/cartographie.md. Vérifie chaque commande en la lançant.

**Résultat** : `README.md` du corrigé. **À relire** : les commandes ont-elles vraiment été lancées ? (`python -m export`, `dotnet run --project commandes`).

## Étape 2 — Procédure d'exploitation

> Rédige docs/exploitation.md pour l'équipe support, qui n'est pas développeuse : Lancer l'export, Contrôler le
> fichier, En cas d'erreur (tableau symptôme / cause / action). Provoque toi-même les erreurs pour citer les vrais messages.

**Résultat** : `docs/exploitation.md` du corrigé. Les trois messages (`no such table: commande`, `canal inconnu …`, `0 lignes exportees`)
ont été provoqués et relevés, pas inventés : c'est le point à faire vérifier.

## Étape 3 — CLAUDE.md

> Écris le CLAUDE.md de l'équipe : Commandes, Conventions (montants, SQL, tests), Ne pas modifier.

**Résultat** : `CLAUDE.md` du corrigé. **Démonstration** : ouvrir une nouvelle session et demander « quelles commandes lancer
après une modification ? » → Claude répond depuis le CLAUDE.md.
**Tests au vert** : `test_documentation.py` (3 cas).

## Bonus

- **Commentaires** : commentaires XML sur `CalculateurCommande` et `DepotCommandes` ; docstrings de `exporteur.py`.
  Consigne : commenter le *pourquoi* (arrondi commercial, jointure unique), pas le *quoi*.
- **Mode opératoire Word** : ouvrir Word, extension Claude, « transforme cette procédure en mode opératoire illustré,
  un tableau par étape » en collant `docs/exploitation.md` ; les modifications arrivent en suivi des modifications.
  Vérifier en amont que l'extension est autorisée par l'admin Microsoft 365 du client.

## Pièges fréquents

- Le test passe avec des sections vides : il ne vérifie que les titres. Faire relire le contenu par le binôme.
- Claude documente des commandes qui n'existent pas (`npm`, `make`) ou des options imaginaires : exiger l'exécution.
- CLAUDE.md trop long, recopie du README : il doit contenir des **consignes** pour Claude, pas une présentation.
