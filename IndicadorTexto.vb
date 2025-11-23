Imports System.Drawing.Drawing2D

Public Class IndicadorStatus
    Inherits UserControl

    Private pic As New PictureBox

    Private lblTexto As New Label()
    Private lblValor As New Label()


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
            AtualizarCores()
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

    Private _valor As String
    Public Property Valor As String
        Get
            Return _valor
        End Get
        Set(value As String)
            _valor = value
            lblValor.Text = value
        End Set
    End Property

    Private _icone As Image
    Public Property Icone As Image
        Get
            Return _icone
        End Get
        Set(value As Image)
            _icone = value
            pic.Image = _icone
            pic.BringToFront() ' Garante que a imagem personalizada fique em cima
        End Set
    End Property

    Public Sub New()
        InitializeComponent()

        Me.Size = New Size(200, 100)
        Me.BackColor = Color.White
        Me.DoubleBuffered = True

        ' Texto (título)
        lblTexto.Font = New Font("Segoe UI", 12, FontStyle.Bold)
        lblTexto.TextAlign = ContentAlignment.MiddleCenter
        lblTexto.Dock = DockStyle.Top
        lblTexto.Height = 40
        'lblTexto.BorderStyle = BorderStyle.FixedSingle
        'lblTexto.Left = 50 ' Espaço para o ícone


        ' Valor (destaque)
        lblValor.Font = New Font("Segoe UI", 20, FontStyle.Bold)
        lblValor.TextAlign = ContentAlignment.MiddleCenter
        lblValor.Dock = DockStyle.Fill
        'lblValor.BorderStyle = BorderStyle.FixedSingle

        Me.Controls.Add(lblValor)
        Me.Controls.Add(lblTexto)

        ' Estado inicial
        Texto = "Indicador"
        Valor = "0"
        Tipo = TipoIndicador.Normal

        pic.Width = 32
        pic.Height = 32
        pic.Location = New Point(4, 4)
        pic.SizeMode = PictureBoxSizeMode.StretchImage
        pic.BackColor = Color.Transparent

        If ListaDeImagens IsNot Nothing AndAlso ListaDeImagens.Images.Count > 0 Then
            pic.Image = ListaDeImagens.Images(0)
        End If

        Me.Controls.Add(pic)
        pic.BringToFront() ' MOVE `pic` PARA CIMA DE TODOS OS OUTROS CONTROLES

    End Sub

    Private Sub AtualizarCores()
        Select Case _tipo
            Case TipoIndicador.Normal
                Me.BackColor = Color.FromArgb(40, 167, 69)   ' Verde
                lblTexto.ForeColor = Color.White
                lblValor.ForeColor = Color.White
                If ListaDeImagens IsNot Nothing AndAlso ListaDeImagens.Images.Count > 0 Then
                    pic.Image = ListaDeImagens.Images(0)
                End If
            Case TipoIndicador.Aviso
                Me.BackColor = Color.FromArgb(255, 193, 7)   ' Laranja
                lblTexto.ForeColor = Color.Black
                lblValor.ForeColor = Color.Black
                If ListaDeImagens IsNot Nothing AndAlso ListaDeImagens.Images.Count > 1 Then
                    pic.Image = ListaDeImagens.Images(1)
                End If
            Case TipoIndicador.Alerta
                Me.BackColor = Color.FromArgb(220, 53, 69)   ' Vermelho
                lblTexto.ForeColor = Color.White
                lblValor.ForeColor = Color.White
                If ListaDeImagens IsNot Nothing AndAlso ListaDeImagens.Images.Count > 2 Then
                    pic.Image = ListaDeImagens.Images(2)
                End If
        End Select

        ' Garantir que `pic` permaneça no topo após qualquer atualização de imagem/cores
        If pic IsNot Nothing Then
            pic.BringToFront()
        End If

    End Sub

    ' Arredondar cantos
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim radius As Integer = 25
        Dim path As New GraphicsPath()
        path.AddArc(0, 0, radius, radius, 180, 90)
        path.AddArc(Me.Width - radius, 0, radius, radius, 270, 90)
        path.AddArc(Me.Width - radius, Me.Height - radius, radius, radius, 0, 90)
        path.AddArc(0, Me.Height - radius, radius, radius, 90, 90)
        path.CloseFigure()
        Me.Region = New Region(path)
        MyBase.OnPaint(e)
    End Sub

    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(IndicadorStatus))
        Me.ListaDeImagens = New System.Windows.Forms.ImageList(Me.components)
        Me.SuspendLayout()
        '
        'ListaDeImagens
        '
        Me.ListaDeImagens.ImageStream = CType(resources.GetObject("ListaDeImagens.ImageStream"), System.Windows.Forms.ImageListStreamer)
        Me.ListaDeImagens.TransparentColor = System.Drawing.Color.Transparent
        Me.ListaDeImagens.Images.SetKeyName(0, "informacao.png")
        Me.ListaDeImagens.Images.SetKeyName(1, "Atencao.png")
        Me.ListaDeImagens.Images.SetKeyName(2, "alerta.png")
        '
        'IndicadorStatus
        '
        Me.Name = "IndicadorStatus"
        Me.ResumeLayout(False)

    End Sub

    Private Sub IndicadorStatus_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Friend WithEvents ListaDeImagens As ImageList
    Private components As System.ComponentModel.IContainer
End Class
