"""Base SQLite partagée par le module commandes (C#) et le module export (Python)."""
import sqlite3
from pathlib import Path

DOSSIER = Path(__file__).parent
CHEMIN_PAR_DEFAUT = DOSSIER / "lumen.db"


def creer_base(chemin=CHEMIN_PAR_DEFAUT):
    """(Re)crée la base à partir de schema.sql et donnees.sql."""
    chemin = Path(chemin)
    if chemin.exists():
        chemin.unlink()
    connexion = sqlite3.connect(chemin)
    try:
        connexion.executescript((DOSSIER / "schema.sql").read_text(encoding="utf-8"))
        connexion.executescript((DOSSIER / "donnees.sql").read_text(encoding="utf-8"))
        connexion.commit()
    finally:
        connexion.close()
    return chemin
