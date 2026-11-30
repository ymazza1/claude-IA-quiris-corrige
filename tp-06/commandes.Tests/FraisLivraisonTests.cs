using Commandes;

namespace Commandes.Tests;

public class FraisLivraisonTests
{
    [Theory]
    [InlineData(1, 2.5, 4.90)]
    [InlineData(1, 5.0, 4.90)]
    [InlineData(1, 5.1, 19.90)]
    [InlineData(1, 30.0, 19.90)]
    [InlineData(1, 45.0, 49.90)]
    [InlineData(2, 3.7, 6.90)]
    [InlineData(2, 18.0, 24.90)]
    [InlineData(3, 66.5, 79.90)]
    [InlineData(9, 2.0, 9.90)]
    public void Web_selon_la_zone_et_le_poids(int zone, double poidsKg, double attendu)
    {
        Assert.Equal((decimal)attendu, FraisLivraison.Calculer("WEB", zone, (decimal)poidsKg, 100m, false));
    }

    [Fact]
    public void Web_gratuit_a_partir_de_1000_euros_HT()
    {
        Assert.Equal(0m, FraisLivraison.Calculer("WEB", 3, 66.5m, 1000m, false));
    }

    [Fact]
    public void Magasin_emporte_gratuit()
    {
        Assert.Equal(0m, FraisLivraison.Calculer("MAGASIN", 2, 47.4m, 743.88m, false));
    }

    [Theory]
    [InlineData(30.0, 29.00)]
    [InlineData(47.4, 59.00)]
    public void Magasin_livre_a_domicile_selon_le_poids(double poidsKg, double attendu)
    {
        Assert.Equal((decimal)attendu, FraisLivraison.Calculer("MAGASIN", 2, (decimal)poidsKg, 100m, true));
    }
}
