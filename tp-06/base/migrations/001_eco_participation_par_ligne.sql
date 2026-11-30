-- Reprise des commandes enregistrées avant l'évolution « éco-participation par ligne » (tp-05)
ALTER TABLE ligne_commande ADD COLUMN eco_participation REAL NOT NULL DEFAULT 0;

UPDATE ligne_commande
SET eco_participation = ROUND(quantite * (SELECT a.eco_participation
                                          FROM article a
                                          WHERE a.reference = ligne_commande.reference_article), 2);
