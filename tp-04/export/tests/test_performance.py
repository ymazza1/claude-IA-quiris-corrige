"""Bonus : l'export ne doit pas lancer une requête par ligne (problème N+1)."""
import sqlite3

from export import exporteur

VRAI_CONNECT = sqlite3.connect


def test_l_export_lance_au_plus_deux_requetes(base_demo, tmp_path, monkeypatch):
    requetes = []

    def connect_trace(*args, **kwargs):
        connexion = VRAI_CONNECT(*args, **kwargs)
        connexion.set_trace_callback(
            lambda sql: requetes.append(sql) if sql.lstrip().upper().startswith("SELECT") else None)
        return connexion

    monkeypatch.setattr(exporteur.sqlite3, "connect", connect_trace)
    exporteur.exporter(str(base_demo), str(tmp_path / "import.csv"))
    assert len(requetes) <= 2, f"{len(requetes)} requêtes SELECT exécutées"
