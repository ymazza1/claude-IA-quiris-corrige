namespace Commandes;

public class CalculateurCommande
{
    public TotalCommande Calculer(Commande cmd, Client client, IReadOnlyDictionary<string, Article> catalogue)
    {
        decimal ht = 0;
        decimal eco = 0;
        decimal poids = 0;
        foreach (var l in cmd.Lignes)
        {
            var a = catalogue[l.Reference];
            decimal montant = l.Quantite * l.PrixUnitaireHT;
            if (l.Remise > 0)
                montant = montant - montant * l.Remise;
            ht += Math.Round(montant, 2);
            eco += EcoParticipation.DeLaLigne(l, a);
            poids += a.PoidsKg * l.Quantite;
        }

        // fidelite
        if (client.CarteFidelite && ht > 500)
            ht = ht - Math.Round(ht * 0.05m, 2);

        decimal port = FraisLivraison.Calculer(cmd.Canal, client.Zone, poids, ht, cmd.LivraisonDomicile);

        decimal tva = Math.Round((ht + eco + port) * 0.20m, 2);
        return new TotalCommande(ht, eco, port, tva, ht + eco + port + tva);
    }
}
