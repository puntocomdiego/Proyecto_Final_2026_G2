Imports System.Diagnostics.CodeAnalysis
Imports System.IO
'Imports System.Net.Mime.MediaTypeNames
'Imports System.Reflection.Metadata
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports Excel = Microsoft.Office.Interop.Excel
Imports iFont = iTextSharp.text.Font

Public Class frmProductos
    Private idProductoSeleccionado As Integer = -1
    Private datos As New Cls_ProductoDatos()
    Private ruta As String = String.Empty
    Private tablaActual As DataTable
    Dim bcerrar As Boolean = False

    Private Sub frmProductos_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CargarCategorias()
        ConfigurarGrilla()
        MostrarProductos(datos.ListarProductos())
        BotonPrimario(Me.btnAgregar)
        BotonSecundario(Me.btnModificar)
        BotonSecundario(Me.btnNuevo)
        BotonSecundario(Me.btnCategorias)
        BotonSecundario(Me.btnBuscar)
        BotonSecundario(Me.btnLimpiar)
        BotonSecundario(Me.btnexportar)
        BotonPeligro(Me.btnEliminar)
        BotonSecundario(Me.btnFin)
        AplicarEstiloGrilla(dgvProductos)
        AplicarEstiloFormulario(Me, "Gestión de Productos")

    End Sub
    Private Sub CargarCategorias()
        Try
            Dim consulta As String = "SELECT Categorias.IdCategoria, Categorias.Nombre " _
+ "From Categorias " _
+ "Order By Categorias.Nombre;"
            Dim dt As DataTable = datos.Listar

            cmbCategorias.DataSource = dt
            cmbCategorias.DisplayMember = "Nombre"
            cmbCategorias.ValueMember = "IdCategoria"
            cmbCategorias.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Error al cargar las categorías: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub ConfigurarGrilla()
        dgvProductos.AutoGenerateColumns = True
        dgvProductos.ReadOnly = True
        dgvProductos.AllowUserToAddRows = False
        dgvProductos.MultiSelect = False
        dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    End Sub
    Private Sub MostrarProductos(dt As DataTable)
        dgvProductos.DataSource = dt

        If dt.Rows.Count = 0 Then Exit Sub

        dgvProductos.Columns("Codigo").HeaderText = "Código"
        dgvProductos.Columns("Descripcion").HeaderText = "Descripción"
        dgvProductos.Columns("StockMinimo").HeaderText = "Stock Mínimo"
        dgvProductos.Columns("Precio").HeaderText = "Precio"
        dgvProductos.Columns("Stock").HeaderText = "Stock Disponible"
        dgvProductos.Columns("Precio").DefaultCellStyle.Format = "C2"
        dgvProductos.Columns("Precio").DefaultCellStyle.FormatProvider =
            Globalization.CultureInfo.GetCultureInfo("es-UY")
    End Sub

    Private Sub Limpiar()
        txtCodigo.Clear()
        txtDescripcion.Clear()
        txtPrecio.Clear()
        txtBuscar.Clear()
        txtBuscar.Visible = False
        btnBuscar.Visible = True
        txtStock.Clear()
        txtStockminimo.Clear()
    End Sub
    Private Sub VerificarStockMinimo()
        If Not dgvProductos.Columns.Contains("Stock") OrElse
        Not dgvProductos.Columns.Contains("StockMinimo") Then Exit Sub

        For Each row As DataGridViewRow In dgvProductos.Rows
            If row.IsNewRow Then Continue For

            Dim valorStock As Object = row.Cells("Stock").Value
            Dim valorMinimo As Object = row.Cells("StockMinimo").Value

            ' Color.Empty devuelve la fila al color normal de la grilla
            row.DefaultCellStyle.BackColor = Color.Empty

            If valorStock Is Nothing OrElse IsDBNull(valorStock) OrElse
            valorMinimo Is Nothing OrElse IsDBNull(valorMinimo) Then Continue For

            If Convert.ToInt32(valorStock) <= Convert.ToInt32(valorMinimo) Then
                row.DefaultCellStyle.BackColor = Color.LightCoral
            End If
        Next
    End Sub
    Private Sub btnAgregar_Click(sender As Object, e As EventArgs) Handles btnAgregar.Click
        If Not DatosValidos() Then Exit Sub
        Try
            Dim p As New Cls_Producto()
            p.Codigo = txtCodigo.Text.Trim()
            p.Descripcion = txtDescripcion.Text.Trim()
            p.Precio = Decimal.Parse(txtPrecio.Text)
            p.Stock = Integer.Parse(txtStock.Text)
            p.StockMinimo = Integer.Parse(txtStockminimo.Text)
            p.IdCategoria = Convert.ToInt32(cmbCategorias.SelectedValue)
            p.Activo = chkActivo.Checked

            If datos.Agregar(p) Then
                MostrarProductos(datos.ListarProductos())
                MsgBox("Producto agregado correctamente.", MsgBoxStyle.Information, "Éxito")
                chkActivo.Visible = False
            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo agregar el producto: " & ex.Message)
        End Try
    End Sub

    Private Sub btnLimpiar_Click(sender As Object, e As EventArgs) Handles btnLimpiar.Click
        dgvProductos.ClearSelection()
        idProductoSeleccionado = -1
        txtBuscar.Clear()
        txtBuscar.Visible = False
        btnok.Visible = False
        btnBuscar.Enabled = True
        LimpiarCampos()
        MsgBox("Se han limpiado los campos del formulario.", MsgBoxStyle.Information, "Campos Limpiados")
    End Sub

    Private Sub LimpiarCampos()
        idProductoSeleccionado = -1
        txtCodigo.Clear()
        txtDescripcion.Clear()
        txtPrecio.Clear()
        txtStock.Clear()
        txtStockminimo.Clear()
        cmbCategorias.SelectedIndex = -1
        txtCodigo.Focus()
        btnEliminar.Enabled = False
        btnModificar.Enabled = False
        btnAgregar.Enabled = False
        chkActivo.Visible = False

    End Sub

    Private Sub btnBuscar_Click(sender As Object, e As EventArgs) Handles btnBuscar.Click
        txtBuscar.Visible = True
        btnBuscar.Enabled = False
        btnok.Visible = True
    End Sub

    Private Function DatosValidos() As Boolean
        If txtCodigo.Text.Trim() = "" Then
            MessageBox.Show("Ingresá el código por favor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtCodigo.Focus()
            Return False
        End If

        If txtDescripcion.Text.Trim() = "" Then
            MessageBox.Show("Ingresá la descripción por favor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtDescripcion.Focus()
            Return False
        End If

        Dim p As Decimal
        If Not Decimal.TryParse(txtPrecio.Text, p) Then
            MessageBox.Show("El precio debe ser un número válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtPrecio.Focus()
            Return False
        End If

        Dim s As Integer
        If Not Integer.TryParse(txtStock.Text, s) Then
            MessageBox.Show("El stock debe ser un número entero válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStock.Focus()
            Return False
        End If

        Dim sm As Integer
        If Not Integer.TryParse(txtStockminimo.Text, sm) Then
            MessageBox.Show("El stock mínimo debe ser un número entero válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtStockminimo.Focus()
            Return False
        End If

        If cmbCategorias.SelectedIndex = -1 Then
            MessageBox.Show("Seleccioná una categoría por favor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbCategorias.Focus()
            Return False
        End If
        Return True
    End Function

    Private Sub btnModificar_Click(sender As Object, e As EventArgs) Handles btnModificar.Click
        If idProductoSeleccionado = -1 Then
            MessageBox.Show("Seleccione un producto de la grilla para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not DatosValidos() Then Exit Sub
        Try
            Dim p As New Cls_Producto()
            p.IdProducto = idProductoSeleccionado
            p.Codigo = txtCodigo.Text.Trim()
            p.Descripcion = txtDescripcion.Text.Trim()
            p.Precio = Decimal.Parse(txtPrecio.Text)
            p.Stock = Integer.Parse(txtStock.Text)
            p.StockMinimo = Integer.Parse(txtStockminimo.Text)
            p.IdCategoria = Convert.ToInt32(cmbCategorias.SelectedValue)
            p.Activo = chkActivo.Checked

            If datos.Modificar(p) Then
                MessageBox.Show("Producto modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)
                MostrarProductos(datos.ListarProductos())
                LimpiarCampos()
                idProductoSeleccionado = -1
                btnEliminar.Enabled = False
                chkActivo.Visible = False
            Else
                MessageBox.Show("No se pudo realizar la modificación en la base de datos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo modificar el producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEliminar_Click(sender As Object, e As EventArgs) Handles btnEliminar.Click
        If idProductoSeleccionado <= 0 Then
            MessageBox.Show("Seleccione un producto de la grilla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If MessageBox.Show("¿Eliminar el producto seleccionado?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then
            Exit Sub
        End If

        Try
            If datos.EliminarPorId(idProductoSeleccionado) Then
                MostrarProductos(datos.ListarProductos())
                LimpiarCampos()
                idProductoSeleccionado = -1
            End If
        Catch ex As Exception
            MessageBox.Show("No se pudo eliminar el producto: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvProductos_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvProductos.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = dgvProductos.Rows(e.RowIndex)

            idProductoSeleccionado = Convert.ToInt32(row.Cells("IdProducto").Value)
            txtCodigo.Text = row.Cells("Codigo").Value.ToString()
            txtDescripcion.Text = row.Cells("Descripcion").Value.ToString()
            txtPrecio.Text = row.Cells("Precio").Value.ToString()
            txtStock.Text = row.Cells("Stock").Value.ToString()
            txtStockminimo.Text = row.Cells("StockMinimo").Value.ToString()

            If row.Cells("Nombre").Value IsNot Nothing Then
                cmbCategorias.Text = row.Cells("Nombre").Value.ToString()
            End If
            If row.Cells("Activo").Value IsNot Nothing AndAlso Not IsDBNull(row.Cells("Activo").Value) Then
                chkActivo.Checked = Convert.ToBoolean(row.Cells("Activo").Value)
            End If

            btnEliminar.Enabled = True
            btnModificar.Enabled = True
            chkActivo.Visible = True
        End If
    End Sub
    Private Sub dgvProductos_MouseDown(sender As Object, e As MouseEventArgs) Handles dgvProductos.MouseDown
        Dim hitTest As DataGridView.HitTestInfo = dgvProductos.HitTest(e.X, e.Y)
        If hitTest.Type = DataGridViewHitTestType.None Then
            dgvProductos.ClearSelection()
            idProductoSeleccionado = -1
            LimpiarCampos()
        End If
    End Sub

    Private Sub txtBuscar_TextChanged(sender As Object, e As EventArgs) Handles txtBuscar.TextChanged

        Try
            Dim dt As DataTable = datos.Buscar(txtBuscar.Text.Trim())

            dgvProductos.DataSource = dt

            If dt.Rows.Count > 0 Then
            End If
        Catch ex As Exception
            MessageBox.Show("Error en la búsqueda: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub
    Private Sub btnok_Click(sender As Object, e As EventArgs) Handles btnok.Click
        txtBuscar.Visible = False
        btnBuscar.Enabled = True
        btnok.Visible = False
        txtBuscar.Text = String.Empty
    End Sub

    Private Sub txtCodigo_GotFocus(sender As Object, e As EventArgs) Handles txtCodigo.GotFocus
        txtCodigo.BackColor = Color.LightGreen
    End Sub
    Private Sub txtCodigo_LostFocus(sender As Object, e As EventArgs) Handles txtCodigo.LostFocus
        txtCodigo.BackColor = Color.White
    End Sub
    Private Sub txtDescripcion_GotFocus(sender As Object, e As EventArgs) Handles txtDescripcion.GotFocus
        txtDescripcion.BackColor = Color.LightGreen
    End Sub
    Private Sub txtDescripcion_LostFocus(sender As Object, e As EventArgs) Handles txtDescripcion.LostFocus
        txtDescripcion.BackColor = Color.White
    End Sub
    Private Sub txtPrecio_GotFocus(sender As Object, e As EventArgs) Handles txtPrecio.GotFocus
        txtPrecio.BackColor = Color.LightGreen
    End Sub
    Private Sub txtPrecio_LostFocus(sender As Object, e As EventArgs) Handles txtPrecio.LostFocus
        txtPrecio.BackColor = Color.White
    End Sub
    Private Sub txtStock_GotFocus(sender As Object, e As EventArgs) Handles txtStock.GotFocus
        txtStock.BackColor = Color.LightGreen
    End Sub
    Private Sub txtStock_LostFocus(sender As Object, e As EventArgs) Handles txtStock.LostFocus
        txtStock.BackColor = Color.White
    End Sub
    Private Sub txtStockminimo_GotFocus(sender As Object, e As EventArgs) Handles txtStockminimo.GotFocus
        txtStockminimo.BackColor = Color.LightGreen
        btnAgregar.Enabled = True
    End Sub
    Private Sub txtStockminimo_LostFocus(sender As Object, e As EventArgs) Handles txtStockminimo.LostFocus
        txtStockminimo.BackColor = Color.White
    End Sub

    Private Sub btnFin_Click(sender As Object, e As EventArgs) Handles btnFin.Click
        Dim respuesta As DialogResult = MessageBox.Show("¿Desea salir del Programa?", "Confirmar",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        bcerrar = True
        If respuesta = DialogResult.Yes Then
            bcerrar = True
            Me.Close()
            MsgBox("Gracias por utilizar el programa!", MsgBoxStyle.Information, "Fin del programa")
        Else
            bcerrar = False
        End If
    End Sub

    Private Sub btnNuevo_Click(sender As Object, e As EventArgs) Handles btnNuevo.Click
        LimpiarCampos()
        txtCodigo.Focus()
        MsgBox("Ingrese los datos del nuevo producto y luego presione el botón 'Agregar'.", MsgBoxStyle.Information, "Nuevo Producto")
        btnAgregar.Enabled = True
        chkActivo.Visible = True
    End Sub

    Private Sub dgvProductos_DataBindingComplete(sender As Object, e As DataGridViewBindingCompleteEventArgs) Handles dgvProductos.DataBindingComplete
        VerificarStockMinimo()
    End Sub
    Private Sub txtCodigo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtCodigo.KeyPress
        If InStr("0123456789" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        If Chr(13) = e.KeyChar Then
            txtDescripcion.Focus()
        End If
    End Sub
    Private Sub txtdescripcion_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtDescripcion.KeyPress
        If e.KeyChar = Chr(8) AndAlso String.IsNullOrWhiteSpace(txtDescripcion.Text) Then
            e.Handled = True
            txtCodigo.Focus()
            Return
        End If

        If InStr("0123456789ZXCVBNMASDFGHJKLQWERTYUIOPzxcvbnmasdfghjklqwertyuiopáíéúóúñÁÉÍÓÚÑ " & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        If Chr(13) = e.KeyChar Then
            txtPrecio.Focus()
        End If
    End Sub
    Private Sub txtprecio_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtPrecio.KeyPress
        If e.KeyChar = Chr(8) AndAlso String.IsNullOrWhiteSpace(txtPrecio.Text) Then
            e.Handled = True
            txtDescripcion.Focus()
            Return
        End If

        If InStr("0123456789" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        If Chr(13) = e.KeyChar Then
            txtStock.Focus()
        End If
    End Sub
    Private Sub txtStock_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStock.KeyPress
        If e.KeyChar = Chr(8) AndAlso String.IsNullOrWhiteSpace(txtStock.Text) Then
            e.Handled = True
            txtPrecio.Focus()
            Return
        End If

        If InStr("0123456789" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        If Chr(13) = e.KeyChar Then
            txtStockminimo.Focus()
        End If
    End Sub
    Private Sub txtStockminimo_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtStockminimo.KeyPress
        If e.KeyChar = Chr(8) AndAlso String.IsNullOrWhiteSpace(txtStockminimo.Text) Then
            e.Handled = True
            txtStock.Focus()
            Return
        End If

        If InStr("0123456789" & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        If Chr(13) = e.KeyChar Then
            btnAgregar.PerformClick()
        End If
    End Sub
    Private Sub txtbuscar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtBuscar.KeyPress
        If InStr("0123456789ZXCVBNMASDFGHJKLQWERTYUIOPzxcvbnmasdfghjklqwertyuiopáíéúóúñÁÉÍÓÚÑ " & Chr(8), e.KeyChar) Then
            e.Handled = False
        Else
            e.Handled = True
        End If

        If Chr(13) = e.KeyChar Then
            btnok.PerformClick()
        End If
    End Sub

    Private Sub rdexcel_CheckedChanged(sender As Object, e As EventArgs) Handles rdexcel.CheckedChanged
        If rdexcel.Checked Then
            btnexportar.Enabled = True
        End If
    End Sub

    Private Sub rdpdf_CheckedChanged(sender As Object, e As EventArgs) Handles rdpdf.CheckedChanged
        If rdpdf.Checked Then
            btnexportar.Enabled = True
        End If
    End Sub

    Private Sub btnexportar_Click(sender As Object, e As EventArgs) Handles btnexportar.Click

        If dgvProductos.Rows.Count <= 1 Then
            MessageBox.Show("No hay datos en la grilla para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If rdexcel.Checked = False AndAlso rdpdf.Checked = False Then
            MessageBox.Show("Seleccione una opción para Exportar.", "Aviso",
                 MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If rdpdf.Checked = True Then
            Using sfd As New SaveFileDialog
                sfd.Filter = "Archivo PDF (*.pdf)|*.pdf"
                sfd.FileName = "ListadoProductos.pdf"

                If sfd.ShowDialog = DialogResult.OK Then
                    Try
                        Dim ruta = sfd.FileName
                        Dim document As New Document(PageSize.A4.Rotate, 36, 36, 50, 55)

                        Using fs As New FileStream(ruta, FileMode.Create)
                            Dim writer = PdfWriter.GetInstance(document, fs)
                            writer.PageEvent = New piedepagina   ' Activa el pie con numeración
                            document.Open

                            ExportarDatosPDF(document)

                            document.Close
                        End Using

                        MsgBox("PDF generado correctamente.", MsgBoxStyle.Information)
                    Catch ex As Exception
                        MsgBox("Error al generar el PDF: " & ex.Message)
                    End Try
                End If
            End Using

            'Guardar como .csv Compatible con Excel
        ElseIf rdexcel.Checked = True Then
            Using sfd As New SaveFileDialog
                sfd.Filter = "Archivo CSV compatible con Excel (*.csv)|*.csv"
                sfd.FileName = cmbCategorias.Text & "ListadoProductos.csv"

                If sfd.ShowDialog = DialogResult.OK Then
                    ExportarAExcel(sfd.FileName) ' <-- Ya lee directo de la pantalla
                End If
            End Using
        End If

    End Sub
    Public Sub ExportarDatosPDF(ByVal document As Document)
        Try
            ' ---- Paleta ----
            Dim colorTitulo As New BaseColor(41, 84, 148)     ' azul
            Dim colorHeader As New BaseColor(41, 84, 148)
            Dim colorZebra As New BaseColor(238, 242, 248)    ' gris muy claro
            Dim colorBorde As New BaseColor(210, 210, 210)

            ' ---- Fuentes reutilizables ----
            Dim fTitulo As iFont = FontFactory.GetFont("Helvetica", 20, iFont.BOLD, colorTitulo)
            Dim fSub As iFont = FontFactory.GetFont("Helvetica", 11, iFont.NORMAL, BaseColor.GRAY)
            Dim fHeader As iFont = FontFactory.GetFont("Helvetica", 9, iFont.BOLD, BaseColor.WHITE)
            Dim fCelda As iFont = FontFactory.GetFont("Helvetica", 9, iFont.NORMAL, New BaseColor(40, 40, 40))

            ' ---- Configuración de columnas que son dinero ----
            Dim columnasMoneda As String() = {"Precio"}

            ' ---- Encabezado del documento ----
            Dim encabezado As New Paragraph("Listado de Productos", fTitulo)
            encabezado.SpacingAfter = 4
            document.Add(encabezado)

            document.Add(New Paragraph("Categoría / Filtro: " & If(String.IsNullOrEmpty(cmbCategorias.Text), "Todos", cmbCategorias.Text), fSub))

            Dim texto As New Paragraph("Fecha de exportación: " & Now.ToString("dd/MM/yyyy"), fSub)
            texto.SpacingAfter = 14
            document.Add(texto)

            ' ---- Tabla ----
            Dim datatable As New PdfPTable(dgvProductos.ColumnCount)
            datatable.SetWidths(GetColumnasSize(dgvProductos))
            datatable.WidthPercentage = 100
            datatable.SpacingBefore = 4

            ' Precalcular banderas de moneda por columna
            Dim esMoneda(dgvProductos.ColumnCount - 1) As Boolean
            For j As Integer = 0 To dgvProductos.ColumnCount - 1
                Dim h As String = dgvProductos.Columns(j).HeaderText
                esMoneda(j) = Array.IndexOf(columnasMoneda, h) >= 0
            Next

            ' ---- Fila de encabezado de columnas ----
            For j As Integer = 0 To dgvProductos.ColumnCount - 1
                Dim c As New PdfPCell(New Phrase(dgvProductos.Columns(j).HeaderText, fHeader))
                c.BackgroundColor = colorHeader
                c.HorizontalAlignment = Element.ALIGN_CENTER
                c.VerticalAlignment = Element.ALIGN_MIDDLE
                c.Padding = 6
                c.BorderColor = BaseColor.WHITE
                datatable.AddCell(c)
            Next
            datatable.HeaderRows = 1   ' Se repite el encabezado en cada página

            ' ---- Filas de datos ----
            For i As Integer = 0 To dgvProductos.Rows.Count - 1
                ' Salta la fila vacía del final del DataGridView si existe
                If dgvProductos.Rows(i).IsNewRow Then Continue For

                Dim fondo As BaseColor = If(i Mod 2 = 0, BaseColor.WHITE, colorZebra)

                For j As Integer = 0 To dgvProductos.ColumnCount - 1
                    Dim valor As Object = dgvProductos(j, i).Value
                    Dim textoCelda As String = ""

                    If dgvProductos.Columns(j).HeaderText.ToLower() = "activo" Then
                        If valor IsNot Nothing AndAlso CBool(valor) = True Then
                            textoCelda = "SÍ"
                        Else
                            textoCelda = "NO"
                        End If
                    Else
                        textoCelda = FormatearValor(valor, esMoneda(j))
                    End If

                    Dim c As New PdfPCell(New Phrase(textoCelda, fCelda))
                    c.BackgroundColor = fondo
                    c.Padding = 5
                    c.HorizontalAlignment = AlinearPorTipo(valor)
                    c.VerticalAlignment = Element.ALIGN_MIDDLE
                    c.BorderColor = colorBorde
                    datatable.AddCell(c)
                Next
            Next

            document.Add(datatable)
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub ExportarAExcel(rutaDestino As String)
        ' 1. Validar que la grilla tenga filas (excluyendo la de nueva entrada si la hubiera)
        If dgvProductos Is Nothing OrElse dgvProductos.Rows.Count <= 1 Then
            MessageBox.Show("No hay datos en la grilla para exportar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Dim sb As New System.Text.StringBuilder()

            ' 2. Generar los encabezados de las columnas
            Dim nombresColumna As New List(Of String)()
            For col As Integer = 0 To dgvProductos.ColumnCount - 1
                nombresColumna.Add(dgvProductos.Columns(col).HeaderText)
            Next
            sb.AppendLine(String.Join(";", nombresColumna))

            ' 3. Recorrer las filas del DataGridView
            For fila As Integer = 0 To dgvProductos.Rows.Count - 1
                ' Salta la fila vacía del final del DataGridView si existe
                If dgvProductos.Rows(fila).IsNewRow Then Continue For

                Dim valoresFila As New List(Of String)()

                For col As Integer = 0 To dgvProductos.ColumnCount - 1
                    Dim valor As Object = dgvProductos(col, fila).Value
                    Dim textoCelda As String = ""

                    If dgvProductos.Columns(col).HeaderText.ToLower() = "activo" Then
                        If valor IsNot Nothing AndAlso CBool(valor) = True Then
                            textoCelda = "SÍ"
                        Else
                            textoCelda = "NO"
                        End If
                    Else
                        ' Limpia caracteres especiales para que no rompan el formato CSV/Excel
                        textoCelda = If(valor IsNot Nothing, valor.ToString().Replace(";", ","), "")
                    End If

                    valoresFila.Add(textoCelda)
                Next

                sb.AppendLine(String.Join(";", valoresFila))
            Next

            ' 4. Guardar el archivo usando codificación UTF-8 para las tildes
            System.IO.File.WriteAllText(rutaDestino, sb.ToString(), System.Text.Encoding.UTF8)

            MessageBox.Show("Datos exportados correctamente a Excel en: " & rutaDestino,
                     "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Error al exportar a Excel: " & ex.Message, "Error",
                     MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Public Function GetColumnasSize(ByVal dg As DataGridView) As Single()
        Dim values As Single() = New Single(dg.ColumnCount - 1) {}
        For i As Integer = 0 To dg.ColumnCount - 1
            values(i) = CSng(dg.Columns(i).Width)
        Next
        Return values
    End Function
    Private Sub ReleaseObject(obj As Object)
        Try
            Runtime.InteropServices.Marshal.ReleaseComObject(obj)
        Catch
        Finally
            obj = Nothing
        End Try
    End Sub
    Private Function AlinearPorTipo(ByVal valor As Object) As Integer
        If valor Is Nothing OrElse IsDBNull(valor) Then Return Element.ALIGN_LEFT
        If TypeOf valor Is DateTime Then Return Element.ALIGN_CENTER

        Dim n As Double
        If Double.TryParse(valor.ToString(), n) Then Return Element.ALIGN_RIGHT

        Return Element.ALIGN_LEFT
    End Function
    Private Function FormatearValor(ByVal valor As Object, ByVal esMoneda As Boolean) As String
        If valor Is Nothing OrElse IsDBNull(valor) Then Return ""

        If TypeOf valor Is DateTime Then
            Return CDate(valor).ToString("dd/MM/yyyy")
        End If

        Dim n As Double
        If Double.TryParse(valor.ToString(), n) Then
            If esMoneda Then Return Format(n, "$ #,##0.00")
        End If

        Return valor.ToString()
    End Function

    Private Sub frmProductos_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        If bcerrar = False Then
            Dim respuesta As DialogResult = MessageBox.Show("¿Desea salir del Programa?", "Confirmar",
                          MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If respuesta = DialogResult.No Then
                e.Cancel = True
            Else
                MsgBox("Gracias por utilizar el programa!", MsgBoxStyle.Information, "Fin del programa")
            End If
        End If
    End Sub

    Private Sub btnCategorias_Click(sender As Object, e As EventArgs) Handles btnCategorias.Click
        Dim frmCat As frmCategorias = Nothing

        If Me.MdiParent IsNot Nothing Then
            For Each hijo As Form In Me.MdiParent.MdiChildren
                If TypeOf hijo Is frmCategorias Then
                    frmCat = DirectCast(hijo, frmCategorias)
                    If frmCat.WindowState = FormWindowState.Minimized Then
                        frmCat.WindowState = FormWindowState.Normal
                    End If
                    Exit For
                End If
            Next
        End If

        If frmCat Is Nothing Then
            frmCat = New frmCategorias()
            If Me.MdiParent IsNot Nothing Then
                frmCat.MdiParent = Me.MdiParent
            End If
            frmCat.Show()
        End If

        ' Quita el manejador previo (si existía) para evitar que CategoriasCerrada se ejecute varias veces
        RemoveHandler frmCat.FormClosed, AddressOf CategoriasCerrada
        ' Asocia el evento FormClosed de frmCat al método CategoriasCerrada cuando se cierre la ventana
        AddHandler frmCat.FormClosed, AddressOf CategoriasCerrada

        Me.Enabled = False
        frmCat.Activate()
        frmCat.BringToFront()
    End Sub

    Private Sub CategoriasCerrada(sender As Object, e As FormClosedEventArgs)
        ' Vuelve a habilitar frmProductos para que se pueda utilizar nuevamentea cuando se cierra el frm categorias
        If Not Me.IsDisposed Then
            Me.Enabled = True
            Me.Activate()
        End If
    End Sub
End Class