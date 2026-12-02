# RESOLUTION — tp-05 Faire évoluer : éco-participation par ligne

Démo live sur `apprenant/tp-05`. Au départ : `python -m pytest` → 2 rouges (`test_export_eco.py`) ; `dotnet test` → 4 rouges (`EcoParticipationTests`).

**Avant** : `git switch -c tp-05`.

## Étape 1 — Analyse d'impact (mode plan)

> Demande d'évolution : le nouvel ERP exige l'éco-participation de chaque ligne dans le fichier d'import.
> Sans rien modifier, analyse l'impact : fichiers et tables touchés, risques (données existantes, format du fichier),
> stratégie en étapes testables. Écris le résultat dans docs/evolution-eco.md.

Mode Plan pour cette étape (sélecteur de mode), puis Manuel ou Modifs acceptées pour les étapes 2 et 3.

**Résultat attendu** : `docs/evolution-eco.md` du corrigé. **Valider avec le groupe avant de continuer** : c'est le geste du TP.
Points à faire ressortir : les commandes déjà en base (reprise), le changement de format pour l'équipe qui paramètre l'import.

## Étape 2 — Calcul C#

> Implémente EcoParticipation.DeLaLigne, utilise-la dans CalculateurCommande, puis fais écrire l'éco-participation
> de chaque ligne par DepotCommandes.Enregistrer. Lance dotnet test.

**Code ajouté** :

```csharp
public static decimal DeLaLigne(LigneCommande ligne, Article article) =>
    Math.Round(article.EcoParticipation * ligne.Quantite, 2);
```

`CalculateurCommande` : `eco += EcoParticipation.DeLaLigne(l, a);` ;
`DepotCommandes.Enregistrer(c, t, catalogue)` insère `eco_participation` ; `Program.cs` passe le catalogue.
**Tests au vert** : `EcoParticipationTests` (4), les autres restent verts.

## Étape 3 — Base et export (Python)

> Ajoute la colonne eco_participation à ligne_commande (schéma et jeu de données), puis exporte-la en dernière
> colonne. Lance les tests.

**Code ajouté** : colonne dans `base/schema.sql` ; valeurs dans `base/donnees.sql` (0.25, 0, 8.50, 0, 0.25, 8.00, 0.25) ;
dans `exporteur.py`, `l.eco_participation` dans `REQUETE_LIGNES`, `eco_participation` dans `ENTETE` et en fin de `formater_ligne`.
**Tests au vert** : `test_export_eco.py` (2). **Le test de caractérisation passe au rouge** : faire ajouter `;0.25` et `;0.0`
à `ATTENDU_1001` — changement de format voulu, cette fois.

## Bonus

- **Données existantes** : `base/migrations/001_eco_participation_par_ligne.sql` (`ALTER TABLE` + `UPDATE` depuis `article`).
  Vérifié sur une base au schéma du tp-04 : redonne exactement les valeurs du jeu de données.
- **Revue** : nouvelle session Claude Code, « Relis le diff (git diff) comme un relecteur exigeant : bugs, oublis, tests manquants ».
  Attendu : il signale la règle « remise non appliquée à l'éco-participation » à confirmer avec le métier.

## Pièges fréquents

- Claude saute l'analyse et code directement : refuser, repasser en mode plan. L'analyse **avant** est l'objectif du TP.
- `DepotCommandes` oublié : les tests sont verts mais l'éco-participation n'est jamais écrite en base par la saisie.
  Le montrer : `python -m base`, `dotnet run --project commandes`, puis lire la ligne 1004 en base.
- Claude applique la remise à l'éco-participation : `La_remise_ne_s_applique_pas_a_l_eco_participation` le rattrape.
- Les stagiaires qui n'avaient pas fait les bonus du tp-04 découvrent un export réécrit (jointure) : c'est le corrigé du tp-04.
