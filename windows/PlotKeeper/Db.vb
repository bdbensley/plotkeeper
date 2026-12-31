' PlotKeeper - Small Cemetery Records
' Copyright (c) 2026 Brett Bensley and Mark Bensley.
' See TERMS.txt: provided "as is", no warranty.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data.Common
Imports System.Globalization
Imports System.IO

Namespace PlotKeeper

    ' SQLite data layer, GUI-free, written against System.Data.Common
    ' so the same source runs in the shipped app (System.Data.SQLite,
    ' net48) and the headless tests (Microsoft.Data.Sqlite, net8).
    '
    ' Shared schema, EXACT, identical in the Gambas3 Linux version -
    ' one .db file works in both programs:
    '   cemeteries(id, name, town, state, notes)
    '   sections(id, cemetery_id, name, notes)
    '   lots(id, section_id, lot_no, owner_name, deed_no, deed_date,
    '        price_paid, notes)
    '   graves(id, lot_id, grave_no, row_no, col_no, status,
    '          marker_type, marker_condition, photo_path, notes)
    '   occupants(id, grave_id, first_name, middle_name, last_name,
    '             maiden_name, birth_date, death_date, burial_date,
    '             veteran, branch, notes)
    '   deeds(id, lot_id, owner_name, deed_no, deed_date,
    '         price_paid, notes)
    '   meta(key, value)
    ' Dates ISO text, partial yyyy / yyyy-mm allowed.
    ' Status: Occupied / Reserved / Available / Unknown.
    ' Deletes cascade by hand (children first) so no orphan rows
    ' survive even if foreign_keys pragma differs by provider.
    Public Class Db

        Private ReadOnly _factory As Func(Of String, DbConnection)
        Public Property DbPath As String

        Public Sub New(path As String,
                       factory As Func(Of String, DbConnection))
            DbPath = path
            _factory = factory
            CreateSchema()
        End Sub

        ' ---- low level ---------------------------------------------
        Public Function OpenConn() As DbConnection
            Dim dir = Path.GetDirectoryName(Path.GetFullPath(DbPath))
            If dir <> "" AndAlso Not Directory.Exists(dir) Then
                Directory.CreateDirectory(dir)
            End If
            Dim conn = _factory(DbPath)
            conn.Open()
            Using cmd = conn.CreateCommand()
                cmd.CommandText = "PRAGMA foreign_keys=ON;"
                cmd.ExecuteNonQuery()
            End Using
            Return conn
        End Function

        Private Shared Sub AddParams(cmd As DbCommand,
                params As IDictionary(Of String, Object))
            If params Is Nothing Then Return
            For Each kv In params
                Dim p = cmd.CreateParameter()
                p.ParameterName = "@" & kv.Key
                p.Value = If(kv.Value, DBNull.Value)
                cmd.Parameters.Add(p)
            Next
        End Sub

        Public Shared Function P(ParamArray pairs As Object()) _
                As Dictionary(Of String, Object)
            Dim d As New Dictionary(Of String, Object)()
            Dim i = 0
            While i + 1 < pairs.Length
                d(CStr(pairs(i))) = pairs(i + 1)
                i += 2
            End While
            Return d
        End Function

        Private Function ExecOn(conn As DbConnection, sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As Integer
            Using cmd = conn.CreateCommand()
                cmd.CommandText = sql
                AddParams(cmd, params)
                Return cmd.ExecuteNonQuery()
            End Using
        End Function

        Private Function ScalarOn(conn As DbConnection, sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As Object
            Using cmd = conn.CreateCommand()
                cmd.CommandText = sql
                AddParams(cmd, params)
                Dim v = cmd.ExecuteScalar()
                If v Is DBNull.Value Then Return Nothing
                Return v
            End Using
        End Function

        Public Function Scalar(sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As Object
            Using conn = OpenConn()
                Return ScalarOn(conn, sql, params)
            End Using
        End Function

        Private Function Query(sql As String,
                Optional params As IDictionary(Of String, Object) =
                    Nothing) As List(Of Dictionary(Of String, Object))
            Dim rows As New List(Of Dictionary(Of String, Object))()
            Using conn = OpenConn()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = sql
                    AddParams(cmd, params)
                    Using rd = cmd.ExecuteReader()
                        While rd.Read()
                            Dim d As New Dictionary(Of String, Object)(
                                StringComparer.OrdinalIgnoreCase)
                            For i = 0 To rd.FieldCount - 1
                                d(rd.GetName(i)) =
                                    If(rd.IsDBNull(i), Nothing,
                                       rd.GetValue(i))
                            Next
                            rows.Add(d)
                        End While
                    End Using
                End Using
            End Using
            Return rows
        End Function

        Private Shared Function GetStr(d As Dictionary(Of String, Object),
                key As String) As String
            Dim v As Object = Nothing
            If Not d.TryGetValue(key, v) OrElse v Is Nothing Then
                Return ""
            End If
            Return Convert.ToString(v, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function GetInt(d As Dictionary(Of String, Object),
                key As String) As Integer
            Dim v As Object = Nothing
            If Not d.TryGetValue(key, v) OrElse v Is Nothing Then
                Return 0
            End If
            Return Convert.ToInt32(v, CultureInfo.InvariantCulture)
        End Function

        Private Shared Function GetDbl(d As Dictionary(Of String, Object),
                key As String) As Double
            Dim v As Object = Nothing
            If Not d.TryGetValue(key, v) OrElse v Is Nothing Then
                Return 0
            End If
            Return Convert.ToDouble(v, CultureInfo.InvariantCulture)
        End Function

        ' ---- schema --------------------------------------------------
        Private Sub CreateSchema()
            Using conn = OpenConn()
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS cemeteries (" &
                    "id INTEGER PRIMARY KEY, name TEXT, town TEXT, " &
                    "state TEXT, notes TEXT)")
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS sections (" &
                    "id INTEGER PRIMARY KEY, cemetery_id INTEGER, " &
                    "name TEXT, notes TEXT)")
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS lots (" &
                    "id INTEGER PRIMARY KEY, section_id INTEGER, " &
                    "lot_no TEXT, owner_name TEXT, deed_no TEXT, " &
                    "deed_date TEXT, price_paid REAL, notes TEXT)")
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS graves (" &
                    "id INTEGER PRIMARY KEY, lot_id INTEGER, " &
                    "grave_no TEXT, row_no INTEGER, col_no INTEGER, " &
                    "status TEXT, marker_type TEXT, " &
                    "marker_condition TEXT, photo_path TEXT, " &
                    "notes TEXT)")
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS occupants (" &
                    "id INTEGER PRIMARY KEY, grave_id INTEGER, " &
                    "first_name TEXT, middle_name TEXT, " &
                    "last_name TEXT, maiden_name TEXT, " &
                    "birth_date TEXT, death_date TEXT, " &
                    "burial_date TEXT, veteran INTEGER, " &
                    "branch TEXT, notes TEXT)")
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS deeds (" &
                    "id INTEGER PRIMARY KEY, lot_id INTEGER, " &
                    "owner_name TEXT, deed_no TEXT, deed_date TEXT, " &
                    "price_paid REAL, notes TEXT)")
                ExecOn(conn, "CREATE TABLE IF NOT EXISTS meta (" &
                    "key TEXT PRIMARY KEY, value TEXT)")
                ExecOn(conn, "INSERT OR IGNORE INTO meta(key,value) " &
                    "VALUES('app','PlotKeeper')")
                ExecOn(conn, "INSERT OR IGNORE INTO meta(key,value) " &
                    "VALUES('schema','1')")
            End Using
        End Sub

        Public Function Count(table As String) As Integer
            Dim allowed = New String() {"cemeteries", "sections",
                "lots", "graves", "occupants", "deeds"}
            If Array.IndexOf(allowed, table) < 0 Then Return 0
            Return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM " & table))
        End Function

        Public Function CountsSummary() As String
            Return Count("cemeteries") & " cemeteries, " &
                   Count("sections") & " sections, " &
                   Count("lots") & " lots, " &
                   Count("graves") & " graves, " &
                   Count("occupants") & " occupants, " &
                   Count("deeds") & " deeds"
        End Function

        ' ---- cemeteries / sections ----------------------------------
        Public Function ListCemeteries() As List(Of Cemetery)
            Dim out As New List(Of Cemetery)()
            For Each d In Query("SELECT * FROM cemeteries " &
                                "ORDER BY name COLLATE NOCASE, id")
                out.Add(New Cemetery With {.Id = GetInt(d, "id"),
                    .Name = GetStr(d, "name"), .Town = GetStr(d, "town"),
                    .State = GetStr(d, "state"), .Notes = GetStr(d, "notes")})
            Next
            Return out
        End Function

        Public Function SaveCemetery(c As Cemetery) As Integer
            Using conn = OpenConn()
                If c.Id = 0 Then
                    ExecOn(conn, "INSERT INTO cemeteries" &
                        "(name,town,state,notes) VALUES" &
                        "(@name,@town,@state,@notes)",
                        P("name", c.Name.Trim(), "town", c.Town.Trim(),
                          "state", c.State.Trim(),
                          "notes", c.Notes.Trim()))
                    c.Id = Convert.ToInt32(
                        ScalarOn(conn, "SELECT last_insert_rowid()"))
                Else
                    ExecOn(conn, "UPDATE cemeteries SET name=@name," &
                        "town=@town,state=@state,notes=@notes " &
                        "WHERE id=@id",
                        P("name", c.Name.Trim(), "town", c.Town.Trim(),
                          "state", c.State.Trim(),
                          "notes", c.Notes.Trim(), "id", c.Id))
                End If
            End Using
            Return c.Id
        End Function

        Public Sub DeleteCemetery(id As Integer)
            Using conn = OpenConn()
                ExecOn(conn, "DELETE FROM occupants WHERE grave_id IN " &
                    "(SELECT g.id FROM graves g JOIN lots l " &
                    "ON g.lot_id=l.id JOIN sections s " &
                    "ON l.section_id=s.id WHERE s.cemetery_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM graves WHERE lot_id IN " &
                    "(SELECT l.id FROM lots l JOIN sections s " &
                    "ON l.section_id=s.id WHERE s.cemetery_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM deeds WHERE lot_id IN " &
                    "(SELECT l.id FROM lots l JOIN sections s " &
                    "ON l.section_id=s.id WHERE s.cemetery_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM lots WHERE section_id IN " &
                    "(SELECT id FROM sections WHERE cemetery_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM sections " &
                    "WHERE cemetery_id=@id", P("id", id))
                ExecOn(conn, "DELETE FROM cemeteries WHERE id=@id",
                       P("id", id))
            End Using
        End Sub

        Public Function ListSections(
                Optional cemeteryId As Integer = 0) As List(Of SectionRec)
            Dim out As New List(Of SectionRec)()
            Dim sql = "SELECT s.*, c.name AS cemetery_name " &
                "FROM sections s LEFT JOIN cemeteries c " &
                "ON s.cemetery_id=c.id "
            Dim params As Dictionary(Of String, Object) = Nothing
            If cemeteryId > 0 Then
                sql &= "WHERE s.cemetery_id=@cid "
                params = P("cid", cemeteryId)
            End If
            sql &= "ORDER BY c.name COLLATE NOCASE, " &
                   "s.name COLLATE NOCASE, s.id"
            For Each d In Query(sql, params)
                out.Add(New SectionRec With {.Id = GetInt(d, "id"),
                    .CemeteryId = GetInt(d, "cemetery_id"),
                    .Name = GetStr(d, "name"), .Notes = GetStr(d, "notes"),
                    .CemeteryName = GetStr(d, "cemetery_name")})
            Next
            Return out
        End Function

        Public Function SaveSection(s As SectionRec) As Integer
            Using conn = OpenConn()
                If s.Id = 0 Then
                    ExecOn(conn, "INSERT INTO sections" &
                        "(cemetery_id,name,notes) VALUES(@cid,@name,@notes)",
                        P("cid", s.CemeteryId, "name", s.Name.Trim(),
                          "notes", s.Notes.Trim()))
                    s.Id = Convert.ToInt32(
                        ScalarOn(conn, "SELECT last_insert_rowid()"))
                Else
                    ExecOn(conn, "UPDATE sections SET cemetery_id=@cid," &
                        "name=@name,notes=@notes WHERE id=@id",
                        P("cid", s.CemeteryId, "name", s.Name.Trim(),
                          "notes", s.Notes.Trim(), "id", s.Id))
                End If
            End Using
            Return s.Id
        End Function

        Public Sub DeleteSection(id As Integer)
            Using conn = OpenConn()
                ExecOn(conn, "DELETE FROM occupants WHERE grave_id IN " &
                    "(SELECT g.id FROM graves g JOIN lots l " &
                    "ON g.lot_id=l.id WHERE l.section_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM graves WHERE lot_id IN " &
                    "(SELECT id FROM lots WHERE section_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM deeds WHERE lot_id IN " &
                    "(SELECT id FROM lots WHERE section_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM lots WHERE section_id=@id",
                       P("id", id))
                ExecOn(conn, "DELETE FROM sections WHERE id=@id",
                       P("id", id))
            End Using
        End Sub

        ' ---- lots / deeds -------------------------------------------
        Public Function ListLots(
                Optional sectionId As Integer = 0) As List(Of Lot)
            Dim out As New List(Of Lot)()
            Dim sql = "SELECT l.*, s.name AS section_name, " &
                "c.name AS cemetery_name FROM lots l " &
                "LEFT JOIN sections s ON l.section_id=s.id " &
                "LEFT JOIN cemeteries c ON s.cemetery_id=c.id "
            Dim params As Dictionary(Of String, Object) = Nothing
            If sectionId > 0 Then
                sql &= "WHERE l.section_id=@sid "
                params = P("sid", sectionId)
            End If
            sql &= "ORDER BY c.name COLLATE NOCASE, " &
                   "s.name COLLATE NOCASE, l.lot_no COLLATE NOCASE, l.id"
            For Each d In Query(sql, params)
                out.Add(New Lot With {.Id = GetInt(d, "id"),
                    .SectionId = GetInt(d, "section_id"),
                    .LotNo = GetStr(d, "lot_no"),
                    .OwnerName = GetStr(d, "owner_name"),
                    .DeedNo = GetStr(d, "deed_no"),
                    .DeedDate = GetStr(d, "deed_date"),
                    .PricePaid = GetDbl(d, "price_paid"),
                    .Notes = GetStr(d, "notes"),
                    .SectionName = GetStr(d, "section_name"),
                    .CemeteryName = GetStr(d, "cemetery_name")})
            Next
            Return out
        End Function

        Public Function SaveLot(l As Lot) As Integer
            Using conn = OpenConn()
                Dim params = P("sid", l.SectionId,
                    "lot_no", l.LotNo.Trim(),
                    "owner", l.OwnerName.Trim(),
                    "deed_no", l.DeedNo.Trim(),
                    "deed_date", l.DeedDate.Trim(),
                    "price", l.PricePaid, "notes", l.Notes.Trim(),
                    "id", l.Id)
                If l.Id = 0 Then
                    ExecOn(conn, "INSERT INTO lots(section_id,lot_no," &
                        "owner_name,deed_no,deed_date,price_paid,notes) " &
                        "VALUES(@sid,@lot_no,@owner,@deed_no,@deed_date," &
                        "@price,@notes)", params)
                    l.Id = Convert.ToInt32(
                        ScalarOn(conn, "SELECT last_insert_rowid()"))
                Else
                    ExecOn(conn, "UPDATE lots SET section_id=@sid," &
                        "lot_no=@lot_no,owner_name=@owner," &
                        "deed_no=@deed_no,deed_date=@deed_date," &
                        "price_paid=@price,notes=@notes WHERE id=@id",
                        params)
                End If
            End Using
            Return l.Id
        End Function

        Public Sub DeleteLot(id As Integer)
            Using conn = OpenConn()
                ExecOn(conn, "DELETE FROM occupants WHERE grave_id IN " &
                    "(SELECT id FROM graves WHERE lot_id=@id)",
                    P("id", id))
                ExecOn(conn, "DELETE FROM graves WHERE lot_id=@id",
                       P("id", id))
                ExecOn(conn, "DELETE FROM deeds WHERE lot_id=@id",
                       P("id", id))
                ExecOn(conn, "DELETE FROM lots WHERE id=@id", P("id", id))
            End Using
        End Sub

        Public Function ListDeeds(
                Optional lotId As Integer = 0) As List(Of Deed)
            Dim out As New List(Of Deed)()
            Dim sql = "SELECT d.*, l.lot_no AS lot_no FROM deeds d " &
                "LEFT JOIN lots l ON d.lot_id=l.id "
            Dim params As Dictionary(Of String, Object) = Nothing
            If lotId > 0 Then
                sql &= "WHERE d.lot_id=@lid "
                params = P("lid", lotId)
            End If
            sql &= "ORDER BY d.deed_date, d.id"
            For Each d In Query(sql, params)
                out.Add(New Deed With {.Id = GetInt(d, "id"),
                    .LotId = GetInt(d, "lot_id"),
                    .OwnerName = GetStr(d, "owner_name"),
                    .DeedNo = GetStr(d, "deed_no"),
                    .DeedDate = GetStr(d, "deed_date"),
                    .PricePaid = GetDbl(d, "price_paid"),
                    .Notes = GetStr(d, "notes"), .LotNo = GetStr(d, "lot_no")})
            Next
            Return out
        End Function

        Public Function SaveDeed(d As Deed) As Integer
            Using conn = OpenConn()
                Dim params = P("lid", d.LotId,
                    "owner", d.OwnerName.Trim(),
                    "deed_no", d.DeedNo.Trim(),
                    "deed_date", d.DeedDate.Trim(),
                    "price", d.PricePaid, "notes", d.Notes.Trim(),
                    "id", d.Id)
                If d.Id = 0 Then
                    ExecOn(conn, "INSERT INTO deeds(lot_id,owner_name," &
                        "deed_no,deed_date,price_paid,notes) VALUES" &
                        "(@lid,@owner,@deed_no,@deed_date,@price,@notes)",
                        params)
                    d.Id = Convert.ToInt32(
                        ScalarOn(conn, "SELECT last_insert_rowid()"))
                Else
                    ExecOn(conn, "UPDATE deeds SET lot_id=@lid," &
                        "owner_name=@owner,deed_no=@deed_no," &
                        "deed_date=@deed_date,price_paid=@price," &
                        "notes=@notes WHERE id=@id", params)
                End If
            End Using
            Return d.Id
        End Function

        Public Sub DeleteDeed(id As Integer)
            Using conn = OpenConn()
                ExecOn(conn, "DELETE FROM deeds WHERE id=@id", P("id", id))
            End Using
        End Sub

        ' ---- graves / occupants --------------------------------------
        Public Function ListGraves(
                Optional lotId As Integer = 0,
                Optional sectionId As Integer = 0) As List(Of Grave)
            Dim out As New List(Of Grave)()
            Dim sql = "SELECT g.*, l.lot_no AS lot_no, " &
                "s.name AS section_name, c.name AS cemetery_name " &
                "FROM graves g LEFT JOIN lots l ON g.lot_id=l.id " &
                "LEFT JOIN sections s ON l.section_id=s.id " &
                "LEFT JOIN cemeteries c ON s.cemetery_id=c.id "
            Dim params As Dictionary(Of String, Object) = Nothing
            If lotId > 0 Then
                sql &= "WHERE g.lot_id=@lid "
                params = P("lid", lotId)
            ElseIf sectionId > 0 Then
                sql &= "WHERE l.section_id=@sid "
                params = P("sid", sectionId)
            End If
            sql &= "ORDER BY c.name COLLATE NOCASE, " &
                   "s.name COLLATE NOCASE, l.lot_no COLLATE NOCASE, " &
                   "g.row_no, g.col_no, g.grave_no COLLATE NOCASE, g.id"
            For Each d In Query(sql, params)
                out.Add(New Grave With {.Id = GetInt(d, "id"),
                    .LotId = GetInt(d, "lot_id"),
                    .GraveNo = GetStr(d, "grave_no"),
                    .RowNo = GetInt(d, "row_no"), .ColNo = GetInt(d, "col_no"),
                    .Status = Logic.NormalizeStatus(GetStr(d, "status")),
                    .MarkerType = GetStr(d, "marker_type"),
                    .MarkerCondition = GetStr(d, "marker_condition"),
                    .PhotoPath = GetStr(d, "photo_path"),
                    .Notes = GetStr(d, "notes"), .LotNo = GetStr(d, "lot_no"),
                    .SectionName = GetStr(d, "section_name"),
                    .CemeteryName = GetStr(d, "cemetery_name")})
            Next
            Return out
        End Function

        Public Function SaveGrave(g As Grave) As Integer
            Using conn = OpenConn()
                Dim params = P("lid", g.LotId,
                    "grave_no", g.GraveNo.Trim(), "row_no", g.RowNo,
                    "col_no", g.ColNo,
                    "status", Logic.NormalizeStatus(g.Status),
                    "mtype", g.MarkerType.Trim(),
                    "mcond", g.MarkerCondition.Trim(),
                    "photo", g.PhotoPath.Trim(),
                    "notes", g.Notes.Trim(), "id", g.Id)
                If g.Id = 0 Then
                    ExecOn(conn, "INSERT INTO graves(lot_id,grave_no," &
                        "row_no,col_no,status,marker_type," &
                        "marker_condition,photo_path,notes) VALUES" &
                        "(@lid,@grave_no,@row_no,@col_no,@status,@mtype," &
                        "@mcond,@photo,@notes)", params)
                    g.Id = Convert.ToInt32(
                        ScalarOn(conn, "SELECT last_insert_rowid()"))
                Else
                    ExecOn(conn, "UPDATE graves SET lot_id=@lid," &
                        "grave_no=@grave_no,row_no=@row_no," &
                        "col_no=@col_no,status=@status," &
                        "marker_type=@mtype,marker_condition=@mcond," &
                        "photo_path=@photo,notes=@notes WHERE id=@id",
                        params)
                End If
            End Using
            Return g.Id
        End Function

        Public Sub DeleteGrave(id As Integer)
            Using conn = OpenConn()
                ExecOn(conn, "DELETE FROM occupants " &
                    "WHERE grave_id=@id", P("id", id))
                ExecOn(conn, "DELETE FROM graves WHERE id=@id",
                       P("id", id))
            End Using
        End Sub

        Public Function ListOccupants(
                Optional graveId As Integer = 0) As List(Of Occupant)
            Dim out As New List(Of Occupant)()
            Dim sql = "SELECT o.*, g.grave_no AS grave_no, " &
                "l.lot_no AS lot_no, s.name AS section_name, " &
                "c.name AS cemetery_name FROM occupants o " &
                "LEFT JOIN graves g ON o.grave_id=g.id " &
                "LEFT JOIN lots l ON g.lot_id=l.id " &
                "LEFT JOIN sections s ON l.section_id=s.id " &
                "LEFT JOIN cemeteries c ON s.cemetery_id=c.id "
            Dim params As Dictionary(Of String, Object) = Nothing
            If graveId > 0 Then
                sql &= "WHERE o.grave_id=@gid "
                params = P("gid", graveId)
            End If
            sql &= "ORDER BY o.last_name COLLATE NOCASE, " &
                   "o.first_name COLLATE NOCASE, o.id"
            For Each d In Query(sql, params)
                out.Add(New Occupant With {.Id = GetInt(d, "id"),
                    .GraveId = GetInt(d, "grave_id"),
                    .FirstName = GetStr(d, "first_name"),
                    .MiddleName = GetStr(d, "middle_name"),
                    .LastName = GetStr(d, "last_name"),
                    .MaidenName = GetStr(d, "maiden_name"),
                    .BirthDate = GetStr(d, "birth_date"),
                    .DeathDate = GetStr(d, "death_date"),
                    .BurialDate = GetStr(d, "burial_date"),
                    .Veteran = GetInt(d, "veteran") <> 0,
                    .Branch = GetStr(d, "branch"), .Notes = GetStr(d, "notes"),
                    .GraveNo = GetStr(d, "grave_no"),
                    .LotNo = GetStr(d, "lot_no"),
                    .SectionName = GetStr(d, "section_name"),
                    .CemeteryName = GetStr(d, "cemetery_name")})
            Next
            Return out
        End Function

        Public Function SaveOccupant(o As Occupant) As Integer
            Using conn = OpenConn()
                Dim params = P("gid", o.GraveId,
                    "first", o.FirstName.Trim(),
                    "middle", o.MiddleName.Trim(),
                    "last", o.LastName.Trim(),
                    "maiden", o.MaidenName.Trim(),
                    "birth", o.BirthDate.Trim(),
                    "death", o.DeathDate.Trim(),
                    "burial", o.BurialDate.Trim(),
                    "vet", If(o.Veteran, 1, 0),
                    "branch", o.Branch.Trim(),
                    "notes", o.Notes.Trim(), "id", o.Id)
                If o.Id = 0 Then
                    ExecOn(conn, "INSERT INTO occupants(grave_id," &
                        "first_name,middle_name,last_name,maiden_name," &
                        "birth_date,death_date,burial_date,veteran," &
                        "branch,notes) VALUES(@gid,@first,@middle,@last," &
                        "@maiden,@birth,@death,@burial,@vet,@branch," &
                        "@notes)", params)
                    o.Id = Convert.ToInt32(
                        ScalarOn(conn, "SELECT last_insert_rowid()"))
                Else
                    ExecOn(conn, "UPDATE occupants SET grave_id=@gid," &
                        "first_name=@first,middle_name=@middle," &
                        "last_name=@last,maiden_name=@maiden," &
                        "birth_date=@birth,death_date=@death," &
                        "burial_date=@burial,veteran=@vet," &
                        "branch=@branch,notes=@notes WHERE id=@id",
                        params)
                End If
            End Using
            Return o.Id
        End Function

        Public Sub DeleteOccupant(id As Integer)
            Using conn = OpenConn()
                ExecOn(conn, "DELETE FROM occupants WHERE id=@id",
                       P("id", id))
            End Using
        End Sub

        ' ---- flat rows (CSV / search / reports) ----------------------
        ' One row per occupant, plus one row per grave with no
        ' occupant, so available/reserved graves export too.
        Public Function FlatRows() As List(Of FlatRow)
            Dim sql =
                "SELECT c.name AS cemetery, c.town, c.state, " &
                "s.name AS section, l.lot_no, l.owner_name, " &
                "l.deed_no, l.deed_date, l.price_paid, g.grave_no, " &
                "g.row_no, g.col_no, g.status, g.marker_type, " &
                "g.marker_condition, g.photo_path, o.first_name, " &
                "o.middle_name, o.last_name, o.maiden_name, " &
                "o.birth_date, o.death_date, o.burial_date, " &
                "o.veteran, o.branch, " &
                "COALESCE(o.notes, g.notes, '') AS notes " &
                "FROM graves g " &
                "LEFT JOIN lots l ON g.lot_id=l.id " &
                "LEFT JOIN sections s ON l.section_id=s.id " &
                "LEFT JOIN cemeteries c ON s.cemetery_id=c.id " &
                "LEFT JOIN occupants o ON o.grave_id=g.id " &
                "ORDER BY c.name COLLATE NOCASE, " &
                "s.name COLLATE NOCASE, l.lot_no COLLATE NOCASE, " &
                "g.row_no, g.col_no, g.grave_no COLLATE NOCASE, " &
                "o.last_name COLLATE NOCASE, o.id"
            Dim out As New List(Of FlatRow)()
            For Each d In Query(sql)
                out.Add(New FlatRow With {
                    .Cemetery = GetStr(d, "cemetery"), .Town = GetStr(d, "town"),
                    .State = GetStr(d, "state"), .Section = GetStr(d, "section"),
                    .LotNo = GetStr(d, "lot_no"),
                    .OwnerName = GetStr(d, "owner_name"),
                    .DeedNo = GetStr(d, "deed_no"),
                    .DeedDate = GetStr(d, "deed_date"),
                    .PricePaid = Logic.MoneyText(GetDbl(d, "price_paid")),
                    .GraveNo = GetStr(d, "grave_no"),
                    .RowNo = If(GetInt(d, "row_no") = 0, "",
                                GetInt(d, "row_no").ToString()),
                    .ColNo = If(GetInt(d, "col_no") = 0, "",
                                GetInt(d, "col_no").ToString()),
                    .Status = Logic.NormalizeStatus(GetStr(d, "status")),
                    .MarkerType = GetStr(d, "marker_type"),
                    .MarkerCondition = GetStr(d, "marker_condition"),
                    .PhotoPath = GetStr(d, "photo_path"),
                    .FirstName = GetStr(d, "first_name"),
                    .MiddleName = GetStr(d, "middle_name"),
                    .LastName = GetStr(d, "last_name"),
                    .MaidenName = GetStr(d, "maiden_name"),
                    .BirthDate = GetStr(d, "birth_date"),
                    .DeathDate = GetStr(d, "death_date"),
                    .BurialDate = GetStr(d, "burial_date"),
                    .Veteran = If(GetInt(d, "veteran") <> 0, "1", "0"),
                    .Branch = GetStr(d, "branch"), .Notes = GetStr(d, "notes")})
            Next
            Return out
        End Function

        ' Import flat rows, creating cemeteries/sections/lots/graves
        ' by name as needed and reusing ones already present.
        ' Returns a friendly summary; never throws for bad dates -
        ' those rows are counted and named in the summary.
        Public Function ImportFlat(rows As List(Of FlatRow)) As String
            Dim gravesAdded = 0, occAdded = 0, badDates = 0
            For Each r In rows
                Dim cemName = If(r.Cemetery.Trim() = "",
                                 "Imported Cemetery", r.Cemetery.Trim())
                Dim cemId = FindOrCreateCemetery(cemName, r.Town, r.State)
                Dim secName = If(r.Section.Trim() = "",
                                 "Main", r.Section.Trim())
                Dim secId = FindOrCreateSection(cemId, secName)
                Dim lotNo = If(r.LotNo.Trim() = "", "1", r.LotNo.Trim())
                Dim price As Double = 0
                Logic.ParseMoney(r.PricePaid, price)
                Dim lotId = FindOrCreateLot(secId, lotNo, r.OwnerName,
                    r.DeedNo, r.DeedDate, price)
                Dim graveNo = If(r.GraveNo.Trim() = "", "1",
                                 r.GraveNo.Trim())
                Dim rowNo As Integer, colNo As Integer
                Integer.TryParse(r.RowNo.Trim(), rowNo)
                Integer.TryParse(r.ColNo.Trim(), colNo)
                Dim status = If(r.Status.Trim() <> "",
                    Logic.NormalizeStatus(r.Status),
                    If(r.FirstName.Trim() <> "" OrElse
                       r.LastName.Trim() <> "",
                       "Occupied", "Unknown"))
                Dim graveId = FindOrCreateGrave(lotId, graveNo, rowNo,
                    colNo, status, r.MarkerType, r.MarkerCondition,
                    r.PhotoPath)
                gravesAdded += 1
                If r.FirstName.Trim() <> "" OrElse
                   r.LastName.Trim() <> "" Then
                    For Each dt In {r.BirthDate, r.DeathDate,
                                    r.BurialDate}
                        If Logic.ValidatePartialDate(dt, "Date") <> "" Then
                            badDates += 1
                        End If
                    Next
                    SaveOccupant(New Occupant With {
                        .GraveId = graveId,
                        .FirstName = r.FirstName,
                        .MiddleName = r.MiddleName,
                        .LastName = r.LastName,
                        .MaidenName = r.MaidenName,
                        .BirthDate = r.BirthDate.Trim(),
                        .DeathDate = r.DeathDate.Trim(),
                        .BurialDate = r.BurialDate.Trim(),
                        .Veteran = Logic.ParseYesNo(r.Veteran),
                        .Branch = r.Branch, .Notes = r.Notes})
                    occAdded += 1
                End If
            Next
            Dim msg = "Imported " & rows.Count & " row(s): " &
                occAdded & " occupant(s) recorded across " &
                gravesAdded & " grave row(s). Existing cemeteries, " &
                "sections, lots and graves with matching names/" &
                "numbers were reused."
            If badDates > 0 Then
                msg &= " Note: " & badDates & " date(s) were not in " &
                    "yyyy / yyyy-mm / yyyy-mm-dd form; they were " &
                    "kept as typed - please check them."
            End If
            Return msg
        End Function

        Private Function FindOrCreateCemetery(name As String,
                town As String, state As String) As Integer
            For Each c In ListCemeteries()
                If Logic.SameText(c.Name, name) Then Return c.Id
            Next
            Return SaveCemetery(New Cemetery With {.Name = name,
                .Town = town.Trim(), .State = state.Trim()})
        End Function

        Private Function FindOrCreateSection(cemId As Integer,
                name As String) As Integer
            For Each s In ListSections(cemId)
                If Logic.SameText(s.Name, name) Then Return s.Id
            Next
            Return SaveSection(New SectionRec With {
                .CemeteryId = cemId, .Name = name})
        End Function

        Private Function FindOrCreateLot(secId As Integer,
                lotNo As String, owner As String, deedNo As String,
                deedDate As String, price As Double) As Integer
            For Each l In ListLots(secId)
                If Logic.SameText(l.LotNo, lotNo) Then Return l.Id
            Next
            Return SaveLot(New Lot With {.SectionId = secId,
                .LotNo = lotNo, .OwnerName = owner.Trim(),
                .DeedNo = deedNo.Trim(), .DeedDate = deedDate.Trim(),
                .PricePaid = price})
        End Function

        Private Function FindOrCreateGrave(lotId As Integer,
                graveNo As String, rowNo As Integer, colNo As Integer,
                status As String, markerType As String,
                markerCondition As String,
                photoPath As String) As Integer
            For Each g In ListGraves(lotId)
                If Logic.SameText(g.GraveNo, graveNo) Then Return g.Id
            Next
            Return SaveGrave(New Grave With {.LotId = lotId,
                .GraveNo = graveNo, .RowNo = rowNo, .ColNo = colNo,
                .Status = status, .MarkerType = markerType.Trim(),
                .MarkerCondition = markerCondition.Trim(),
                .PhotoPath = photoPath.Trim()})
        End Function

        ' ---- backup / demo -------------------------------------------
        ' Dated copy beside the database; returns the full path.
        Public Function BackupNow(
                Optional whenAt As DateTime = Nothing) As String
            If whenAt = Nothing Then whenAt = DateTime.Now
            Dim full = Path.GetFullPath(DbPath)
            Dim dest = Path.Combine(Path.GetDirectoryName(full),
                Logic.BackupFileName(Path.GetFileName(full), whenAt))
            ' Flush WAL/journal state by opening once, then copy.
            Using conn = OpenConn()
                Using cmd = conn.CreateCommand()
                    cmd.CommandText = "PRAGMA wal_checkpoint(FULL);"
                    Try
                        cmd.ExecuteNonQuery()
                    Catch
                        ' Not in WAL mode; plain copy is still fine.
                    End Try
                End Using
            End Using
            File.Copy(full, dest, True)
            Return dest
        End Function

        ' Fictional demo data, seeded only into an empty database so
        ' demo rows can never mix into real records.
        Public Function SeedDemo() As String
            If Count("cemeteries") > 0 OrElse Count("occupants") > 0 Then
                Return "This database already has records, so demo " &
                    "data was not added. Open the demo database " &
                    "instead (File menu)."
            End If
            Dim cem = SaveCemetery(New Cemetery With {
                .Name = "Pleasant Hollow Cemetery (Demo)",
                .Town = "Exampleton", .State = "IL",
                .Notes = "Fictional demo cemetery. Every name here " &
                         "is made up."})
            Dim secA = SaveSection(New SectionRec With {
                .CemeteryId = cem, .Name = "Section A - Old Grounds",
                .Notes = "Demo section."})
            Dim secB = SaveSection(New SectionRec With {
                .CemeteryId = cem, .Name = "Section B - New Grounds",
                .Notes = "Demo section."})
            ' Section A: two family lots, 4 graves each, grid 2x4.
            Dim lotA1 = SaveLot(New Lot With {.SectionId = secA,
                .LotNo = "A-1", .OwnerName = "Hartley Family",
                .DeedNo = "D-101", .DeedDate = "1928-04-12",
                .PricePaid = 40, .Notes = "Demo lot."})
            Dim lotA2 = SaveLot(New Lot With {.SectionId = secA,
                .LotNo = "A-2", .OwnerName = "Mabel Thornton",
                .DeedNo = "D-102", .DeedDate = "1935",
                .PricePaid = 55, .Notes = "Demo lot."})
            SaveDeed(New Deed With {.LotId = lotA1,
                .OwnerName = "Hartley Family", .DeedNo = "D-101",
                .DeedDate = "1928-04-12", .PricePaid = 40,
                .Notes = "Original purchase (demo)."})
            SaveDeed(New Deed With {.LotId = lotA2,
                .OwnerName = "Mabel Thornton", .DeedNo = "D-102",
                .DeedDate = "1935", .PricePaid = 55,
                .Notes = "Demo deed."})
            AddDemoGrave(lotA1, "1", 1, 1, "Occupied", "Headstone",
                "Good", "Walter", "James", "Hartley", "",
                "1879-03-02", "1948-06-15", "1948-06-18",
                True, "Army")
            AddDemoGrave(lotA1, "2", 1, 2, "Occupied", "Headstone",
                "Needs cleaning", "Edith", "Mae", "Hartley", "Collins",
                "1884", "1961-11-30", "1961-12-03", False, "")
            AddDemoGrave(lotA1, "3", 1, 3, "Reserved", "None", "",
                "", "", "", "", "", "", "", False, "")
            AddDemoGrave(lotA1, "4", 1, 4, "Available", "", "",
                "", "", "", "", "", "", "", False, "")
            AddDemoGrave(lotA2, "1", 2, 1, "Occupied", "Monument",
                "Cracked", "Mabel", "", "Thornton", "Hartley",
                "1902-07-19", "1989-01-05", "1989-01-09", False, "")
            AddDemoGrave(lotA2, "2", 2, 2, "Occupied", "Flat marker",
                "Sunk", "Robert", "Lee", "Thornton", "",
                "1925-09-01", "1944-08-14", "1948-05-20",
                True, "Navy")
            AddDemoGrave(lotA2, "3", 2, 3, "Unknown", "Temporary marker",
                "Illegible", "", "", "", "", "", "", "", False, "")
            AddDemoGrave(lotA2, "4", 2, 4, "Available", "", "",
                "", "", "", "", "", "", "", False, "")
            ' Section B: one lot, partly sold.
            Dim lotB1 = SaveLot(New Lot With {.SectionId = secB,
                .LotNo = "B-1", .OwnerName = "Nguyen Family",
                .DeedNo = "D-210", .DeedDate = "2019-10-02",
                .PricePaid = 1200, .Notes = "Demo lot."})
            SaveDeed(New Deed With {.LotId = lotB1,
                .OwnerName = "Nguyen Family", .DeedNo = "D-210",
                .DeedDate = "2019-10-02", .PricePaid = 1200,
                .Notes = "Demo deed."})
            AddDemoGrave(lotB1, "1", 1, 1, "Occupied", "Headstone",
                "Good", "Linh", "", "Nguyen", "",
                "1940-02-11", "2020-12-01", "2020-12-05", False, "")
            AddDemoGrave(lotB1, "2", 1, 2, "Reserved", "None", "",
                "", "", "", "", "", "", "", False, "")
            AddDemoGrave(lotB1, "3", 1, 3, "Available", "", "",
                "", "", "", "", "", "", "", False, "")
            AddDemoGrave(lotB1, "4", 1, 4, "Available", "", "",
                "", "", "", "", "", "", "", False, "")
            Return ""
        End Function

        Private Sub AddDemoGrave(lotId As Integer, graveNo As String,
                rowNo As Integer, colNo As Integer, status As String,
                markerType As String, markerCondition As String,
                first As String, middle As String, last As String,
                maiden As String, birth As String, death As String,
                burial As String, veteran As Boolean, branch As String)
            Dim gid = SaveGrave(New Grave With {.LotId = lotId,
                .GraveNo = graveNo, .RowNo = rowNo, .ColNo = colNo,
                .Status = status, .MarkerType = markerType,
                .MarkerCondition = markerCondition,
                .Notes = "Demo grave."})
            If first <> "" OrElse last <> "" Then
                SaveOccupant(New Occupant With {.GraveId = gid,
                    .FirstName = first, .MiddleName = middle,
                    .LastName = last, .MaidenName = maiden,
                    .BirthDate = birth, .DeathDate = death,
                    .BurialDate = burial, .Veteran = veteran,
                    .Branch = branch, .Notes = "Fictional demo person."})
            End If
        End Sub

    End Class

End Namespace
