using Commandes;

namespace Commandes.Tests;

public class EcoParticipationTests
{
    private static readonly Article Canape = new("CAN-OSLO", "Canapé 3 places Oslo", 699.17m, 45.0m, 8.50m, 0.20m);
    private static readonly Article Bibliotheque = new("BIB-ARC", "Bibliothèque Arc", 249.17m, 32.0m, 4.00m, 0.20m);
    private static readonly Article Lampe = new("LAM-SOL", "Lampe à poser Sol", 33.33m, 2.5m, 0.25m, 0.20m);
    private static readonly Article Coussin = new("COU-LIN", "Coussin lin naturel", 12.42m, 0.6m, 0.00m, 0.20m);

    [Fact]
    public void L_eco_participation_d_une_ligne_est_celle_de_l_article_multipliee_par_la_quantite()
    {
        Assert.Equal(8.00m, EcoParticipation.DeLaLigne(new LigneCommande("BIB-ARC", 2, 249.17m), Bibliotheque));
    }

    [Fact]
    public void Un_article_sans_eco_participation_donne_zero()
    {
        Assert.Equal(0m, EcoParticipation.DeLaLigne(new LigneCommande("COU-LIN", 4, 12.42m, 0.10m), Coussin));
    }

    [Fact]
    public void La_remise_ne_s_applique_pas_a_l_eco_participation()
    {
        Assert.Equal(8.50m, EcoParticipation.DeLaLigne(new LigneCommande("CAN-OSLO", 1, 699.17m, 0.10m), Canape));
    }

    [Fact]
    public void Le_total_de_la_commande_est_la_somme_des_eco_participations_des_lignes()
    {
        var catalogue = new Dictionary<string, Article> { ["BIB-ARC"] = Bibliotheque, ["LAM-SOL"] = Lampe };
        var lignes = new[] { new LigneCommande("BIB-ARC", 2, 249.17m), new LigneCommande("LAM-SOL", 1, 33.33m) };
        var client = new Client(3, "Leroy Camille", true, 3);

        var total = new CalculateurCommande().Calculer(
            new Commande(1003, new DateOnly(2026, 3, 20), client.Id, "WEB", lignes), client, catalogue);

        Assert.Equal(EcoParticipation.DeLaLigne(lignes[0], Bibliotheque) + EcoParticipation.DeLaLigne(lignes[1], Lampe),
            total.EcoParticipation);
    }
}
