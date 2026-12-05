<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmClientes
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As DataGridViewCellStyle = New DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As DataGridViewCellStyle = New DataGridViewCellStyle()
        GroupBox2 = New GroupBox()
        txtDocumento = New MaskedTextBox()
        Label6 = New Label()
        txtNombre = New TextBox()
        Label1 = New Label()
        txtApellido = New TextBox()
        Label2 = New Label()
        txtTelefono = New TextBox()
        Label3 = New Label()
        txtEmail = New TextBox()
        Label4 = New Label()
        txtDireccion = New TextBox()
        Label5 = New Label()
        btnmail = New Button()
        btnNuevo = New Button()
        btnEliminar = New Button()
        btnModificar = New Button()
        btnAgregar = New Button()
        btnCancelar = New Button()
        dgvClientes = New DataGridView()
        Label7 = New Label()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Panel3 = New Panel()
        btnCerrar = New Button()
        GroupBox2.SuspendLayout()
        CType(dgvClientes, ComponentModel.ISupportInitialize).BeginInit()
        Panel1.SuspendLayout()
        Panel3.SuspendLayout()
        SuspendLayout()
        '
        ' GroupBox2
        '
        GroupBox2.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        GroupBox2.Controls.Add(txtDocumento)
        GroupBox2.Controls.Add(Label6)
        GroupBox2.Controls.Add(txtNombre)
        GroupBox2.Controls.Add(Label1)
        GroupBox2.Controls.Add(txtApellido)
        GroupBox2.Controls.Add(Label2)
        GroupBox2.Controls.Add(txtTelefono)
        GroupBox2.Controls.Add(Label3)
        GroupBox2.Controls.Add(txtEmail)
        GroupBox2.Controls.Add(Label4)
        GroupBox2.Controls.Add(txtDireccion)
        GroupBox2.Controls.Add(Label5)
        GroupBox2.Font = New Font("Segoe UI Semibold", 11.0F)
        GroupBox2.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        GroupBox2.Location = New Point(16, 72)
        GroupBox2.Name = "GroupBox2"
        GroupBox2.Size = New Size(976, 160)
        GroupBox2.TabIndex = 0
        GroupBox2.TabStop = False
        GroupBox2.Text = "Datos del cliente"
        '
        ' txtDocumento
        '
        txtDocumento.Font = New Font("Segoe UI", 10.0F)
        txtDocumento.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtDocumento.Location = New Point(136, 32)
        txtDocumento.Mask = "0.000.000-0"
        txtDocumento.Name = "txtDocumento"
        txtDocumento.Size = New Size(200, 30)
        txtDocumento.TabIndex = 1
        '
        ' Label6
        '
        Label6.AutoSize = True
        Label6.Font = New Font("Segoe UI", 10.0F)
        Label6.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label6.Location = New Point(16, 36)
        Label6.Name = "Label6"
        Label6.Size = New Size(104, 23)
        Label6.TabIndex = 20
        Label6.Text = "Documento:"
        '
        ' txtNombre
        '
        txtNombre.Font = New Font("Segoe UI", 10.0F)
        txtNombre.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtNombre.Location = New Point(136, 72)
        txtNombre.MaxLength = 50
        txtNombre.Name = "txtNombre"
        txtNombre.PlaceholderText = "Ej.: Juan"
        txtNombre.Size = New Size(200, 30)
        txtNombre.TabIndex = 2
        '
        ' Label1
        '
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10.0F)
        Label1.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label1.Location = New Point(16, 76)
        Label1.Name = "Label1"
        Label1.Size = New Size(77, 23)
        Label1.TabIndex = 13
        Label1.Text = "Nombre:"
        '
        ' txtApellido
        '
        txtApellido.Font = New Font("Segoe UI", 10.0F)
        txtApellido.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtApellido.Location = New Point(136, 112)
        txtApellido.MaxLength = 50
        txtApellido.Name = "txtApellido"
        txtApellido.PlaceholderText = "Ej.: Pérez"
        txtApellido.Size = New Size(200, 30)
        txtApellido.TabIndex = 3
        '
        ' Label2
        '
        Label2.AutoSize = True
        Label2.Font = New Font("Segoe UI", 10.0F)
        Label2.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label2.Location = New Point(16, 116)
        Label2.Name = "Label2"
        Label2.Size = New Size(76, 23)
        Label2.TabIndex = 14
        Label2.Text = "Apellido:"
        '
        ' txtTelefono
        '
        txtTelefono.Font = New Font("Segoe UI", 10.0F)
        txtTelefono.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtTelefono.Location = New Point(496, 32)
        txtTelefono.MaxLength = 20
        txtTelefono.Name = "txtTelefono"
        txtTelefono.PlaceholderText = "Ej.: 099 123 456"
        txtTelefono.Size = New Size(200, 30)
        txtTelefono.TabIndex = 4
        '
        ' Label3
        '
        Label3.AutoSize = True
        Label3.Font = New Font("Segoe UI", 10.0F)
        Label3.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label3.Location = New Point(400, 36)
        Label3.Name = "Label3"
        Label3.Size = New Size(78, 23)
        Label3.TabIndex = 15
        Label3.Text = "Teléfono:"
        '
        ' txtEmail
        '
        txtEmail.Font = New Font("Segoe UI", 10.0F)
        txtEmail.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtEmail.Location = New Point(496, 72)
        txtEmail.MaxLength = 80
        txtEmail.Name = "txtEmail"
        txtEmail.PlaceholderText = "Ej.: cliente@correo.com"
        txtEmail.Size = New Size(464, 30)
        txtEmail.TabIndex = 5
        '
        ' Label4
        '
        Label4.AutoSize = True
        Label4.Font = New Font("Segoe UI", 10.0F)
        Label4.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label4.Location = New Point(400, 76)
        Label4.Name = "Label4"
        Label4.Size = New Size(55, 23)
        Label4.TabIndex = 16
        Label4.Text = "Email:"
        '
        ' txtDireccion
        '
        txtDireccion.Font = New Font("Segoe UI", 10.0F)
        txtDireccion.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        txtDireccion.Location = New Point(496, 112)
        txtDireccion.MaxLength = 100
        txtDireccion.Name = "txtDireccion"
        txtDireccion.PlaceholderText = "Ej.: Av. Artigas 1234"
        txtDireccion.Size = New Size(464, 30)
        txtDireccion.TabIndex = 6
        '
        ' Label5
        '
        Label5.AutoSize = True
        Label5.Font = New Font("Segoe UI", 10.0F)
        Label5.ForeColor = Color.FromArgb(CByte(90), CByte(90), CByte(102))
        Label5.Location = New Point(400, 116)
        Label5.Name = "Label5"
        Label5.Size = New Size(85, 23)
        Label5.TabIndex = 17
        Label5.Text = "Dirección:"
        '
        ' btnmail
        '
        btnmail.Anchor = AnchorStyles.Bottom Or AnchorStyles.Left
        btnmail.BackColor = Color.White
        btnmail.Cursor = Cursors.Hand
        btnmail.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnmail.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnmail.FlatStyle = FlatStyle.Flat
        btnmail.Font = New Font("Segoe UI Semibold", 10.0F)
        btnmail.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnmail.Location = New Point(16, 14)
        btnmail.Name = "btnmail"
        btnmail.Size = New Size(120, 36)
        btnmail.TabIndex = 14
        btnmail.Text = "Ma&iling"
        btnmail.UseVisualStyleBackColor = False
        '
        ' btnNuevo
        '
        btnNuevo.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnNuevo.BackColor = Color.White
        btnNuevo.Cursor = Cursors.Hand
        btnNuevo.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnNuevo.FlatStyle = FlatStyle.Flat
        btnNuevo.Font = New Font("Segoe UI Semibold", 10.0F)
        btnNuevo.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnNuevo.Location = New Point(216, 14)
        btnNuevo.Name = "btnNuevo"
        btnNuevo.Size = New Size(120, 36)
        btnNuevo.TabIndex = 8
        btnNuevo.TabStop = False
        btnNuevo.Text = "&Nuevo"
        btnNuevo.UseVisualStyleBackColor = False
        '
        ' btnAgregar
        '
        btnAgregar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnAgregar.BackColor = Color.FromArgb(CByte(0), CByte(158), CByte(255))
        btnAgregar.Cursor = Cursors.Hand
        btnAgregar.FlatAppearance.BorderSize = 0
        btnAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(0), CByte(134), CByte(217))
        btnAgregar.FlatStyle = FlatStyle.Flat
        btnAgregar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnAgregar.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnAgregar.Location = New Point(344, 14)
        btnAgregar.Name = "btnAgregar"
        btnAgregar.Size = New Size(120, 36)
        btnAgregar.TabIndex = 9
        btnAgregar.Text = "&Guardar"
        btnAgregar.UseVisualStyleBackColor = False
        '
        ' btnModificar
        '
        btnModificar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnModificar.BackColor = Color.White
        btnModificar.Cursor = Cursors.Hand
        btnModificar.FlatAppearance.BorderColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        btnModificar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        btnModificar.FlatStyle = FlatStyle.Flat
        btnModificar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnModificar.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        btnModificar.Location = New Point(472, 14)
        btnModificar.Name = "btnModificar"
        btnModificar.Size = New Size(120, 36)
        btnModificar.TabIndex = 10
        btnModificar.Text = "&Modificar"
        btnModificar.UseVisualStyleBackColor = False
        '
        ' btnEliminar
        '
        btnEliminar.Anchor = AnchorStyles.Bottom Or AnchorStyles.Right
        btnEliminar.BackColor = Color.FromArgb(CByte(217), CByte(45), CByte(32))
        btnEliminar.Cursor = Cursors.Hand
        btnEliminar.FlatAppearance.BorderSize = 0
        btnEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(180), CByte(35), CByte(24))
        btnEliminar.FlatStyle = FlatStyle.Flat
        btnEliminar.Font = New Font("Segoe UI Semibold", 10.0F)
        btnEliminar.ForeColor = Color.White
        btnEliminar.Location = New Point(600, 14)
        btnEliminar.Name = "btnEliminar"
        btnEliminar.Size = New Size(120, 36)
        btnEliminar.TabIndex = 11
        btnEliminar.Text = "&Eliminar"
        btnEliminar.UseVisualStyleBackColor = False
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
        btnCancelar.Location = New Point(728, 14)
        btnCancelar.Name = "btnCancelar"
        btnCancelar.Size = New Size(120, 36)
        btnCancelar.TabIndex = 12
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
        btnCerrar.Location = New Point(872, 14)
        btnCerrar.Name = "btnCerrar"
        btnCerrar.Size = New Size(120, 36)
        btnCerrar.TabIndex = 13
        btnCerrar.Text = "&Cerrar"
        btnCerrar.UseVisualStyleBackColor = False
        '
        ' dgvClientes
        '
        dgvClientes.AllowUserToAddRows = False
        dgvClientes.AllowUserToDeleteRows = False
        DataGridViewCellStyle1.BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        dgvClientes.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        dgvClientes.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        dgvClientes.BackgroundColor = Color.White
        dgvClientes.BorderStyle = BorderStyle.None
        dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        DataGridViewCellStyle2.Font = New Font("Segoe UI Semibold", 10.0F)
        DataGridViewCellStyle2.ForeColor = Color.White
        DataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        DataGridViewCellStyle2.SelectionForeColor = Color.White
        DataGridViewCellStyle2.WrapMode = DataGridViewTriState.True
        dgvClientes.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        dgvClientes.ColumnHeadersHeight = 36
        dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = Color.White
        DataGridViewCellStyle3.Font = New Font("Segoe UI", 10.0F)
        DataGridViewCellStyle3.ForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        DataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(CByte(0), CByte(158), CByte(255))
        DataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        DataGridViewCellStyle3.WrapMode = DataGridViewTriState.False
        dgvClientes.DefaultCellStyle = DataGridViewCellStyle3
        dgvClientes.EnableHeadersVisualStyles = False
        dgvClientes.GridColor = Color.FromArgb(CByte(208), CByte(213), CByte(221))
        dgvClientes.Location = New Point(16, 248)
        dgvClientes.MultiSelect = False
        dgvClientes.Name = "dgvClientes"
        dgvClientes.ReadOnly = True
        dgvClientes.RowHeadersVisible = False
        dgvClientes.RowHeadersWidth = 51
        dgvClientes.RowTemplate.Height = 32
        dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvClientes.Size = New Size(976, 232)
        dgvClientes.TabIndex = 7
        '
        ' Label7
        '
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI Semibold", 16.0F)
        Label7.ForeColor = Color.White
        Label7.Location = New Point(16, 14)
        Label7.Name = "Label7"
        Label7.Size = New Size(114, 37)
        Label7.TabIndex = 0
        Label7.Text = "Clientes"
        '
        ' Panel1
        '
        Panel1.BackColor = Color.FromArgb(CByte(8), CByte(8), CByte(14))
        Panel1.Controls.Add(Label7)
        Panel1.Dock = DockStyle.Top
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1008, 56)
        Panel1.TabIndex = 30
        '
        ' Panel2
        '
        Panel2.BackColor = Color.FromArgb(CByte(0), CByte(158), CByte(255))
        Panel2.Dock = DockStyle.Top
        Panel2.Location = New Point(0, 56)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(1008, 3)
        Panel2.TabIndex = 31
        '
        ' Panel3
        '
        Panel3.BackColor = Color.White
        Panel3.Controls.Add(btnmail)
        Panel3.Controls.Add(btnNuevo)
        Panel3.Controls.Add(btnAgregar)
        Panel3.Controls.Add(btnModificar)
        Panel3.Controls.Add(btnEliminar)
        Panel3.Controls.Add(btnCancelar)
        Panel3.Controls.Add(btnCerrar)
        Panel3.Dock = DockStyle.Bottom
        Panel3.Location = New Point(0, 496)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(1008, 64)
        Panel3.TabIndex = 32
        '
        ' frmClientes
        '
        AcceptButton = btnAgregar
        AutoScaleMode = AutoScaleMode.None
        BackColor = Color.FromArgb(CByte(244), CByte(246), CByte(248))
        CancelButton = btnCerrar
        ClientSize = New Size(1008, 560)
        Controls.Add(dgvClientes)
        Controls.Add(GroupBox2)
        Controls.Add(Panel3)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Font = New Font("Segoe UI", 10.0F)
        FormBorderStyle = FormBorderStyle.FixedSingle
        MaximizeBox = False
        Name = "frmClientes"
        StartPosition = FormStartPosition.CenterScreen
        Text = "Puntocom · Clientes"
        GroupBox2.ResumeLayout(False)
        GroupBox2.PerformLayout()
        CType(dgvClientes, ComponentModel.ISupportInitialize).EndInit()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel3.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents picFoto As PictureBox
    Friend WithEvents GroupBox2 As GroupBox
    Friend WithEvents txtDocumento As MaskedTextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtDireccion As TextBox
    Friend WithEvents txtEmail As TextBox
    Friend WithEvents txtTelefono As TextBox
    Friend WithEvents txtApellido As TextBox
    Friend WithEvents txtNombre As TextBox
    Friend WithEvents btnmail As Button
    Friend WithEvents btnNuevo As Button
    Friend WithEvents btnEliminar As Button
    Friend WithEvents btnModificar As Button
    Friend WithEvents btnAgregar As Button
    Friend WithEvents btnCancelar As Button
    Friend WithEvents dgvClientes As DataGridView
    Friend WithEvents Label7 As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel
    Friend WithEvents btnCerrar As Button
End Class