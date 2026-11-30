using Commandes;

// saisie d'une commande de demonstration (en attendant l'ecran de saisie)
var cheminBase = args.Length > 0 ? args[0] : Path.Combine("base", "lumen.db");
if (!File.Exists(cheminBase))
{
    Console.WriteLine("Base introuvable : " + cheminBase + " (lancer d'abord : python -m base)");
    return 1;
}

var depot = new DepotCommandes(cheminBase);
var catalogue = depot.ChargerCatalogue();
var client = depot.ChargerClient(1);
var commande = new Commande(1004, DateOnly.FromDateTime(DateTime.Today), client.Id, "WEB",
    [new LigneCommande("TAB-NOVA", 1, 124.92m), new LigneCommande("LAM-SOL", 2, 33.33m)]);

var total = new CalculateurCommande().Calculer(commande, client, catalogue);
depot.Enregistrer(commande, total, catalogue);
Console.WriteLine("Commande " + commande.Numero + " enregistree : " + total.TotalTTC + " EUR TTC");
return 0;
