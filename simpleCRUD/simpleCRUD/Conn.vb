Imports System.Configuration
Imports System.Data.Common
Imports System.IO

' The app runs on either database, chosen in App.config:
'
'     <add key="Database" value="SQLite"/>     the default, nothing to install
'     <add key="Database" value="MySQL"/>      a MySQL or MariaDB server
'
' Everything below the Connect routine is written against the shared
' System.Data.Common types (DbConnection, DbCommand, DbParameter), so the
' forms' queries run unchanged on both. Only three things actually differ
' between them, and each is handled in one place here:
'
'   * which driver creates the objects         -> Factory()
'   * how a brand new database gets its tables -> CreateSchema()
'   * the name of the last-inserted-id function -> GetLastInsertedID()
'
' The queries in the forms stay plain SQL that both understand. In
' particular they do not use || to join text, which SQLite reads as "join"
' and MySQL reads as "or"; the forms build those strings themselves.

Module Conn
    Public conn As DbConnection
    Public cmd As DbCommand
    Public da As DbDataAdapter
    Public ds As New DataSet
    Private tx As DbTransaction

    Private provider As DbProviderFactory
    Private usingSqlite As Boolean

    ' Name of the appSettings key that picks the database, and the two
    ' connection strings it chooses between.
    Private Const ChoiceKey As String = "Database"
    Private Const SqliteName As String = "SQLite"
    Private Const MySqlName As String = "MySQL"

    ' Schema scripts compiled into the exe, one per dialect. They are the
    ' repository's database\*.sql, linked in as embedded resources so there is
    ' one copy of each schema to keep up to date.
    Private Const SqliteSchema As String = "simpleCRUD.Schema.sqlite.sql"
    Private Const MySqlSchema As String = "simpleCRUD.Schema.mysql.sql"

    ' Which database the config asks for. Anything unrecognised, or nothing at
    ' all, means SQLite: it is the one that needs no setup.
    Public Function ChosenDatabase() As String
        Dim choice As String = ConfigurationManager.AppSettings(ChoiceKey)
        If choice IsNot Nothing AndAlso choice.Trim.Equals(MySqlName, StringComparison.OrdinalIgnoreCase) Then
            Return MySqlName
        End If
        Return SqliteName
    End Function

    Public Sub Connect()
        If tx IsNot Nothing Then Return
        Try
            If conn IsNot Nothing AndAlso conn.State <> ConnectionState.Closed Then conn.Close()

            Dim choice As String = ChosenDatabase()
            usingSqlite = (choice = SqliteName)

            Dim setting As ConnectionStringSettings = ConfigurationManager.ConnectionStrings(choice)
            If setting Is Nothing OrElse String.IsNullOrWhiteSpace(setting.ConnectionString) Then
                MsgBox("The """ & choice & """ connection string is missing from the .config file.",
                       MsgBoxStyle.Critical, "Database Error")
                Return
            End If

            provider = Factory(usingSqlite)
            conn = provider.CreateConnection()

            ' |DataDirectory| in a SQLite connection string means "the folder
            ' the program is running from". Set it here so the first-run check
            ' below and the driver agree on which file is meant.
            AppDomain.CurrentDomain.SetData("DataDirectory", AppDomain.CurrentDomain.BaseDirectory)
            conn.ConnectionString = setting.ConnectionString

            ' With SQLite a missing file is a new database. With MySQL the
            ' server is already there and the question is whether this app's
            ' tables have been created in it yet, which can only be asked once
            ' the connection is open.
            Dim isNew As Boolean = False
            If usingSqlite Then
                Dim path As String = DatabasePath(setting.ConnectionString)
                isNew = (path <> "" AndAlso Not File.Exists(path))
            End If

            conn.Open()

            If Not usingSqlite Then isNew = Not TablesExist()
            If isNew Then CreateSchema()

        Catch ex As Exception
            MsgBox(ConnectionAdvice(ex), MsgBoxStyle.Critical, "Database Error")
        End Try
    End Sub

    ' The driver for each database. Both DLLs ship in the repository's lib
    ' folder, so neither has to be installed or registered on the machine.
    Private Function Factory(sqlite As Boolean) As DbProviderFactory
        If sqlite Then Return System.Data.SQLite.SQLiteFactory.Instance
        Return MySql.Data.MySqlClient.MySqlClientFactory.Instance
    End Function

    ' Full path of the SQLite file named by the connection string, or "" when
    ' it does not name a plain file (an in-memory database, for instance).
    Private Function DatabasePath(connectionString As String) As String
        Dim builder As New System.Data.SQLite.SQLiteConnectionStringBuilder(connectionString)
        Dim source As String = builder.DataSource
        If String.IsNullOrWhiteSpace(source) OrElse source.Equals(":memory:", StringComparison.OrdinalIgnoreCase) Then Return ""

        source = source.Replace("|DataDirectory|", AppDomain.CurrentDomain.BaseDirectory)
        Return Path.GetFullPath(source)
    End Function

    ' True when this app's tables are already in the open database.
    Private Function TablesExist() As Boolean
        Try
            Using probe As DbCommand = conn.CreateCommand()
                probe.CommandText = "SELECT COUNT(*) FROM departments"
                probe.ExecuteScalar()
            End Using
            Return True
        Catch
            Return False
        End Try
    End Function

    ' Builds the tables in a database that does not have them yet.
    '
    ' With SQLite anything that fails here leaves a half-built file behind, so
    ' the file is deleted and the error raised: a later run then starts clean
    ' rather than failing differently on every form. A MySQL database is the
    ' user's own and may hold other things, so it is never dropped; the error
    ' is raised and the script says what went wrong.
    Private Sub CreateSchema()
        Dim script As String = ReadResource(If(usingSqlite, SqliteSchema, MySqlSchema))
        If script = "" Then Throw New InvalidOperationException("The schema script is missing from the program.")

        Try
            RunScript(script)
        Catch
            If usingSqlite Then
                Dim path As String = DatabasePath(conn.ConnectionString)
                conn.Close()
                Try
                    If path <> "" AndAlso File.Exists(path) Then File.Delete(path)
                Catch
                End Try
            End If
            Throw
        End Try
    End Sub

    ' Runs a multi-statement script. SQLite takes the whole thing in one
    ' command; MySQL's driver will not, so the script is split on the
    ' semicolons that end a line and the statements are run in turn.
    Private Sub RunScript(script As String)
        If usingSqlite Then
            Using create As DbCommand = conn.CreateCommand()
                create.CommandText = script
                create.ExecuteNonQuery()
            End Using
            Return
        End If

        For Each statement As String In SplitStatements(script)
            Using create As DbCommand = conn.CreateCommand()
                create.CommandText = statement
                create.ExecuteNonQuery()
            End Using
        Next
    End Sub

    ' Splits a script into statements, ignoring comment lines and the
    ' semicolons inside quoted text.
    Private Function SplitStatements(script As String) As List(Of String)
        Dim statements As New List(Of String)
        Dim current As New System.Text.StringBuilder()
        Dim inQuote As Boolean = False

        For Each line As String In script.Replace(vbCrLf, vbLf).Split(CChar(vbLf))
            Dim trimmed As String = line.Trim()
            If Not inQuote AndAlso (trimmed = "" OrElse trimmed.StartsWith("--")) Then Continue For

            For Each c As Char In line
                If c = "'"c Then inQuote = Not inQuote

                If c = ";"c AndAlso Not inQuote Then
                    Dim statement As String = current.ToString().Trim()
                    If statement <> "" Then statements.Add(statement)
                    current.Clear()
                Else
                    current.Append(c)
                End If
            Next
            current.Append(" "c)
        Next

        Dim last As String = current.ToString().Trim()
        If last <> "" Then statements.Add(last)
        Return statements
    End Function

    Private Function ReadResource(name As String) As String
        Using stream As Stream = Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            If stream Is Nothing Then Return ""
            Using reader As New StreamReader(stream)
                Return reader.ReadToEnd()
            End Using
        End Using
    End Function

    ' Turns a connection failure into something the user can act on.
    Private Function ConnectionAdvice(ex As Exception) As String
        If ChosenDatabase() = MySqlName Then
            Return "Could not open the MySQL database: " & ex.Message & vbCrLf & vbCrLf &
                   "Check that the server is running and that the ""MySQL"" connection string in the .config file matches it." & vbCrLf &
                   "To use the built-in database instead, set the ""Database"" setting there to SQLite."
        End If

        Return "Could not open the database: " & ex.Message & vbCrLf & vbCrLf &
               "The app keeps its data in dbstudent.db next to the program, so it needs a folder it is allowed to write to."
    End Function

    ' Query parameter, e.g. P("@id", id). Anything typed by the user must be
    ' passed this way instead of being pasted into the SQL text.
    Public Function P(name As String, value As Object) As DbParameter
        Dim parameter As DbParameter = provider.CreateParameter()
        parameter.ParameterName = name
        parameter.Value = If(value, DBNull.Value)
        Return parameter
    End Function

    Private Function NewCommand(query As String, params() As DbParameter) As DbCommand
        Dim c As DbCommand = conn.CreateCommand()
        c.CommandText = query
        c.Transaction = tx
        If params IsNot Nothing AndAlso params.Length > 0 Then
            For Each parameter As DbParameter In params
                c.Parameters.Add(parameter)
            Next
        End If
        Return c
    End Function

    ' Runs a SELECT and loads the result into ds.Tables(Table). Inside a
    ' transaction errors are thrown (so the caller rolls back); otherwise the
    ' error is shown and an empty table is left in place.
    Public Sub GetQuery(Query As String, Table As String, ParamArray params() As DbParameter)
        Try
            cmd = NewCommand(Query, params)
            da = provider.CreateDataAdapter()
            da.SelectCommand = cmd
            If ds.Tables.Contains(Table) Then ds.Tables.Remove(Table)
            da.Fill(ds, Table)
        Catch ex As Exception When tx Is Nothing
            If Not ds.Tables.Contains(Table) Then ds.Tables.Add(Table)
            ShowError(ex)
        End Try
    End Sub

    ' Runs an INSERT/UPDATE/DELETE. Shows the error and returns False if it
    ' fails (inside a transaction the error is thrown instead).
    Public Function SetQuery(Query As String, ParamArray params() As DbParameter) As Boolean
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
    Public Function Execute(Query As String, ParamArray params() As DbParameter) As Integer
        cmd = NewCommand(Query, params)
        Return cmd.ExecuteNonQuery()
    End Function

    ' Returns the first column of the first row (Nothing when there is no value).
    ' Inside a transaction errors are thrown so the caller can roll back;
    ' otherwise the error is shown and Nothing is returned.
    Public Function GetValue(Query As String, ParamArray params() As DbParameter) As Object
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

    ' The one function name the two databases spell differently.
    Public Function GetLastInsertedID() As Integer
        Dim query As String = If(usingSqlite, "SELECT last_insert_rowid()", "SELECT LAST_INSERT_ID()")
        Return CInt(GetValue(query))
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
