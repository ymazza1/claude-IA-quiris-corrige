"""Évolution demandée par le nouvel ERP : l'éco-participation détaillée par ligne."""
from export.exporteur import exporter


def exporter_lignes(base, dossier):
    sortie = dossier / "import.csv"
    exporter(str(base), str(sortie))
    return [ligne.split(";") for ligne in sortie.read_text(encoding="utf-8").splitlines()]


def test_l_entete_se_termine_par_l_eco_participation(base_demo, tmp_path):
    assert exporter_lignes(base_demo, tmp_path)[0][-1] == "eco_participation"


def test_chaque_ligne_porte_son_eco_participation(base_demo, tmp_path):
    eco = {(c[0], c[4]): c[-1] for c in exporter_lignes(base_demo, tmp_path)[1:]}
    assert eco[("1001", "LAM-SOL")] == "0.25"
    assert eco[("1001", "COU-LIN")] == "0.0"
    assert eco[("1003", "BIB-ARC")] == "8.0"   # 2 × 4,00 €
