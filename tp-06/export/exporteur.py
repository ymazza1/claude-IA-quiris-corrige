"""Export des commandes de l'ancien ERP vers le fichier d'import du nouvel ERP."""
import os
import sqlite3
from decimal import ROUND_HALF_UP, Decimal

ENTETE = ("numero;date;client;canal;reference;libelle;quantite;prix_unitaire_ht;"
          "montant_ht;montant_tva;montant_ttc;eco_participation")
CODES_CANAL = {"WEB": "WEB", "MAGASIN": "MAG"}

# Une seule requête pour tout l'export (au lieu d'une requête par ligne et par client)
REQUETE_LIGNES = """
    SELECT c.numero, c.date_commande, cl.nom, c.canal,
           l.reference_article, a.libelle, l.quantite, l.prix_unitaire_ht, l.remise, a.taux_tva,
           l.eco_participation
    FROM commande c
    JOIN client cl ON cl.id = c.client_id
    JOIN ligne_commande l ON l.numero_commande = c.numero
    JOIN article a ON a.reference = l.reference_article
    ORDER BY c.numero, l.id
"""


def arrondir(montant):
    """Arrondi commercial au centime (0,005 → 0,01), sans erreur de flottant."""
    return float(Decimal(str(montant)).quantize(Decimal("0.01"), rounding=ROUND_HALF_UP))


def calculer_tva(montant_ht, taux):
    return arrondir(Decimal(str(montant_ht)) * Decimal(str(taux)))


def date_francaise(date_iso):
    annee, mois, jour = date_iso.split("-")
    return f"{jour}/{mois}/{annee}"


def formater_ligne(numero, date_iso, client, canal, reference, libelle, quantite, prix_unitaire, remise, taux_tva,
                   eco_participation):
    montant_ht = arrondir(quantite * prix_unitaire * (1 - remise))
    montant_tva = calculer_tva(montant_ht, taux_tva)
    montant_ttc = arrondir(Decimal(str(montant_ht)) + Decimal(str(montant_tva)))
    colonnes = [numero, date_francaise(date_iso), client, CODES_CANAL[canal], reference, libelle, quantite,
                prix_unitaire, montant_ht, montant_tva, montant_ttc, arrondir(eco_participation)]
    return ";".join(str(colonne) for colonne in colonnes)


def exporter(chemin_base, chemin_sortie):
    """Écrit le fichier d'import et renvoie le nombre de lignes exportées."""
    connexion = sqlite3.connect(chemin_base)
    try:
        lignes = connexion.execute(REQUETE_LIGNES).fetchall()
    finally:
        connexion.close()
    os.makedirs(os.path.dirname(chemin_sortie) or ".", exist_ok=True)
    nb = 0
    with open(chemin_sortie, "w", encoding="utf-8") as fichier:
        fichier.write(ENTETE + "\n")
        for ligne in lignes:
            canal = ligne[3]
            if canal not in CODES_CANAL:
                print("canal inconnu " + canal)
                continue
            fichier.write(formater_ligne(*ligne) + "\n")
            nb += 1
    return nb
