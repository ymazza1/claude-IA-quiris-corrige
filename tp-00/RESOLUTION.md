# RESOLUTION — tp-00 Préparer son poste

Pas de code à écrire : les tests sont verts dès le départ. Objectif : tout le monde est prêt à 12h30.

## Étape 1 — Claude Code

- **Claude Desktop** (recommandé pour les non-développeurs) : onglet **Code**, ouvrir le dossier du dépôt.
- **VS Code** : extension « Claude Code » (Anthropic), icône dans la barre latérale.
- Se connecter avec le compte de l'entreprise ; vérifier le modèle et le quota avec `/status`.
- **Mode de permission : Manuel.** Dans VS Code et le terminal, Claude Code démarre en mode Auto : il agirait sans demander.
  Changer le mode avec le sélecteur (Desktop, VS Code) ou Maj+Tab (terminal). On passera en Plan quand le TP le demande.

## Étape 2 — Solution

```powershell
git clone <url-du-depot-apprenant> maison-lumen
cd maison-lumen\tp-00
python -m pip install -r requirements.txt
dotnet restore
```

## Étape 3 — Vérification

```powershell
python -m pytest        # 4 passed
dotnet test             # 4 réussis
python -m export        # 7 lignes exportees dans sortie/import_erp.csv
```

Ouvrir `sortie/import_erp.csv` (dans VS Code ou Excel : séparateur `;`).

## Bonus — Premier échange

> Que fait ce projet ? Ne modifie rien.

Faire remarquer que Claude lit les fichiers avant de répondre, et lui demander d'où il tient chaque affirmation.

## Pièges fréquents

- `python` introuvable sous Windows : essayer `py`, ou réinstaller Python en cochant « Add to PATH ».
- `dotnet restore` échoue : proxy de l'entreprise ou nuget.org bloqué → à valider avec la DSI **avant** la session.
- `dotnet test` sans résultat : lancer depuis `tp-00` (le dossier qui contient `MaisonLumen.sln` et `global.json`).
- Mode resté sur Auto : Claude modifie sans demander, le stagiaire ne voit rien passer. Vérifier le mode de chacun avant le tp-03.
- Variable d'environnement `ANTHROPIC_API_KEY` présente : Claude Code l'utilise à la place de l'abonnement → la supprimer.
