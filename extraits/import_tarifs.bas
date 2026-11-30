Attribute VB_Name = "ModImportTarifs"
Option Compare Database

' Import du fichier tarifs fournisseur (CSV ;) dans la table Article
Public Sub ImportTarifs(cheminFichier As String)
    Dim db As DAO.Database
    Dim f As Integer, ligne As String, champs() As String
    Set db = CurrentDb
    f = FreeFile
    Open cheminFichier For Input As #f
    Line Input #f, ligne ' en-tête
    Do While Not EOF(f)
        Line Input #f, ligne
        champs = Split(ligne, ";")
        db.Execute "UPDATE Article SET PrixHT = " & Replace(champs(2), ",", ".") & _
                   ", DateTarif = Date() WHERE Reference = '" & champs(0) & "'"
        If db.RecordsAffected = 0 Then
            db.Execute "INSERT INTO Article (Reference, Libelle, PrixHT, DateTarif) VALUES ('" & _
                       champs(0) & "', '" & champs(1) & "', " & Replace(champs(2), ",", ".") & ", Date())"
        End If
    Loop
    Close #f
    MsgBox "Import terminé"
End Sub
