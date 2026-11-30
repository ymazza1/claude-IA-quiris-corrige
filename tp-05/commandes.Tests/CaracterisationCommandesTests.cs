using Commandes;

namespace Commandes.Tests;

// Caractérisation : les totaux des commandes de démonstration, tels qu'enregistrés dans base/donnees.sql
public class CaracterisationCommandesTests
{
    private static readonly Dictionary<string, Article> Catalogue = new()
    {
        ["CAN-OSLO"] = new Article("CAN-OSLO", "Canapé 3 places Oslo", 699.17m, 45.0m, 8.50m, 0.20m),
        ["LAM-SOL"] = new Article("LAM-SOL", "Lampe à poser Sol", 33.33m, 2.5m, 0.25m, 0.20m),
        ["COU-LIN"] = new Article("COU-LIN", "Coussin lin naturel", 12.42m, 0.6m, 0.00m, 0.20m),
        ["BIB-ARC"] = new Article("BIB-ARC", "Bibliothèque Arc", 249.17m, 32.0m, 4.00m, 0.20m),
    };

    private static TotalCommande Calculer(Client client, string canal, bool domicile, params LigneCommande[] lignes) =>
        new CalculateurCommande().Calculer(new Commande(1, new DateOnly(2026, 3, 14), client.Id, canal, lignes, domicile),
            client, Catalogue);

    [Fact]
    public void Commande_1001()
    {
        var total = Calculer(new Client(1, "Durand Sophie", true, 1), "WEB", false,
            new LigneCommande("LAM-SOL", 1, 33.33m), new LigneCommande("COU-LIN", 2, 12.42m));

        Assert.Equal(new TotalCommande(58.17m, 0.25m, 4.90m, 12.66m, 75.98m), total);
    }

    [Fact]
    public void Commande_1003()
    {
        var total = Calculer(new Client(3, "Leroy Camille", true, 3), "WEB", false,
            new LigneCommande("BIB-ARC", 2, 249.17m), new LigneCommande("LAM-SOL", 1, 33.33m));

        Assert.Equal(new TotalCommande(505.09m, 8.25m, 79.90m, 118.65m, 711.89m), total);
    }
}
