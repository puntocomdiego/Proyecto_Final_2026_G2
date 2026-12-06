Imports System.Data.OleDb
Public Class BaseDeDatos
    Public Shared ReadOnly Ruta As String =
    IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "comercial.accdb")
    Public Shared ReadOnly RutaScript As String =
    IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CrearBD.sql")
    Public Shared ReadOnly CadenaConexion As String =
    $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={Ruta};"

    Public Shared Function Existe() As Boolean
        Return IO.File.Exists(Ruta)
    End Function

    ' Crea el archivo .accdb vacío y ejecuta las sentencias del script SQL
    Public Shared Sub Crear()
        If Not IO.File.Exists(RutaScript) Then
            Throw New IO.FileNotFoundException("No se encontró el script de creación.", RutaScript)
        End If

        ' 1) Crear el archivo vacío con ADOX (late binding, no hace falta agregar referencias)
        Dim catalogo As Object = CreateObject("ADOX.Catalog")
        Dim conexion As Object = catalogo.Create(CadenaConexion)
        conexion.Close()

        ' 2) Ejecutar el script, una sentencia por vez (Access no acepta varias juntas)
        Try
            Using cn As New OleDbConnection(CadenaConexion)
                cn.Open()
                For Each sentencia In LeerSentencias(RutaScript)
                    Using cmd As New OleDbCommand(sentencia, cn)
                        cmd.ExecuteNonQuery()
                    End Using
                Next
            End Using
        Catch
            ' Si el script falla, no dejamos una base a medio crear
            OleDbConnection.ReleaseObjectPool()
            GC.Collect()
            GC.WaitForPendingFinalizers()
            IO.File.Delete(Ruta)
            Throw
        End Try
    End Sub

    ' Copia la base al destino indicado (sobrescribe si ya existe)
    Public Shared Sub Respaldar(destino As String)
        ' Libera las conexiones que OleDb mantiene abiertas en el pool
        OleDbConnection.ReleaseObjectPool()
        IO.File.Copy(Ruta, destino, True)
    End Sub

    ' Verifica que el archivo sea una base válida para este programa
    ' Tablas y columnas que tiene que tener un respaldo (igual que CrearBD.sql)
    Private Shared ReadOnly EstructuraEsperada As New Dictionary(Of String, String()) From {
        {"Categorias", {"IdCategoria", "Nombre"}},
        {"Clientes", {"IdCliente", "Documento", "Nombre", "Apellido", "Telefono", "Email", "Direccion", "Activo"}},
        {"DetalleVentas", {"IdDetalle", "IdVenta", "IdProducto", "Cantidad", "PrecioUnitario", "Subtotal"}},
        {"Productos", {"IdProducto", "Codigo", "Descripcion", "Precio", "Stock", "StockMinimo", "Activo"}},
        {"Temp", {"ID", "IdVenta", "IdProducto", "Descripcion", "Cantidad", "PrecioUnita", "Subtotal"}},
        {"Ventas", {"IdVenta", "Fecha", "IdCliente", "Total", "FormaPago"}}
    }

    ' Verifica que el archivo sea una base válida para este programa.
    ' No ejecuta consultas que puedan fallar: con .NET 8 + ACE, un error de OleDb
    ' puede terminar en AccessViolationException, que no se puede atrapar y cierra la app.
    ' Por eso primero mira la cabecera del archivo y después lee el esquema (tablas y columnas).
    Public Shared Function EsRespaldoValido(archivo As String) As Boolean
        Try
            If Not EsArchivoAccess(archivo) Then Return False

            Using cn As New OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={archivo};Mode=Read;")
                cn.Open()

                ' Una sola lectura del esquema: todas las columnas de todas las tablas
                Dim columnas As DataTable = cn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, Nothing)
                Dim existentes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
                For Each fila As DataRow In columnas.Rows
                    existentes.Add($"{fila("TABLE_NAME")}.{fila("COLUMN_NAME")}")
                Next

                For Each tabla In EstructuraEsperada
                    For Each columna In tabla.Value
                        If Not existentes.Contains($"{tabla.Key}.{columna}") Then Return False
                    Next
                Next
            End Using
            Return True
        Catch
            Return False
        End Try
    End Function

    ' Un .accdb empieza con la firma "Standard ACE DB" (y un .mdb con "Standard Jet DB").
    ' Así evitamos pedirle a OleDb que abra algo que no es una base de Access.
    Private Shared Function EsArchivoAccess(archivo As String) As Boolean
        If Not IO.File.Exists(archivo) Then Return False
        Dim cabecera(19) As Byte
        Using fs As New IO.FileStream(archivo, IO.FileMode.Open, IO.FileAccess.Read, IO.FileShare.ReadWrite)
            If fs.Read(cabecera, 0, cabecera.Length) < cabecera.Length Then Return False
        End Using
        Dim firma = Text.Encoding.ASCII.GetString(cabecera, 4, 15)
        Return firma = "Standard ACE DB" OrElse firma = "Standard Jet DB"
    End Function

    ' Reemplaza la base actual por el respaldo. Antes guarda una copia de la
    ' base actual por si el usuario se arrepiente. Devuelve la ruta de esa copia.
    Public Shared Function Restaurar(respaldo As String) As String
        Dim copiaSeguridad As String = Nothing
        If Existe() Then
            copiaSeguridad = IO.Path.Combine(CarpetaRespaldos(),
            $"Datos_antes_de_restaurar_{Date.Now:yyyy-MM-dd_HHmmss}.accdb")
            Respaldar(copiaSeguridad)
        End If

        OleDbConnection.ReleaseObjectPool()
        IO.File.Copy(respaldo, Ruta, True)
        Return copiaSeguridad
    End Function

    ' Carpeta sugerida para los respaldos: dentro de Google Drive si está
    ' instalado "Google Drive para escritorio", si no en Mis Documentos
    Public Shared Function CarpetaRespaldos() As String
        Dim baseCarpeta As String = CarpetaGoogleDrive()
        If baseCarpeta Is Nothing Then
            baseCarpeta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
        End If
        Dim carpeta = IO.Path.Combine(baseCarpeta, "Respaldos Proyecto_G2")
        IO.Directory.CreateDirectory(carpeta)
        Return carpeta
    End Function

    ' Google Drive para escritorio monta una unidad (normalmente G:) con la carpeta "Mi unidad"
    Public Shared Function CarpetaGoogleDrive() As String
        For Each unidad In IO.DriveInfo.GetDrives()
            If Not unidad.IsReady Then Continue For
            For Each nombre In {"Mi unidad", "My Drive"}
                Dim ruta = IO.Path.Combine(unidad.RootDirectory.FullName, nombre)
                If IO.Directory.Exists(ruta) Then Return ruta
            Next
        Next
        Return Nothing
    End Function

    ' Quita los comentarios (--) y separa el script por punto y coma
    Private Shared Function LeerSentencias(archivo As String) As List(Of String)
        Dim lineas = IO.File.ReadAllLines(archivo).
        Where(Function(l) Not l.Trim().StartsWith("--"))
        Return String.Join(Environment.NewLine, lineas).
        Split(";"c).
        Select(Function(s) s.Trim()).
        Where(Function(s) s <> "").
        ToList()
    End Function
End Class
