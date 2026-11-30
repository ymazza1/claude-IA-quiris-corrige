import sys
from pathlib import Path

from base import CHEMIN_PAR_DEFAUT, creer_base
from export.exporteur import exporter

base = sys.argv[1] if len(sys.argv) > 1 else str(CHEMIN_PAR_DEFAUT)
sortie = sys.argv[2] if len(sys.argv) > 2 else "sortie/import_erp.csv"
if not Path(base).exists():
    creer_base(base)
nb = exporter(base, sortie)
print(str(nb) + " lignes exportees dans " + sortie)
