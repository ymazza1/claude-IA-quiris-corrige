' Calcul de la remise client - module Facturation
' Repris de l'ancienne application Access en 2014
Public Module CalculRemise

    Public Function CalculerRemise(ByVal codeClient As String, ByVal montantHT As Decimal,
                                   ByVal typeClient As String, ByVal dateCommande As Date) As Decimal
        Dim taux As Decimal = 0
        If typeClient = "PRO" Then
            If montantHT > 5000 Then
                taux = 0.12D
            ElseIf montantHT > 1000 Then
                taux = 0.08D
            Else
                taux = 0.05D
            End If
        ElseIf typeClient = "PART" Then
            If montantHT > 1500 Then taux = 0.03D
        End If

        ' soldes d'hiver
        If dateCommande.Month = 1 And dateCommande.Day >= 10 Then
            taux = taux + 0.1D
        End If

        ' clients historiques
        If codeClient.StartsWith("H") Then
            taux = taux + 0.02D
        End If

        If taux > 0.15D Then taux = 0.15D
        Return Math.Round(montantHT * taux, 2)
    End Function

End Module
