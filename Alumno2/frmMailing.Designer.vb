<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmMailing
    Inherits System.Windows.Forms.Form

    'Form reemplaza a Dispose para limpiar la lista de componentes.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Requerido por el Diseñador de Windows Forms
    Private components As System.ComponentModel.IContainer

    'NOTA: el Diseñador de Windows Forms necesita el siguiente procedimiento
    'Se puede modificar usando el Diseñador de Windows Forms.  
    'No lo modifique con el editor de código.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel3 = New Panel()
        btnEnviar = New Button()
        btnCancelar = New Button()
        btnCerrar = New Button()
        Label4 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        btnCargarOtro = New Button()
        lblInfoAuto = New Label()
        lblEstado = New Label()
        Label3 = New Label()
        Label1 = New Label()
        ofdPdf = New OpenFileDialog()
        Label2 = New Label()
        txtAdjunto = New TextBox()
        btnAdjuntar = New Button()
        txtCuerpo = New TextBox()
        txtAsunto = New TextBox()
        cmbClientes = New ComboBox()
        Panel3.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel3
        ' 
        Panel3.BackColor = Color.White
        Panel3.Controls.Add(btnEnviar)
        Panel3.Controls.Add(btnCancelar)
        Panel3.Controls.Add(btnCerrar)
        Panel3.Dock = DockStyle.Bottom
        Panel3.Location = New Point(0, 369)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(710, 64)
        Panel3.TabIndex = 30
        ' 
        ' btnEnviar
        ' 
        btnEnviar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnEnviar.BackColor = Color.FromArgb(CByte(0), CByte(158), CByte(255))
        btnEnviar.Cursor = Cursors.Hand
        btnEnviar.FlatAppearance.BorderSize = 0
        btnEnviar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(134), CByte(217))
        btnEnviar.FlatStyle = FlatStyle.Flat
        btnEnviar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnEnviar.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnEnviar.Location = New Point(262, 10)
        btnEnviar.Name = "btnEnviar"
        btnEnviar.Size = New Size(160, 44)
        btnEnviar.TabIndex = 5
        btnEnviar.Text = "&Enviar correo"
        btnEnviar.UseVisualStyleBackColor = False
        ' 
        ' btnCancelar
        ' 
        btnCancelar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnCancelar.BackColor = Color.White
        btnCancelar.Cursor = Cursors.Hand
        btnCancelar.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnCancelar.FlatStyle = FlatStyle.Flat
        btnCancelar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnCancelar.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnCancelar.Location = New Point(430, 14)
        btnCancelar.Name = "btnCancelar"
        btnCancelar.Size = New Size(120, 36)
        btnCancelar.TabIndex = 6
        btnCancelar.Text = "&Cancelar"
        btnCancelar.UseVisualStyleBackColor = False
        ' 
        ' btnCerrar
        ' 
        btnCerrar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnCerrar.BackColor = Color.White
        btnCerrar.Cursor = Cursors.Hand
        btnCerrar.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnCerrar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnCerrar.FlatStyle = FlatStyle.Flat
        btnCerrar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnCerrar.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnCerrar.Location = New Point(574, 14)
        btnCerrar.Name = "btnCerrar"
        btnCerrar.Size = New Size(120, 36)
        btnCerrar.TabIndex = 7
        btnCerrar.Text = "&Cerrar"
        btnCerrar.UseVisualStyleBackColor = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI Semibold", 16.0F)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(16, 14)
        Label4.Name = "Label4"
        Label4.Size = New Size(109, 37)
        Label4.TabIndex = 0
        Label4.Text = "Mailing"
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(Panel2)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(710, 56)
        Panel1.TabIndex = 28
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(158), CByte(255))
        Panel2.Dock = DockStyle.Bottom
        Panel2.Location = New Point(0, 53)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(710, 3)
        Panel2.TabIndex = 29
        ' 
        ' btnCargarOtro
        ' 
        btnCargarOtro.BackColor = Color.White
        btnCargarOtro.Cursor = Cursors.Hand
        btnCargarOtro.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnCargarOtro.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnCargarOtro.FlatStyle = FlatStyle.Flat
        btnCargarOtro.Font = New Font("Segoe UI Semibold", 10.0F)
        btnCargarOtro.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnCargarOtro.Location = New Point(592, 304)
        btnCargarOtro.Name = "btnCargarOtro"
        btnCargarOtro.Size = New Size(120, 36)
        btnCargarOtro.TabIndex = 4
        btnCargarOtro.Text = "Elegir &otro"
        btnCargarOtro.UseVisualStyleBackColor = False
        btnCargarOtro.Visible = False
        ' 
        ' lblInfoAuto
        ' 
        lblInfoAuto.AutoSize = True
        lblInfoAuto.Font = New Font("Segoe UI", 9.0F)
        lblInfoAuto.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        lblInfoAuto.Location = New Point(12, 341)
        lblInfoAuto.Name = "lblInfoAuto"
        lblInfoAuto.Size = New Size(336, 20)
        lblInfoAuto.TabIndex = 26
        lblInfoAuto.Text = "Catálogo de este mes cargado automáticamente."
        lblInfoAuto.Visible = False
        ' 
        ' lblEstado
        ' 
        lblEstado.AutoSize = True
        lblEstado.Font = New Font("Segoe UI", 9.0F)
        lblEstado.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        lblEstado.Location = New Point(16, 376)
        lblEstado.Name = "lblEstado"
        lblEstado.Size = New Size(166, 20)
        lblEstado.TabIndex = 25
        lblEstado.Text = "Esperando para enviar..."
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.0F)
        Label3.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label3.Location = New Point(16, 156)
        Label3.Name = "Label3"
        Label3.Size = New Size(158, 23)
        Label3.TabIndex = 24
        Label3.Text = "Mensaje de ofertas:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.0F)
        Label1.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label1.Location = New Point(16, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(112, 23)
        Label1.TabIndex = 22
        Label1.Text = "Para (cliente):"
        ' 
        ' ofdPdf
        ' 
        ofdPdf.Filter = "Archivos PDF|*.pdf"
        ofdPdf.Title = "Seleccionar catálogo PDF"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.0F)
        Label2.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label2.Location = New Point(16, 116)
        Label2.Name = "Label2"
        Label2.Size = New Size(68, 23)
        Label2.TabIndex = 23
        Label2.Text = "Asunto:"
        ' 
        ' txtAdjunto
        ' 
        txtAdjunto.BackColor = Color.White
        txtAdjunto.Font = New Font("Segoe UI", 10.0F)
        txtAdjunto.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        txtAdjunto.Location = New Point(12, 308)
        txtAdjunto.Name = "txtAdjunto"
        txtAdjunto.ReadOnly = True
        txtAdjunto.Size = New Size(440, 30)
        txtAdjunto.TabIndex = 21
        txtAdjunto.TabStop = False
        txtAdjunto.Text = "Ningún archivo adjunto..."
        ' 
        ' btnAdjuntar
        ' 
        btnAdjuntar.BackColor = Color.White
        btnAdjuntar.Cursor = Cursors.Hand
        btnAdjuntar.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnAdjuntar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnAdjuntar.FlatStyle = FlatStyle.Flat
        btnAdjuntar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnAdjuntar.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnAdjuntar.Location = New Point(464, 304)
        btnAdjuntar.Name = "btnAdjuntar"
        btnAdjuntar.Size = New Size(120, 36)
        btnAdjuntar.TabIndex = 3
        btnAdjuntar.Text = "&Adjuntar PDF"
        btnAdjuntar.UseVisualStyleBackColor = False
        ' 
        ' txtCuerpo
        ' 
        txtCuerpo.Font = New Font("Segoe UI", 10.0F)
        txtCuerpo.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtCuerpo.Location = New Point(154, 153)
        txtCuerpo.Multiline = True
        txtCuerpo.Name = "txtCuerpo"
        txtCuerpo.ScrollBars = ScrollBars.Vertical
        txtCuerpo.Size = New Size(544, 136)
        txtCuerpo.TabIndex = 2
        ' 
        ' txtAsunto
        ' 
        txtAsunto.Font = New Font("Segoe UI", 10.0F)
        txtAsunto.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtAsunto.Location = New Point(154, 113)
        txtAsunto.MaxLength = 120
        txtAsunto.Name = "txtAsunto"
        txtAsunto.PlaceholderText = "Ej.: Ofertas de la semana"
        txtAsunto.Size = New Size(544, 30)
        txtAsunto.TabIndex = 1
        ' 
        ' cmbClientes
        ' 
        cmbClientes.Font = New Font("Segoe UI", 10.0F)
        cmbClientes.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        cmbClientes.FormattingEnabled = True
        cmbClientes.Location = New Point(154, 73)
        cmbClientes.Name = "cmbClientes"
        cmbClientes.Size = New Size(544, 31)
        cmbClientes.TabIndex = 0
        ' 
        ' frmMailing
        ' 
        AcceptButton = btnEnviar
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        CancelButton = btnCerrar
        ClientSize = New Size(710, 433)
        Controls.Add(Panel1)
        Controls.Add(btnCargarOtro)
        Controls.Add(lblInfoAuto)
        Controls.Add(lblEstado)
        Controls.Add(Label3)
        Controls.Add(Label1)
        Controls.Add(Label2)
        Controls.Add(txtAdjunto)
        Controls.Add(btnAdjuntar)
        Controls.Add(txtCuerpo)
        Controls.Add(txtAsunto)
        Controls.Add(cmbClientes)
        Controls.Add(Panel3)
        Font = New Font("Segoe UI", 10.0F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmMailing"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Puntocom · Mailing"
        Panel3.ResumeLayout(False)
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnEnviar As Button
    Friend WithEvents btnCancelar As Button
    Friend WithEvents btnCerrar As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnCargarOtro As Button
    Friend WithEvents lblInfoAuto As Label
    Friend WithEvents lblEstado As Label
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents ofdPdf As OpenFileDialog
    Friend WithEvents Label2 As Label
    Friend WithEvents txtAdjunto As TextBox
    Friend WithEvents btnAdjuntar As Button
    Friend WithEvents txtCuerpo As TextBox
    Friend WithEvents txtAsunto As TextBox
    Friend WithEvents cmbClientes As ComboBox
End Class