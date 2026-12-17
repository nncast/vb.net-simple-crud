Imports System.Configuration
Imports System.Data.SQLite
Imports System.IO

Module Conn
    Public conn As New SQLiteConnection
    Public cmd As New SQLiteCommand
    Public da As New SQLiteDataAdapter
    Public ds As New DataSet
    Private tx As SQLiteTransaction

    ' The database is a single file, dbstudent.db, sitting next to
    ' simpleCRUD.exe. There is no server to install and no account to set up:
    ' the connection string in App.config (simpleCRUD.exe.config next to the
    ' program) only says where that file is, so it can be pointed somewhere
    ' else without rebuilding the app.
    Private Const ConnectionName As String = "StudentDb"

    ' Name of the schema script compiled into the exe. It is the repository's
    ' database\dbstudent.sql, linked into the project as an embedded resource,
    ' so there is exactly one copy of the schema to keep up to date.
    Private Const SchemaResource As String = "simpleCRUD.Schema.sql"

    Public Sub Connect()
        If tx IsNot Nothing Then Return
        Try
            If conn.State <> ConnectionState.Closed Then conn.Close()

            Dim setting As ConnectionStringSettings = ConfigurationManager.ConnectionStrings(ConnectionName)
            If setting Is Nothing OrElse String.IsNullOrWhiteSpace(setting.ConnectionString) Then
                MsgBox("The """ & ConnectionName & """ connection string is missing from the .config file.", MsgBoxStyle.Critical, "Database Error")
                Return
            End If

            ' |DataDirectory| in the connection string means "the folder the
            ' program is running from". Set it here so the first-run check
            ' below and SQLite itself agree on which file is meant.
            AppDomain.CurrentDomain.SetData("DataDirectory", AppDomain.CurrentDomain.BaseDirectory)

            conn.ConnectionString = setting.ConnectionString

            Dim path As String = DatabasePath(setting.ConnectionString)
            Dim isNewDatabase As Boolean = (path <> "" AndAlso Not File.Exists(path))

            conn.Open()

            ' Opening a missing file creates an empty one, so the schema has to
            ' go in before any form queries it.
            If isNewDatabase Then CreateSchema()
        Catch ex As Exception
            MsgBox("Could not open the database: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
        End Try
    End Sub

    ' Full path of the database file named by the connection string, or "" when
    ' it does not name a plain file (an in-memory database, for instance).
    Private Function DatabasePath(connectionString As String) As String
        Dim builder As New SQLiteConnectionStringBuilder(connectionString)
        Dim source As String = builder.DataSource
        If String.IsNullOrWhiteSpace(source) OrElse source.Equals(":memory:", StringComparison.OrdinalIgnoreCase) Then Return ""

        source = source.Replace("|DataDirectory|", AppDomain.CurrentDomain.BaseDirectory)
        Return Path.GetFullPath(source)
    End Function

    ' Runs the embedded schema script against the newly created file. Anything
    ' that goes wrong here would leave a half-built database behind, so the
    ' file is deleted and the error raised: a later run then starts clean
    ' instead of failing in a different way on every form.
    Private Sub CreateSchema()
        Dim script As String = ReadSchemaResource()
        If script = "" Then Throw New InvalidOperationException("The schema script is missing from the program.")

        Try
            Using create As New SQLiteCommand(script, conn)
                create.ExecuteNonQuery()
            End Using
        Catch
            Dim path As String = DatabasePath(conn.ConnectionString)
            conn.Close()
            Try
                If path <> "" AndAlso File.Exists(path) Then File.Delete(path)
            Catch
            End Try
            Throw
        End Try
    End Sub

    Private Function ReadSchemaResource() As String
        Using stream As Stream = Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(SchemaResource)
            If stream Is Nothing Then Return ""
            Using reader As New StreamReader(stream)
                Return reader.ReadToEnd()
            End Using
        End Using
    End Function

    ' Query parameter, e.g. P("@id", id). Anything typed by the user must be
    ' passed this way instead of being pasted into the SQL text.
    Public Function P(name As String, value As Object) As SQLiteParameter
        Return New SQLiteParameter(name, If(value, DBNull.Value))
    End Function

    Private Function NewCommand(query As String, params() As SQLiteParameter) As SQLiteCommand
        Dim c As New SQLiteCommand(query, conn, tx)
        If params IsNot Nothing AndAlso params.Length > 0 Then c.Parameters.AddRange(params)
        Return c
    End Function

    ' Runs a SELECT and loads the result into ds.Tables(Table). Inside a
    ' transaction errors are thrown (so the caller rolls back); otherwise the
    ' error is shown and an empty table is left in place.
    Public Sub GetQuery(Query As String, Table As String, ParamArray params() As SQLiteParameter)
        Try
            cmd = NewCommand(Query, params)
            da = New SQLiteDataAdapter(cmd)
            If ds.Tables.Contains(Table) Then ds.Tables.Remove(Table)
            da.Fill(ds, Table)
        Catch ex As Exception When tx Is Nothing
            If Not ds.Tables.Contains(Table) Then ds.Tables.Add(Table)
            ShowError(ex)
        End Try
    End Sub

    ' Runs an INSERT/UPDATE/DELETE. Shows the error and returns False if it
    ' fails (inside a transaction the error is thrown instead).
    Public Function SetQuery(Query As String, ParamArray params() As SQLiteParameter) As Boolean
        Try
            cmd = NewCommand(Query, params)
            cmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception When tx Is Nothing
            ShowError(ex)
            Return False
        End Try
    End Function

    ' Same as SetQuery but throws instead of showing a message, and returns the
    ' number of rows affected. Use it inside BeginTransaction ... CommitTransaction.
    Public Function Execute(Query As String, ParamArray params() As SQLiteParameter) As Integer
        cmd = NewCommand(Query, params)
        Return cmd.ExecuteNonQuery()
    End Function

    ' Returns the first column of the first row (Nothing when there is no value).
    ' Inside a transaction errors are thrown so the caller can roll back;
    ' otherwise the error is shown and Nothing is returned.
    Public Function GetValue(Query As String, ParamArray params() As SQLiteParameter) As Object
        Try
            cmd = NewCommand(Query, params)
            Dim value As Object = cmd.ExecuteScalar()
            Return If(value Is DBNull.Value, Nothing, value)
        Catch ex As Exception When tx Is Nothing
            ShowError(ex)
            Return Nothing
        End Try
    End Function

    Public Function InTransaction() As Boolean
        Return tx IsNot Nothing
    End Function

    Public Function GetLastInsertedID() As Integer
        Return CInt(GetValue("SELECT last_insert_rowid()"))
    End Function

    Public Sub BeginTransaction()
        tx = conn.BeginTransaction()
    End Sub

    Public Sub CommitTransaction()
        If tx Is Nothing Then Return
        tx.Commit()
        tx = Nothing
    End Sub

    Public Sub RollbackTransaction()
        If tx Is Nothing Then Return
        Try
            tx.Rollback()
        Catch
        End Try
        tx = Nothing
    End Sub

    Private Sub ShowError(ex As Exception)
        MsgBox("Database error: " & ex.Message, MsgBoxStyle.Critical, "Database Error")
    End Sub

End Module
