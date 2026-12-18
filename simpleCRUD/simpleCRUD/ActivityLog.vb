Imports System.Data.Common

' The audit trail.
'
' Every save and delete that goes through RecordsLogic writes one line here,
' inside that operation's transaction: if the save rolls back, so does its
' line. Nobody signs in to this app, so a line records what happened and when,
' not who.
'
' The table is created on first use, which keeps an existing database file
' working without anyone running a script.
Module ActivityLog

    Private checked As Boolean = False
    Private exists As Boolean = False

    Public Sub LogActivity(moduleName As String, action As String, recordId As Integer)
        If Not EnsureActivityLogTable() Then Return

        Const sql As String = "INSERT INTO activitylog (module, action, recordid) VALUES (@m, @a, @r)"
        Dim args() As DbParameter = {P("@m", Truncate(moduleName, 100)),
                                            P("@a", Truncate(action, 100)),
                                            P("@r", recordId)}

        Try
            If InTransaction() Then
                Execute(sql, args)
            Else
                SetQuery(sql, args)
            End If
        Catch
            ' A trail nobody can write is not worth failing a save over.
        End Try
    End Sub

    ' Creates the table if the database predates it. The two backends spell
    ' an auto-incrementing key and a default timestamp differently, so the
    ' statement is written out for each rather than fudged into one.
    Public Function EnsureActivityLogTable() As Boolean
        If checked Then Return exists

        Try
            If ChosenDatabase() = "MySQL" Then
                SetQuery("CREATE TABLE IF NOT EXISTS activitylog (" &
                         "logid    INT UNSIGNED NOT NULL AUTO_INCREMENT, " &
                         "module   VARCHAR(100) NOT NULL, " &
                         "action   VARCHAR(100) NOT NULL, " &
                         "recordid INT NULL, " &
                         "loggedat DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP, " &
                         "PRIMARY KEY (logid), " &
                         "KEY idx_activitylog_loggedat (loggedat)" &
                         ") ENGINE=InnoDB DEFAULT CHARSET=utf8mb4")
            Else
                SetQuery("CREATE TABLE IF NOT EXISTS activitylog (" &
                         "logid    INTEGER PRIMARY KEY AUTOINCREMENT, " &
                         "module   TEXT NOT NULL, " &
                         "action   TEXT NOT NULL, " &
                         "recordid INTEGER, " &
                         "loggedat TEXT NOT NULL DEFAULT (datetime('now', 'localtime'))" &
                         ")")
                SetQuery("CREATE INDEX IF NOT EXISTS idx_activitylog_loggedat ON activitylog (loggedat)")
            End If
            exists = True
        Catch
            exists = False
        End Try

        checked = True
        Return exists
    End Function

    Private Function Truncate(value As String, length As Integer) As String
        If value Is Nothing Then Return ""
        If value.Length <= length Then Return value
        Return value.Substring(0, length)
    End Function

End Module
