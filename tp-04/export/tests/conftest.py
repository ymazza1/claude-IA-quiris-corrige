import pytest

from base import creer_base


@pytest.fixture
def base_demo(tmp_path):
    """Base de démonstration neuve pour chaque test."""
    return creer_base(tmp_path / "lumen.db")
