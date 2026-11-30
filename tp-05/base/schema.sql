-- Schéma de l'ancien ERP (extrait)
CREATE TABLE client (
    id INTEGER PRIMARY KEY,
    nom TEXT NOT NULL,
    carte_fidelite INTEGER NOT NULL DEFAULT 0,
    zone INTEGER NOT NULL
);

CREATE TABLE article (
    reference TEXT PRIMARY KEY,
    libelle TEXT NOT NULL,
    prix_ht REAL NOT NULL,
    poids_kg REAL NOT NULL,
    eco_participation REAL NOT NULL DEFAULT 0,
    taux_tva REAL NOT NULL DEFAULT 0.20
);

CREATE TABLE commande (
    numero INTEGER PRIMARY KEY,
    date_commande TEXT NOT NULL,
    client_id INTEGER NOT NULL REFERENCES client(id),
    canal TEXT NOT NULL,
    livraison_domicile INTEGER NOT NULL DEFAULT 0,
    total_ht REAL,
    eco_participation REAL,
    frais_livraison REAL,
    total_tva REAL,
    total_ttc REAL
);

CREATE TABLE ligne_commande (
    id INTEGER PRIMARY KEY,
    numero_commande INTEGER NOT NULL REFERENCES commande(numero),
    reference_article TEXT NOT NULL REFERENCES article(reference),
    quantite INTEGER NOT NULL,
    prix_unitaire_ht REAL NOT NULL,
    remise REAL NOT NULL DEFAULT 0,
    eco_participation REAL NOT NULL DEFAULT 0
);

-- Index pour les lectures de lignes par commande (export, tp-04)
CREATE INDEX idx_ligne_commande_numero ON ligne_commande(numero_commande);
