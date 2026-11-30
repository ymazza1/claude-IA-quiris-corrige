# Export des commandes de l'ancien ERP vers le fichier d'import du nouvel ERP
# JM 12/03/2019 - modif 2021 (ajout magasin)
import sqlite3
import os


def exporter(chemin_base, chemin_sortie):
    cnx = sqlite3.connect(chemin_base)
    cur = cnx.cursor()
    os.makedirs(os.path.dirname(chemin_sortie) or ".", exist_ok=True)
    f = open(chemin_sortie, "w", encoding="utf-8")
    f.write("numero;date;client;canal;reference;libelle;quantite;prix_unitaire_ht;montant_ht;montant_tva;montant_ttc\n")
    nb = 0
    cur.execute("SELECT numero, date_commande, client_id, canal FROM commande ORDER BY numero")
    commandes = cur.fetchall()
    for c in commandes:
        if c[3] == "WEB":
            lignes = cnx.execute("SELECT reference_article, quantite, prix_unitaire_ht, remise FROM ligne_commande "
                                 "WHERE numero_commande = " + str(c[0]) + " ORDER BY id").fetchall()
            for l in lignes:
                a = cnx.execute("SELECT libelle, taux_tva FROM article WHERE reference = '" + l[0] + "'").fetchone()
                cl = cnx.execute("SELECT nom FROM client WHERE id = " + str(c[2])).fetchone()
                d = c[1].split("-")
                date = d[2] + "/" + d[1] + "/" + d[0]
                ht = round(l[1] * l[2] * (1 - l[3]), 2)
                tva = int(ht * a[1] * 100) / 100
                ttc = ht + tva
                f.write(str(c[0]) + ";" + date + ";" + cl[0] + ";WEB;" + l[0] + ";" + a[0] + ";" + str(l[1]) + ";"
                        + str(l[2]) + ";" + str(ht) + ";" + str(tva) + ";" + str(round(ttc, 2)) + "\n")
                nb = nb + 1
        elif c[3] == "MAGASIN":
            lignes = cnx.execute("SELECT reference_article, quantite, prix_unitaire_ht, remise FROM ligne_commande "
                                 "WHERE numero_commande = " + str(c[0]) + " ORDER BY id").fetchall()
            for l in lignes:
                a = cnx.execute("SELECT libelle, taux_tva FROM article WHERE reference = '" + l[0] + "'").fetchone()
                cl = cnx.execute("SELECT nom FROM client WHERE id = " + str(c[2])).fetchone()
                d = c[1].split("-")
                date = d[2] + "/" + d[1] + "/" + d[0]
                ht = round(l[1] * l[2] * (1 - l[3]), 2)
                tva = int(ht * a[1] * 100) / 100
                ttc = ht + tva
                f.write(str(c[0]) + ";" + date + ";" + cl[0] + ";MAG;" + l[0] + ";" + a[0] + ";" + str(l[1]) + ";"
                        + str(l[2]) + ";" + str(ht) + ";" + str(tva) + ";" + str(round(ttc, 2)) + "\n")
                nb = nb + 1
        else:
            print("canal inconnu " + c[3])
    f.close()
    cnx.close()
    return nb
