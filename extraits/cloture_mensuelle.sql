-- Clôture mensuelle des ventes - lancée le 1er de chaque mois par l'Agent SQL Server
CREATE PROCEDURE dbo.ps_cloture_mensuelle
    @mois DATE = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @mois IS NULL SET @mois = DATEADD(MONTH, -1, GETDATE());

    DECLARE @annee INT = YEAR(@mois);
    DECLARE @numero_mois INT = MONTH(@mois);
    DECLARE @debut DATETIME = DATEFROMPARTS(@annee, @numero_mois, 1);
    DECLARE @fin DATETIME = EOMONTH(@mois);

    DELETE FROM dbo.ventes_mensuelles WHERE annee = @annee AND mois = @numero_mois;

    INSERT INTO dbo.ventes_mensuelles (annee, mois, magasin_id, famille, ca_ht, nb_commandes)
    SELECT @annee, @numero_mois, c.magasin_id, a.famille,
           SUM(l.quantite * l.prix_unitaire_ht * (1 - l.remise)),
           COUNT(DISTINCT c.numero)
    FROM dbo.commande c
    JOIN dbo.ligne_commande l ON l.numero_commande = c.numero
    JOIN dbo.article a ON a.reference = l.reference_article
    WHERE c.date_commande BETWEEN @debut AND @fin
      AND c.statut <> 'ANNULEE'
    GROUP BY c.magasin_id, a.famille;

    UPDATE dbo.commande SET cloturee = 1
    WHERE date_commande BETWEEN @debut AND @fin;

    IF @@ROWCOUNT = 0
        RAISERROR('Aucune commande a cloturer', 10, 1);

    EXEC dbo.ps_envoi_reporting @annee = @annee, @mois = @numero_mois;
END
