"""Test de caractérisation : fige le comportement ACTUEL de l'export avant toute modification.

Il ne dit pas que ce comportement est juste : seulement qu'il ne doit pas changer par accident.
"""
from export.exporteur import exporter

# Mis à jour au tp-04 (la caractérisation figeait le bug de TVA) et au tp-05 (colonne eco_participation)
ATTENDU_1001 = [
    "1001;14/03/2026;Durand Sophie;WEB;LAM-SOL;Lampe à poser Sol;1;33.33;33.33;6.67;40.0;0.25",
    "1001;14/03/2026;Durand Sophie;WEB;COU-LIN;Coussin lin naturel;2;12.42;24.84;4.97;29.81;0.0",
]


def test_l_export_de_la_commande_1001_ne_change_pas(base_demo, tmp_path):
    sortie = tmp_path / "import.csv"
    exporter(str(base_demo), str(sortie))
    lignes = sortie.read_text(encoding="utf-8").splitlines()
    assert [ligne for ligne in lignes if ligne.startswith("1001;")] == ATTENDU_1001
