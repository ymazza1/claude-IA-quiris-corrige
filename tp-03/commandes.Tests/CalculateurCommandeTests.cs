using Commandes;

namespace Commandes.Tests;

public class CalculateurCommandeTests
{
    private static readonly Dictionary<string, Article> Catalogue = new()
    {
        ["CAN-OSLO"] = new Article("CAN-OSLO", "Canapé 3 places Oslo", 699.17m, 45.0m, 8.50m, 0.20m),
        ["LAM-SOL"] = new Article("LAM-SOL", "Lampe à poser Sol", 33.33m, 2.5m, 0.25m, 0.20m),
        ["COU-LIN"] = new Article("COU-LIN", "Coussin lin naturel", 12.42m, 0.6m, 0.00m, 0.20m),
    };

    private static readonly Client Sophie = new(1, "Durand Sophie", CarteFidelite: true, Zone: 1);
    private static readonly Client Paul = new(2, "Martin Paul", CarteFidelite: false, Zone: 2);

    private static TotalCommande Calculer(Client client, string canal, bool domicile, params LigneCommande[] lignes) =>
        new CalculateurCommande().Calculer(new Commande(1, new DateOnly(2026, 3, 14), client.Id, canal, lignes, domicile),
            client, Catalogue);

    [Fact]
    public void Une_petite_commande_web_en_zone_1_paie_le_port_leger()
    {
        var total = Calculer(Sophie, "WEB", false, new LigneCommande("LAM-SOL", 1, 33.33m));

        Assert.Equal(new TotalCommande(33.33m, 0.25m, 4.90m, 7.70m, 46.18m), total);
    }

    [Fact]
    public void Une_commande_magasin_emportee_ne_paie_pas_de_port()
    {
        var total = Calculer(Paul, "MAGASIN", false, new LigneCommande("COU-LIN", 2, 12.42m));

        Assert.Equal(0m, total.FraisLivraison);
    }

    [Fact]
    public void La_carte_fidelite_retire_5_pourcent_au_dela_de_500_euros()
    {
        var total = Calculer(Sophie, "WEB", false, new LigneCommande("CAN-OSLO", 1, 699.17m));

        Assert.Equal(664.21m, total.TotalHT);
    }

    [Fact]
    public void La_remise_de_ligne_s_applique_avant_les_totaux()
    {
        var total = Calculer(Paul, "MAGASIN", true, new LigneCommande("CAN-OSLO", 1, 699.17m),
            new LigneCommande("COU-LIN", 4, 12.42m, Remise: 0.10m));

        Assert.Equal(new TotalCommande(743.88m, 8.50m, 59.00m, 162.28m, 973.66m), total);
    }
}
