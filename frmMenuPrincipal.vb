Imports System.Windows.Forms

Public Class frmMenuPrincipal

    Private Sub ShowNewForm(ByVal sender As Object, ByVal e As EventArgs)
        ' Create a new instance of the child form.

    End Sub

    Private Sub OpenFile(ByVal sender As Object, ByVal e As EventArgs)

    End Sub

    Private Sub SaveAsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)

    End Sub

    Private Sub ExitToolsStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub CutToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Use My.Computer.Clipboard to insert the selected text or images into the clipboard
    End Sub

    Private Sub CopyToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Use My.Computer.Clipboard to insert the selected text or images into the clipboard
    End Sub

    Private Sub PasteToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Use My.Computer.Clipboard.GetText() or My.Computer.Clipboard.GetData to retrieve information from the clipboard.
    End Sub

    Private Sub ToolBarToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Me.ToolStrip.Visible = Me.ToolBarToolStripMenuItem.Checked
    End Sub

    Private Sub StatusBarToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
    End Sub

    Private Sub CascadeToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
    End Sub

    Private Sub TileVerticalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
    End Sub

    Private Sub TileHorizontalToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
    End Sub

    Private Sub ArrangeIconsToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        LayoutMdi(MdiLayout.ArrangeIcons)
    End Sub

    Private Sub CloseAllToolStripMenuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        ' Close all child forms of the parent.

    End Sub

    Private m_ChildFormNumber As Integer

    Private Function Carga_formulario(ByVal form As Form) As Boolean
        ' Chequeo si ya está abierto.
        For Each f As Form In Application.OpenForms
            ' Si está abierto devuelvo False (no se puede abrir).
            If f.Name = form.Name Then
                form.Select()
                Return False
            End If
        Next
        ' Si se llega a este punto es porque no está abierto.
        ' Abro el formulario.
        form.MdiParent = Me
        form.Show()
        ' Indico apertura exitosa.
        Return True
    End Function

    Private Sub ProductosToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ProductosToolStripMenuItem.Click
        Carga_formulario(frmProductos)
    End Sub

    Private Sub ClientesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ClientesToolStripMenuItem.Click
        Carga_formulario(frmClientes)
    End Sub

    Private Sub VentasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles VentasToolStripMenuItem.Click
        Carga_formulario(frmVenta)
    End Sub

    Private Sub CategoriasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CategoriasToolStripMenuItem.Click
        Carga_formulario(frmCategorias)
    End Sub

    Private Sub ConsultaDeVentasToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ConsultaDeVentasToolStripMenuItem.Click
        Dim f As New frmConsultaVentas
        f.MdiParent = Me
        f.Show()
    End Sub

    Private Sub frmMenuPrincipal_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub RespaldarYRestaurarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RespaldarYRestaurarToolStripMenuItem.Click

        Try
            sfdRespaldo.Filter = "Base de datos Access|*.accdb"
            sfdRespaldo.InitialDirectory = BaseDeDatos.CarpetaRespaldos()
            sfdRespaldo.FileName = $"Comercial_{Date.Now:yyyy-MM-dd_HHmm}.accdb"
            If sfdRespaldo.ShowDialog() <> DialogResult.OK Then Exit Sub

            BaseDeDatos.Respaldar(sfdRespaldo.FileName)

            Dim mensaje = "Respaldo guardado en:" & vbCrLf & sfdRespaldo.FileName
            If BaseDeDatos.CarpetaGoogleDrive() IsNot Nothing AndAlso
        sfdRespaldo.FileName.StartsWith(BaseDeDatos.CarpetaGoogleDrive(), StringComparison.OrdinalIgnoreCase) Then
                mensaje &= vbCrLf & vbCrLf & "Google Drive lo subirá a la nube automáticamente."
            End If
            MessageBox.Show(mensaje, "Respaldo", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("No se pudo hacer el respaldo: " & ex.Message,
                     "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try


    End Sub

    ' Cierra los formularios hijos MDI abiertos para liberar conexiones y evitar datos desactualizados
    Private Sub RefrescarFormulariosAbiertos()
        For Each hijo As Form In Me.MdiChildren
            hijo.Close()
        Next
    End Sub

    Private Sub RestaurarToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RestaurarToolStripMenuItem.Click
        Try
            ofdrestaurar.Filter = "Base de datos Access (*.accdb)|*.accdb"
            ofdrestaurar.InitialDirectory = BaseDeDatos.CarpetaRespaldos()
            ofdrestaurar.FileName = ""

            If ofdrestaurar.ShowDialog() <> DialogResult.OK Then Exit Sub

            Dim archivo As String = ofdrestaurar.FileName

            If String.Equals(IO.Path.GetFullPath(archivo), IO.Path.GetFullPath(BaseDeDatos.Ruta),
                             StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("Elegiste la base que está en uso. Seleccioná un archivo de respaldo.",
                                "Restaurar", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Not BaseDeDatos.EsRespaldoValido(archivo) Then
                MessageBox.Show("El archivo elegido no es un respaldo válido de este programa.",
                                "Restaurar", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If MessageBox.Show("Se reemplazarán TODOS los datos actuales por los del respaldo:" & vbCrLf &
                               archivo & vbCrLf & vbCrLf & "¿Desea continuar?",
                               "Confirmar restauración", MessageBoxButtons.YesNo,
                               MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) = DialogResult.No Then
                Exit Sub
            End If

            Dim copiaSeguridad As String = BaseDeDatos.Restaurar(archivo)

            RefrescarFormulariosAbiertos()

            Dim mensaje As String = "La base se restauró correctamente."
            If copiaSeguridad IsNot Nothing Then
                mensaje &= vbCrLf & vbCrLf & "Por las dudas, los datos anteriores se guardaron en:" &
                           vbCrLf & copiaSeguridad
            End If

            MessageBox.Show(mensaje, "Restaurar", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("No se pudo restaurar la base: " & ex.Message,
                            "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

End Class