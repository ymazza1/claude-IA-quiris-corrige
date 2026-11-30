namespace Commandes;

public record Client(int Id, string Nom, bool CarteFidelite, int Zone);

public record Article(string Reference, string Libelle, decimal PrixHT, decimal PoidsKg, decimal EcoParticipation,
    decimal TauxTva);

public record LigneCommande(string Reference, int Quantite, decimal PrixUnitaireHT, decimal Remise = 0);

public record Commande(int Numero, DateOnly Date, int ClientId, string Canal, IReadOnlyList<LigneCommande> Lignes,
    bool LivraisonDomicile = false);

public record TotalCommande(decimal TotalHT, decimal EcoParticipation, decimal FraisLivraison, decimal TVA,
    decimal TotalTTC);
