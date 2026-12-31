' PlotKeeper - Copyright (c) 2026 Brett Bensley and Mark Bensley.
' See TERMS.txt: provided "as is", no warranty.
Option Strict On
Option Explicit On

Imports System.Data.Common
Imports System.Data.SQLite

Namespace PlotKeeper

    ' The one place the shipped app names its SQLite provider.
    ' Db.vb works against System.Data.Common; the headless tests
    ' inject Microsoft.Data.Sqlite connections instead. Same SQL,
    ' same schema, same .db file as the Gambas3 Linux version.
    Public Module Provider

        Public Function CreateConnection(path As String) As DbConnection
            Dim b As New SQLiteConnectionStringBuilder With {
                .DataSource = path,
                .Version = 3,
                .ForeignKeys = True}
            Return New SQLiteConnection(b.ConnectionString)
        End Function

    End Module

End Namespace
