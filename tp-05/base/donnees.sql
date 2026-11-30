-- Jeu de données de démonstration
INSERT INTO client (id, nom, carte_fidelite, zone) VALUES
    (1, 'Durand Sophie', 1, 1),
    (2, 'Martin Paul', 0, 2),
    (3, 'Leroy Camille', 1, 3);

INSERT INTO article (reference, libelle, prix_ht, poids_kg, eco_participation, taux_tva) VALUES
    ('CAN-OSLO', 'Canapé 3 places Oslo', 699.17, 45.0, 8.50, 0.20),
    ('TAB-NOVA', 'Table basse Nova chêne', 124.92, 18.0, 2.00, 0.20),
    ('LAM-SOL', 'Lampe à poser Sol', 33.33, 2.5, 0.25, 0.20),
    ('COU-LIN', 'Coussin lin naturel', 12.42, 0.6, 0.00, 0.20),
    ('BIB-ARC', 'Bibliothèque Arc', 249.17, 32.0, 4.00, 0.20);

INSERT INTO commande (numero, date_commande, client_id, canal, livraison_domicile,
                      total_ht, eco_participation, frais_livraison, total_tva, total_ttc) VALUES
    (1001, '2026-03-14', 1, 'WEB', 0, 58.17, 0.25, 4.90, 12.66, 75.98),
    (1002, '2026-03-15', 2, 'MAGASIN', 1, 777.21, 8.75, 59.00, 168.99, 1013.95),
    (1003, '2026-03-20', 3, 'WEB', 0, 505.09, 8.25, 79.90, 118.65, 711.89);

INSERT INTO ligne_commande (numero_commande, reference_article, quantite, prix_unitaire_ht, remise, eco_participation) VALUES
    (1001, 'LAM-SOL', 1, 33.33, 0, 0.25),
    (1001, 'COU-LIN', 2, 12.42, 0, 0),
    (1002, 'CAN-OSLO', 1, 699.17, 0, 8.50),
    (1002, 'COU-LIN', 4, 12.42, 0.10, 0),
    (1002, 'LAM-SOL', 1, 33.33, 0, 0.25),
    (1003, 'BIB-ARC', 2, 249.17, 0, 8.00),
    (1003, 'LAM-SOL', 1, 33.33, 0, 0.25);
