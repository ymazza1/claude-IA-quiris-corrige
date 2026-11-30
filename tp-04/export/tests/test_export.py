from export.exporteur import exporter


def lire(chemin):
    return chemin.read_text(encoding="utf-8").splitlines()


def test_exporte_une_ligne_par_ligne_de_commande(base_demo, tmp_path):
    sortie = tmp_path / "import.csv"
    assert exporter(str(base_demo), str(sortie)) == 7
    assert len(lire(sortie)) == 1 + 7


def test_le_fichier_commence_par_l_entete_du_nouvel_erp(base_demo, tmp_path):
    sortie = tmp_path / "import.csv"
    exporter(str(base_demo), str(sortie))
    assert lire(sortie)[0].startswith("numero;date;client;canal;reference")


def test_les_dates_sont_au_format_francais(base_demo, tmp_path):
    sortie = tmp_path / "import.csv"
    exporter(str(base_demo), str(sortie))
    assert lire(sortie)[1].split(";")[1] == "14/03/2026"


def test_les_commandes_magasin_ont_le_code_canal_mag(base_demo, tmp_path):
    sortie = tmp_path / "import.csv"
    exporter(str(base_demo), str(sortie))
    canaux = {ligne.split(";")[0]: ligne.split(";")[3] for ligne in lire(sortie)[1:]}
    assert canaux == {"1001": "WEB", "1002": "MAG", "1003": "WEB"}
