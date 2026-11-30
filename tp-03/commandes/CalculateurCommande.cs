namespace Commandes;

public class CalculateurCommande
{
    // calcul du total de la commande - NE PAS TOUCHER, marche depuis 2017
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
            eco += a.EcoParticipation * l.Quantite;
            poids += a.PoidsKg * l.Quantite;
        }

        // fidelite
        if (client.CarteFidelite && ht > 500)
            ht = ht - Math.Round(ht * 0.05m, 2);

        // frais de port
        decimal port = 0;
        if (cmd.Canal == "WEB")
        {
            if (ht >= 1000)
                port = 0;
            else if (client.Zone == 1)
            {
                if (poids <= 5) port = 4.90m;
                else if (poids <= 30) port = 19.90m;
                else port = 49.90m;
            }
            else if (client.Zone == 2)
            {
                if (poids <= 5) port = 6.90m;
                else if (poids <= 30) port = 24.90m;
                else port = 59.90m;
            }
            else
            {
                if (poids <= 5) port = 9.90m;
                else if (poids <= 30) port = 34.90m;
                else port = 79.90m;
            }
        }
        else if (cmd.Canal == "MAGASIN")
        {
            if (cmd.LivraisonDomicile)
            {
                if (poids <= 30) port = 29.00m;
                else port = 59.00m;
            }
        }

        decimal tva = Math.Round((ht + eco + port) * 0.20m, 2);
        return new TotalCommande(ht, eco, port, tva, ht + eco + port + tva);
    }
}
