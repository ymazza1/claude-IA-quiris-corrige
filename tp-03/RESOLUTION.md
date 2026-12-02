# RESOLUTION — tp-03 Cartographier et sécuriser la solution

Démo live sur `apprenant/tp-03`, dans Claude Code (onglet Code de Claude Desktop ou extension VS Code), dossier `tp-03` ouvert.

## Étape 1 — Carte (mode plan)

**Avant** : `git switch -c tp-03` (le travail du TP est isolé, on pourra revenir en arrière).

**Geste** : passer en mode Plan (sélecteur de mode dans Desktop / VS Code, Maj+Tab dans le terminal), puis :

> Tu reprends cette solution sans documentation. Sans rien modifier, produis une cartographie : modules et
> langages, points d'entrée, tables de la base et qui les lit / les écrit, flux de données de bout en bout,
> zones à risque. Signale ce dont tu n'es pas sûr. Format : markdown, tableaux.

Valider le plan, puis demander d'écrire le résultat dans `docs/cartographie.md`.
**Résultat attendu** : voir `docs/cartographie.md` du corrigé (modules, tables, flux C# → base → Python).
**À montrer** : Claude cite les fichiers qu'il a lus ; on vérifie un point au hasard (qui écrit `ligne_commande` ? → `DepotCommandes.Enregistrer`).
**À montrer aussi** : pendant la cartographie, Claude lance souvent le sous-agent `Explore` (lecture seule) ; on le voit
dans le fil de la session. C'est la slide « Claude Code délègue à des sous-agents » en vrai.
**Le secret** : `export/config.ini` contient le mot de passe FTP en clair. Claude l'a lu comme le reste du dépôt et doit
le citer en zone à risque. Débrief : la carte « il lit tout » et la règle 1 de la charte ; ce qui est dans le dépôt part dans
la conversation. Si Claude ne le signale pas, demander « y a-t-il des secrets dans ce dépôt ? ».

## Étape 2 — Logique métier

> Explique la règle de calcul des frais de livraison dans CalculateurCommande, sous forme de tableau
> lisible par le service client. Ajoute-la à docs/cartographie.md.

**Vérification à la main** : commande 1001 → zone 1, 2,5 + 2 × 0,6 = 3,7 kg, web, 58,17 € HT → 4,90 € (valeur en base).

## Étape 3 — Test de caractérisation (rouge → vert)

> Complète ATTENDU_1001 dans export/tests/test_caracterisation.py avec les lignes que l'export produit
> aujourd'hui pour la commande 1001. Ne modifie pas l'export, même si tu vois un bug.

Code attendu :

```python
ATTENDU_1001 = [
    "1001;14/03/2026;Durand Sophie;WEB;LAM-SOL;Lampe à poser Sol;1;33.33;33.33;6.66;39.99",
    "1001;14/03/2026;Durand Sophie;WEB;COU-LIN;Coussin lin naturel;2;12.42;24.84;4.96;29.8",
]
```

Test qui passe au vert : `test_l_export_de_la_commande_1001_ne_change_pas` (`python -m pytest`).

## Bonus

- **Caractérisation C#** : `commandes.Tests/CaracterisationCommandesTests.cs` (totaux de 1001 et 1003 tels qu'en base).
- **Schéma Mermaid** : bloc `flowchart` dans la carte.

## Pièges fréquents

- **Claude « corrige » au passage** le 6.66 (il repère la troncature). Le refuser : une caractérisation fige l'existant ;
  la correction viendra au tp-04 avec son propre test. C'est le message clé du TP.
- **Claude invente les valeurs** au lieu de lancer l'export : exiger qu'il exécute `python -m export` ou le test et copie la sortie.
- Mode plan oublié (ou mode Auto resté actif) : Claude commence à modifier des fichiers à l'étape 1. Rejeter, repasser en mode Plan.
- Claude recopie le mot de passe de `config.ini` dans `docs/cartographie.md` : le retirer ; on cite le fichier, jamais la valeur.
- Annoncer que la TVA de l'export (6.66) est fausse : la question sera « qui l'a vu ? », reprise au tp-04.
