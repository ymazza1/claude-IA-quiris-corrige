# RESOLUTION — tp-01 et tp-02 (extraits legacy, dans le chat)

Pas de dépôt de code : on travaille dans claude.ai sur les fichiers de `extraits/`. Ce fichier donne ce qu'une bonne réponse
doit contenir, pour le débrief.

## tp-01 — `remise.vb` (VB.NET)

### Demande naïve

« Explique ce code » donne en général une paraphrase ligne à ligne, sans tableau, sans cas limites, au niveau d'un développeur.

### Demande structurée (exemple)

> Tu es analyste fonctionnel dans une entreprise qui migre son ERP. Contexte : ce traitement VB.NET calcule la remise
> d'une commande ; il sera réécrit dans le nouvel ERP par une équipe qui ne lit pas le VB. Objectif : la liste exhaustive
> des règles de remise. Contraintes : ne rien inventer, citer la ligne de chaque règle, signaler les ambiguïtés.
> Format : un tableau « condition | taux | ligne », puis la liste des cas non couverts.

### Relance utile à montrer

> Avant de répondre, pose-moi les questions dont tu as besoin, et dis-moi ce que tu ne sais pas.

Claude demande en général : le type de client attendu, la période des soldes, l'arrondi voulu. Ce sont les ambiguïtés
qu'on retrouve en « cas non couverts ».

### Règles attendues

| Condition | Effet |
|---|---|
| Client `PRO`, HT > 5 000 € | 12 % |
| Client `PRO`, 1 000 € < HT ≤ 5 000 € | 8 % |
| Client `PRO`, HT ≤ 1 000 € | 5 % |
| Client `PART`, HT > 1 500 € | 3 % |
| Commande à partir du 10 janvier (jusqu'au 31) | + 10 points |
| Code client commençant par `H` | + 2 points |
| Plafond | 15 % |

### Cas non couverts / ambiguïtés à faire sortir

- Type client autre que `PRO` / `PART` (ou en minuscules) → 0 %, silencieusement.
- `codeClient` vide (`Nothing`) → exception.
- Les soldes n'ont pas de date de fin hors janvier, et toutes les années sont concernées.
- Montant négatif (avoir) → remise négative.
- `Math.Round` arrondit au pair en .NET (0,125 → 0,12) : différent d'un arrondi commercial.

### Bonus `stock.p` (Progress ABL)

Alerte si stock disponible − réservé < seuil ; seuil = conso moyenne × délai fournisseur, doublé pour les meubles ;
quantité proposée = 2 × seuil − disponible. Risques : `iSeuil` entier (arrondi de la conso décimale), article sans fiche stock
ignoré sans trace, alertes recréées à chaque passage (doublons).

## tp-02 — `cloture_mensuelle.sql` (T-SQL)

### Rôle (5 lignes)

Le 1er du mois, recalcule les ventes du mois précédent par magasin et famille d'articles, remplace l'agrégat existant,
marque les commandes du mois comme clôturées puis déclenche l'envoi du reporting.

### Entrées, sorties, dépendances

| Type | Élément |
|---|---|
| Paramètre | `@mois` (défaut : mois précédent) |
| Tables lues | `commande`, `ligne_commande`, `article` |
| Tables écrites | `ventes_mensuelles` (DELETE + INSERT), `commande.cloturee` (UPDATE) |
| Appel externe | `dbo.ps_envoi_reporting` |
| Déclencheur | Agent SQL Server, le 1er du mois |

### Zones à risque attendues

1. **Dernier jour du mois perdu** : `@fin` est un `DATETIME` à minuit (`EOMONTH`) ; `BETWEEN @debut AND @fin` exclut
   les commandes du dernier jour après 00:00 si `date_commande` porte l'heure.
2. **Statut NULL** : `c.statut <> 'ANNULEE'` exclut aussi les commandes dont le statut est NULL.
3. **Incohérence** : l'UPDATE clôture aussi les commandes annulées (pas de filtre sur le statut).
4. **Pas de transaction** : si l'INSERT échoue après le DELETE, le mois disparaît du reporting.
5. **Commandes web** : `magasin_id` NULL → regroupées sous une ligne NULL.
6. **Requête lourde** si `date_commande` n'est pas indexée.

### Erreur classique de Claude à faire écarter

« `RAISERROR` arrête la procédure » : **faux**, avec une sévérité de 10 c'est un simple message d'information ; l'envoi du
reporting part quand même. Si Claude ne se trompe pas, lui demander de justifier chaque risque par la ligne concernée et faire
vérifier une affirmation par le groupe (par exemple le comportement de `EOMONTH` avec `DATETIME`).

### Bonus `import_tarifs.bas` (VBA Access)

Met à jour le prix des articles existants, crée les autres. Risques : libellé avec apostrophe → SQL cassé (concaténation),
ligne vide → `champs(2)` hors limites, aucune gestion d'erreur ni transaction (import à moitié fait), pas d'`Option Explicit`.

### Pour aller plus loin : un Projet « Migration ERP »

Créer un Projet dans claude.ai, déposer les quatre extraits (et, en entreprise, la documentation de l'éditeur, le schéma)
dans sa base de connaissances, ajouter l'instruction « tu es analyste de migration ; cite toujours le fichier et la ligne ».
Montrer qu'une nouvelle conversation du Projet connaît déjà les extraits sans les recoller.

### Bonus « votre code »

Rappel avant de coller : retirer noms de clients, identifiants, mots de passe, chaînes de connexion, adresses de serveurs.
Vérifier le type de compte (Team / Enterprise : pas d'entraînement sur les données).
