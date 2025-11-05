Public Class Encriptador
    Public Function Encriptar(ByVal micadena As String) As String
        Dim lngIi1, lngIi2, i As Long
        Dim strSemilla = Semilla("aedfhjoitr562ewruwiorueworuweiruwe")
        lngIi1 = Val(Left$(strSemilla, InStr(strSemilla, ",") - 1))
        lngIi2 = Val(Mid$(strSemilla, InStr(strSemilla, ",") + 1))
        For i = 1 To Len(micadena)
            lngIi1 = lngIi1 - i
            lngIi2 = lngIi2 + i
            If (i Mod 2) = 0 Then
                Mid(micadena, i, 1) = Chr((Asc(Mid$(micadena, i, 1)) - lngIi1) And &HFF)
            Else
                Mid(micadena, i, 1) = Chr((Asc(Mid$(micadena, i, 1)) + lngIi2) And &HFF)
            End If
        Next
        Return micadena
    End Function
    Public Function DesEncriptar(ByVal micadena As String) As String
        Dim strSemilla = Semilla("aedfhjoitr562ewruwiorueworuweiruwe")
          Dim lngIi1, lngIi2, i As Long
        lngIi1 = Val(Left$(strSemilla, InStr(strSemilla, ",") - 1))
        lngIi2 = Val(Mid$(strSemilla, InStr(strSemilla, ",") + 1))
        For i = 1 To Len(micadena)
            lngIi1 = lngIi1 - i
            lngIi2 = lngIi2 + i
            If (i Mod 2) = 0 Then
                Mid(micadena, i, 1) = Chr((Asc(Mid$(micadena, i, 1)) + lngIi1) And &HFF)
            Else
                Mid(micadena, i, 1) = Chr((Asc(Mid$(micadena, i, 1)) - lngIi2) And &HFF)
            End If
        Next
        Return micadena
    End Function

    Private Function Semilla(strClave As String) As String
        Dim lngSemilla1 As Long = 0, lngSemilla2 As Long = 0, i, j As Long
        j = Len(strClave)
        For i = 1 To Len(strClave)
            lngSemilla1 = lngSemilla1 + Asc(Mid$(strClave, i, 1)) * i
            lngSemilla2 = lngSemilla2 + Asc(Mid$(strClave, i, 1)) * j
            j = j - 1
        Next
        Semilla = LTrim$(Str$(lngSemilla1)) + "," + LTrim$(Str$(lngSemilla2))
    End Function
End Class
 