using Microsoft.Data.Sqlite;

namespace Commandes;

/// <summary>Lecture du catalogue et des clients, enregistrement des commandes dans la base SQLite partagée.</summary>
public class DepotCommandes(string cheminBase)
{
    private SqliteConnection Ouvrir()
    {
        var cnx = new SqliteConnection("Data Source=" + cheminBase);
        cnx.Open();
        return cnx;
    }

    public Dictionary<string, Article> ChargerCatalogue()
    {
        using var cnx = Ouvrir();
        var cmd = cnx.CreateCommand();
        cmd.CommandText = "SELECT reference, libelle, prix_ht, poids_kg, eco_participation, taux_tva FROM article";
        using var r = cmd.ExecuteReader();
        var catalogue = new Dictionary<string, Article>();
        while (r.Read())
            catalogue[r.GetString(0)] = new Article(r.GetString(0), r.GetString(1), r.GetDecimal(2), r.GetDecimal(3),
                r.GetDecimal(4), r.GetDecimal(5));
        return catalogue;
    }

    public Client ChargerClient(int id)
    {
        using var cnx = Ouvrir();
        var cmd = cnx.CreateCommand();
        cmd.CommandText = "SELECT id, nom, carte_fidelite, zone FROM client WHERE id = " + id;
        using var r = cmd.ExecuteReader();
        r.Read();
        return new Client(r.GetInt32(0), r.GetString(1), r.GetInt32(2) == 1, r.GetInt32(3));
    }

    public void Enregistrer(Commande c, TotalCommande t, IReadOnlyDictionary<string, Article> catalogue)
    {
        using var cnx = Ouvrir();
        var cmd = cnx.CreateCommand();
        cmd.CommandText = "INSERT INTO commande (numero, date_commande, client_id, canal, livraison_domicile, total_ht, "
                          + "eco_participation, frais_livraison, total_tva, total_ttc) VALUES ($n, $d, $c, $ca, $l, $ht, "
                          + "$eco, $port, $tva, $ttc)";
        cmd.Parameters.AddWithValue("$n", c.Numero);
        cmd.Parameters.AddWithValue("$d", c.Date.ToString("yyyy-MM-dd"));
        cmd.Parameters.AddWithValue("$c", c.ClientId);
        cmd.Parameters.AddWithValue("$ca", c.Canal);
        cmd.Parameters.AddWithValue("$l", c.LivraisonDomicile ? 1 : 0);
        cmd.Parameters.AddWithValue("$ht", t.TotalHT);
        cmd.Parameters.AddWithValue("$eco", t.EcoParticipation);
        cmd.Parameters.AddWithValue("$port", t.FraisLivraison);
        cmd.Parameters.AddWithValue("$tva", t.TVA);
        cmd.Parameters.AddWithValue("$ttc", t.TotalTTC);
        cmd.ExecuteNonQuery();
        foreach (var l in c.Lignes)
        {
            var cl = cnx.CreateCommand();
            cl.CommandText = "INSERT INTO ligne_commande (numero_commande, reference_article, quantite, prix_unitaire_ht, "
                             + "remise, eco_participation) VALUES ($n, $r, $q, $pu, $rem, $eco)";
            cl.Parameters.AddWithValue("$n", c.Numero);
            cl.Parameters.AddWithValue("$r", l.Reference);
            cl.Parameters.AddWithValue("$q", l.Quantite);
            cl.Parameters.AddWithValue("$pu", l.PrixUnitaireHT);
            cl.Parameters.AddWithValue("$rem", l.Remise);
            cl.Parameters.AddWithValue("$eco", EcoParticipation.DeLaLigne(l, catalogue[l.Reference]));
            cl.ExecuteNonQuery();
        }
    }
}
