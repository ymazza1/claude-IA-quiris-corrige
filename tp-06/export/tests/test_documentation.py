"""Définition de fini de la documentation : les sections attendues existent. Leur qualité, elle, se relit."""
from pathlib import Path

import pytest

RACINE = Path(__file__).resolve().parents[2]

SECTIONS_ATTENDUES = {
    "README.md": ["Installation", "Utilisation", "Architecture"],
    "docs/exploitation.md": ["Lancer l'export", "Contrôler le fichier", "En cas d'erreur"],
    "CLAUDE.md": ["Commandes", "Conventions", "Ne pas modifier"],
}


def titres(chemin):
    return [ligne.lstrip("#").strip().lower() for ligne in chemin.read_text(encoding="utf-8").splitlines()
            if ligne.startswith("#")]


@pytest.mark.parametrize("fichier, sections", SECTIONS_ATTENDUES.items())
def test_le_document_contient_les_sections_attendues(fichier, sections):
    chemin = RACINE / fichier
    assert chemin.exists(), f"{fichier} est absent"
    manquantes = [s for s in sections if not any(s.lower() in t for t in titres(chemin))]
    assert not manquantes, f"{fichier} : sections manquantes {manquantes}"
