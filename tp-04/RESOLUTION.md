# RESOLUTION — tp-04 Corriger, refactorer, optimiser

Démo live sur `apprenant/tp-04` dans Claude Code. Au départ : `python -m pytest` → 4 rouges (3 dans `test_tva`, 1 dans `test_performance` bonus) ;
`dotnet test` → 13 rouges (`FraisLivraisonTests`).

**Avant** : `git switch -c tp-04`, mode Manuel (ou Modifs acceptées, et relecture du diff ensuite).

## Étape 1 — Bug de TVA (Python)

**Geste** : donner le ticket, pas la solution.

> Ticket compta : sur le fichier d'import, la TVA de certaines lignes est fausse d'un centime (ex. commande 1001,
> lampe : 6.66 au lieu de 6.67). Reproduis le problème avec export/tests/test_tva.py, explique la cause,
> puis corrige-le sans changer le format du fichier. Lance les tests.

**Cause** : `tva = int(ht * a[1] * 100) / 100` tronque (et calcule en `float`). 33,33 × 0,20 = 6,666 → 6,66.
**Code ajouté** (`export/exporteur.py`) :

```python
from decimal import ROUND_HALF_UP, Decimal

def arrondir(montant):
    return float(Decimal(str(montant)).quantize(Decimal("0.01"), rounding=ROUND_HALF_UP))

def calculer_tva(montant_ht, taux):
    return arrondir(Decimal(str(montant_ht)) * Decimal(str(taux)))
```

et, dans **les deux** branches `WEB` et `MAGASIN` : `tva = calculer_tva(ht, a[1])`, `ttc = arrondir(Decimal(str(ht)) + Decimal(str(tva)))`.

**Tests au vert** : `test_tva.py` (3 tests, dont une ligne magasin). **Le test de caractérisation passe au rouge : c'est voulu.**
Faire mettre à jour `ATTENDU_1001` (6.67 / 40.0 et 4.97 / 29.81) en expliquant pourquoi : il figeait le bug.

## Étape 2 — Refactoring C# : `FraisLivraison`

> Dans CalculateurCommande.Calculer, extrais le calcul des frais de port dans FraisLivraison.Calculer
> (signature existante). Remplace les nombres magiques par des constantes nommées. Le comportement ne doit
> pas changer : tous les tests existants doivent rester verts. Lance dotnet test.

**Code ajouté** : `commandes/FraisLivraison.cs` du corrigé (table `TarifsWeb` par zone, seuils nommés, `switch` sur le canal) ;
dans `CalculateurCommande` le bloc de 30 lignes devient :

```csharp
decimal port = FraisLivraison.Calculer(cmd.Canal, client.Zone, poids, ht, cmd.LivraisonDomicile);
```

**Tests au vert** : `FraisLivraisonTests` (13 cas) ; `CalculateurCommandeTests` et `CaracterisationCommandesTests` restent verts :
c'est le filet posé au tp-03.

## Bonus — Requête N+1 et duplication

> L'export lance une requête par ligne et par client. Remplace-les par une seule requête avec jointures.
> test_performance.py doit passer.

**Code** : `REQUETE_LIGNES` (jointure `commande` / `client` / `ligne_commande` / `article`), `formater_ligne` ; 1 seul `SELECT`.

**Point de débrief — même résultat ?** La jointure interne ne se comporte pas comme le legacy sur un cas limite.
Vérifié : avec une ligne de commande dont l'article a été supprimé, le legacy **plante** (`TypeError: 'NoneType' object is not
subscriptable`) ; le corrigé exporte **7 lignes sur 8 sans rien signaler**. Les tests sont verts dans les deux cas : aucun ne
couvre ce cas. C'est la slide « Optimiser : une requête au lieu de N+1 ». Question au groupe : lequel des deux comportements
veut-on ? (Ni l'un ni l'autre : une erreur explicite, avec la ligne fautive.)

Les branches `WEB` / `MAGASIN` ne diffèrent que par le code canal → table `CODES_CANAL = {"WEB": "WEB", "MAGASIN": "MAG"}`.
N+1 et duplication sont traités ensemble dans le même bonus (fonction `formater_ligne`).

## Bonus — Index

> Analyse le plan d'exécution (EXPLAIN QUERY PLAN) de la lecture des lignes d'une commande et propose un index.

Ajout dans `base/schema.sql` : `CREATE INDEX idx_ligne_commande_numero ON ligne_commande(numero_commande);`

## Bonus — Commit

```powershell
git status
git diff                    # relu fichier par fichier, avec Claude si besoin : « explique-moi ce diff »
git add -A
```

> Rédige le message de commit de ces modifications : une ligne de résumé, puis le détail par fichier.

Puis `git commit`. Message attendu, par exemple : « Corrige l'arrondi de TVA de l'export et extrait FraisLivraison ».
Montrer le retour arrière possible : `git log`, `git switch -` (revenir sur la branche principale), `git diff main`.

## Pièges fréquents

- Claude corrige avec `round()` : Python arrondit au pair (`round(0.125, 2) == 0.12`) et en flottant. Demander « arrondi commercial,
  avec Decimal » et faire ajouter un cas limite.
- Claude ne corrige qu'une des deux branches (WEB) : `test_la_tva_est_aussi_juste_pour_les_commandes_magasin` reste rouge
  (lampe de la commande magasin 1002). Bon moment pour montrer le risque de la duplication → bonus duplication.
- Claude modifie les tests pour les faire passer (`ATTENDU_1001`) **avant** de corriger le code : refuser, l'ordre compte.
- Refactoring C# : Claude « améliore » aussi la TVA ou la fidélité → hors périmètre, revenir au périmètre demandé.
- Rappel : les tests bonus (`test_performance`) restent rouges si on ne fait pas le bonus.
