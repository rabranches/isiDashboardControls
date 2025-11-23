Imports System.Drawing.Drawing2DPublic
Class IndicadorPneu
    Inherits UserControl

    Private pic As New PictureBox
    Private _Valor As Decimal

    Private lblTexto As New Label()

    Public Enum TipoIndicador
        Normal
        Aviso
        Alerta
    End Enum

    Private _tipo As TipoIndicador
    Public Property Tipo As TipoIndicador
        Get
            Return _tipo
        End Get
        Set(value As TipoIndicador)
            _tipo = value
        End Set
    End Property

    Private _texto As String
    Public Property Texto As String
        Get
            Return _texto
        End Get
        Set(value As String)
            _texto = value
            lblTexto.Text = value
        End Set
    End Property
    Public Property Valor As Decimal
        Get
            Return _Valor
        End Get
        Set(value As Decimal)
            _Valor = value
        End Set
    End Property
    Private _icone As Image
    Public Property Icone As Image
        Get
            Return _icone
        End Get
        Set(value As Image)
            _icone = value
            If _icone IsNot Nothing Then
                pic.Image = _icone
            End If
        End Set
    End Property

End Class
