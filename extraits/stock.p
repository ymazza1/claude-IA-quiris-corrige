/* stock.p - Alerte de reapprovisionnement par depot - JM 2011 */
DEFINE INPUT PARAMETER pcDepot AS CHARACTER NO-UNDO.
DEFINE VARIABLE iSeuil AS INTEGER NO-UNDO.

FOR EACH article NO-LOCK WHERE article.actif = TRUE:
    FIND FIRST stock NO-LOCK
         WHERE stock.reference = article.reference
           AND stock.depot     = pcDepot NO-ERROR.
    IF NOT AVAILABLE stock THEN NEXT.

    iSeuil = article.conso-moyenne-jour * article.delai-fournisseur.
    IF article.famille = "MEUBLE" THEN iSeuil = iSeuil * 2.

    IF stock.qte-dispo - stock.qte-reservee < iSeuil THEN DO:
        CREATE alerte-reappro.
        ASSIGN alerte-reappro.reference       = article.reference
               alerte-reappro.depot           = pcDepot
               alerte-reappro.qte-a-commander = iSeuil * 2 - (stock.qte-dispo - stock.qte-reservee)
               alerte-reappro.date-alerte     = TODAY.
    END.
END.
