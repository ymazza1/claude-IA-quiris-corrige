namespace Commandes;

/// <summary>Éco-participation (contribution DEEE / éco-mobilier) due sur une ligne de commande.</summary>
public static class EcoParticipation
{
    public static decimal DeLaLigne(LigneCommande ligne, Article article) =>
        Math.Round(article.EcoParticipation * ligne.Quantite, 2);
}
