"""Ticket compta : écarts d'un centime sur la TVA du fichier d'import."""
from export.exporteur import exporter


def colonnes_par_ligne(base, dossier):
    sortie = dossier / "import.csv"
    exporter(str(base), str(sortie))
    lignes = [ligne.split(";") for ligne in sortie.read_text(encoding="utf-8").splitlines()[1:]]
    return {(c[0], c[4]): c for c in lignes}


def test_la_tva_est_arrondie_au_centime_le_plus_proche(base_demo, tmp_path):
    lignes = colonnes_par_ligne(base_demo, tmp_path)
    assert lignes[("1001", "LAM-SOL")][9] == "6.67"   # 33,33 × 20 % = 6,666
    assert lignes[("1001", "COU-LIN")][9] == "4.97"   # 24,84 × 20 % = 4,968
    assert lignes[("1003", "BIB-ARC")][9] == "99.67"  # 498,34 × 20 % = 99,668


def test_la_tva_est_aussi_juste_pour_les_commandes_magasin(base_demo, tmp_path):
    lignes = colonnes_par_ligne(base_demo, tmp_path)
    assert lignes[("1002", "LAM-SOL")][9] == "6.67"


def test_le_ttc_est_le_ht_plus_la_tva_arrondie(base_demo, tmp_path):
    lignes = colonnes_par_ligne(base_demo, tmp_path)
    assert lignes[("1001", "LAM-SOL")][10] == "40.0"
    assert lignes[("1001", "COU-LIN")][10] == "29.81"
