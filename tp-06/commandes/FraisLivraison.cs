namespace Commandes;

/// <summary>Frais de livraison d'une commande, selon le canal, la zone du client et le poids total.</summary>
public static class FraisLivraison
{
    public const decimal SeuilGratuiteWeb = 1000m;
    private const decimal PoidsMaxLeger = 5m;
    private const decimal PoidsMaxMoyen = 30m;
    private const int ZoneParDefaut = 3;

    private static readonly Dictionary<int, (decimal Leger, decimal Moyen, decimal Lourd)> TarifsWeb = new()
    {
        [1] = (4.90m, 19.90m, 49.90m),
        [2] = (6.90m, 24.90m, 59.90m),
        [3] = (9.90m, 34.90m, 79.90m),
    };

    private const decimal LivraisonMagasinMoyenne = 29.00m;
    private const decimal LivraisonMagasinLourde = 59.00m;

    public static decimal Calculer(string canal, int zone, decimal poidsKg, decimal totalHT, bool livraisonDomicile) =>
        canal switch
        {
            "WEB" => Web(zone, poidsKg, totalHT),
            "MAGASIN" => livraisonDomicile ? Magasin(poidsKg) : 0m,
            _ => 0m,
        };

    private static decimal Web(int zone, decimal poidsKg, decimal totalHT)
    {
        if (totalHT >= SeuilGratuiteWeb)
            return 0m;
        var tarif = TarifsWeb.GetValueOrDefault(zone, TarifsWeb[ZoneParDefaut]);
        if (poidsKg <= PoidsMaxLeger) return tarif.Leger;
        return poidsKg <= PoidsMaxMoyen ? tarif.Moyen : tarif.Lourd;
    }

    private static decimal Magasin(decimal poidsKg) =>
        poidsKg <= PoidsMaxMoyen ? LivraisonMagasinMoyenne : LivraisonMagasinLourde;
}
