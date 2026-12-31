' PlotKeeper headless tests - Copyright (c) 2026 Brett Bensley
' and Mark Bensley. Hand-computed expected values; exit 0 = pass.
' Also: --seed-demo <path> / --create-clean <path> write databases.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Data.Common
Imports System.IO
Imports Microsoft.Data.Sqlite
Imports PlotKeeper

Namespace PlotKeeper.Tests

    Public Module Program

        Private _passed As Integer = 0
        Private _failed As Integer = 0

        Private Function CreateConnection(path As String) As DbConnection
            Dim b As New SqliteConnectionStringBuilder With {
                .DataSource = path}
            Return New SqliteConnection(b.ConnectionString)
        End Function

        Private Sub Check(name As String, condition As Boolean)
            If condition Then
                _passed += 1
            Else
                _failed += 1
                Console.WriteLine("FAIL: " & name)
            End If
        End Sub

        Private Sub Eq(name As String, actual As Object,
                expected As Object)
            Check(name & " (got " & Convert.ToString(actual) &
                  ", want " & Convert.ToString(expected) & ")",
                  Object.Equals(actual, expected))
        End Sub

        Public Sub Main(args As String())
            If args.Length >= 2 AndAlso
               (args(0) = "--seed-demo" OrElse
                args(0) = "--create-clean") Then
                If File.Exists(args(1)) Then File.Delete(args(1))
                Dim seedDb As New Db(args(1),
                                     AddressOf CreateConnection)
                Dim err = If(args(0) = "--seed-demo",
                             seedDb.SeedDemo(), "")
                Console.WriteLine(If(err = "",
                    "Wrote " & args(1) & ": " &
                    seedDb.CountsSummary(), err))
                Environment.ExitCode = If(err = "", 0, 1)
                Return
            End If

            ' ---------------- partial dates / age -------------------
            Eq("year only valid",
               Logic.ValidatePartialDate("1948", "Birth"), "")
            Eq("year-month valid",
               Logic.ValidatePartialDate("1948-06", "Birth"), "")
            Eq("full valid",
               Logic.ValidatePartialDate("1948-06-15", "Birth"), "")
            Eq("blank valid",
               Logic.ValidatePartialDate("", "Birth"), "")
            Check("bad month rejected",
                  Logic.ValidatePartialDate("1948-13", "Birth") <> "")
            Check("bad day rejected",
                  Logic.ValidatePartialDate("1948-02-30", "Birth") <> "")
            Check("slash date rejected with guidance",
                  Logic.ValidatePartialDate("06/15/1948", "Birth").
                      Contains("yyyy"))
            Check("short year rejected",
                  Logic.ValidatePartialDate("48", "Birth") <> "")
            Eq("age exact", Logic.AgeAtDeath("1879-03-02",
                                             "1948-06-15"), 69)
            Eq("age before birthday",
               Logic.AgeAtDeath("1879-12-02", "1948-06-15"), 68)
            Eq("age partial unknown",
               Logic.AgeAtDeath("1884", "1961-11-30"), -1)
            Eq("age text partial",
               Logic.AgeText("1884", "1961-11-30"),
               "aged about 77 (partial dates)")
            Eq("age text exact",
               Logic.AgeText("1879-03-02", "1948-06-15"), "aged 69")
            Eq("age death before birth",
               Logic.AgeAtDeath("1950-01-01", "1940-01-01"), -1)
            Check("order error full dates",
                  Logic.DateOrderError("1950-01-01", "1940-01-01",
                      "birth date", "death date") <> "")
            Eq("order partial same year ok",
               Logic.DateOrderError("1950", "1950-06",
                   "birth date", "death date"), "")
            Check("order year proves wrong",
                  Logic.DateOrderError("1950", "1949-12-31",
                      "birth date", "death date") <> "")

            ' ---------------- status / money / markers --------------
            Eq("status normalize case",
               Logic.NormalizeStatus("occupied"), "Occupied")
            Eq("status synonym vacant",
               Logic.NormalizeStatus("vacant"), "Available")
            Eq("status junk unknown",
               Logic.NormalizeStatus("???"), "Unknown")
            Dim money As Double
            Check("money $1,200.50",
                  Logic.ParseMoney("$1,200.50", money) AndAlso
                  money = 1200.5)
            Check("money blank zero",
                  Logic.ParseMoney("", money) AndAlso money = 0)
            Check("money junk rejected",
                  Not Logic.ParseMoney("lots", money))
            Check("marker cracked attention",
                  Logic.MarkerNeedsAttention("Cracked"))
            Check("marker good no attention",
                  Not Logic.MarkerNeedsAttention("Good"))
            Check("marker blank no attention",
                  Not Logic.MarkerNeedsAttention(""))

            ' ---------------- duplicates ----------------------------
            Dim occ As New List(Of Occupant) From {
                New Occupant With {.Id = 1, .FirstName = "Walter",
                    .LastName = "Hartley", .BirthDate = "1879",
                    .DeathDate = "1948"}}
            Check("duplicate occupant warned",
                  Logic.DuplicateOccupantWarning(
                      New Occupant With {.FirstName = "walter",
                          .LastName = "HARTLEY", .BirthDate = "1879",
                          .DeathDate = "1948"}, occ) <> "")
            Eq("same record not duplicate",
               Logic.DuplicateOccupantWarning(
                   New Occupant With {.Id = 1, .FirstName = "Walter",
                       .LastName = "Hartley", .BirthDate = "1879",
                       .DeathDate = "1948"}, occ), "")
            Dim graves As New List(Of Grave) From {
                New Grave With {.Id = 1, .LotId = 5, .GraveNo = "3"}}
            Check("duplicate grave in lot warned",
                  Logic.DuplicateGraveWarning(
                      New Grave With {.LotId = 5, .GraveNo = "3"},
                      graves) <> "")
            Eq("same grave no other lot ok",
               Logic.DuplicateGraveWarning(
                   New Grave With {.LotId = 6, .GraveNo = "3"},
                   graves), "")
            Dim lots As New List(Of Lot) From {
                New Lot With {.Id = 1, .SectionId = 2, .LotNo = "A-1"}}
            Check("duplicate lot in section warned",
                  Logic.DuplicateLotWarning(
                      New Lot With {.SectionId = 2, .LotNo = "a-1"},
                      lots) <> "")

            ' ---------------- CSV variants --------------------------
            Dim csv1 = "cemetery,section,lot_no,grave_no,status," &
                "first_name,last_name,birth_date,death_date,veteran" &
                vbLf & "Pleasant Hollow,Section A,A-1,1,Occupied," &
                "Walter,Hartley,1879-03-02,1948-06-15,1" & vbLf &
                "Pleasant Hollow,Section A,A-1,2,Available,,,,,0"
            Dim r1 = Logic.ParseFlatCsv(csv1)
            Eq("csv comma rows", r1.Rows.Count, 2)
            Eq("csv comma no error", r1.ErrorText, "")
            Eq("csv name", r1.Rows(0).LastName, "Hartley")
            ' Semicolons, friendly headings, quoted comma.
            Dim csv2 = "Cemetery;Section;Lot;Grave;Status;" &
                "First Name;Last Name;Born;Died;Vet;Notes" & vbLf &
                """Hollow, Pleasant"";A;A-9;1;occ;Edith;Hartley;" &
                "1884;1961;no;""stone, leaning"""
            Dim r2 = Logic.ParseFlatCsv(csv2)
            Eq("csv semicolon rows", r2.Rows.Count, 1)
            Eq("csv quoted delimiter", r2.Rows(0).Cemetery,
               "Hollow, Pleasant")
            Eq("csv synonym born", r2.Rows(0).BirthDate, "1884")
            Eq("csv quoted notes", r2.Rows(0).Notes, "stone, leaning")
            ' Tabs + pipe.
            Dim csv3 = "Cemetery" & vbTab & "Lot #" & vbTab &
                "Surname" & vbLf & "Hollow" & vbTab & "B-2" & vbTab &
                "Nguyen"
            Dim r3 = Logic.ParseFlatCsv(csv3)
            Eq("csv tab rows", r3.Rows.Count, 1)
            Eq("csv lot heading", r3.Rows(0).LotNo, "B-2")
            Dim csv4 = "cemetery|lot_no|last_name" & vbLf &
                "Hollow|C-1|Thornton"
            Eq("csv pipe rows", Logic.ParseFlatCsv(csv4).Rows.Count, 1)
            ' Friendly zero-row errors naming columns.
            Dim rEmpty = Logic.ParseFlatCsv("")
            Check("csv empty friendly",
                  rEmpty.ErrorText.Contains("cemetery"))
            Dim rHeadOnly = Logic.ParseFlatCsv(
                "cemetery,lot_no,last_name" & vbLf)
            Check("csv headings only friendly",
                  rHeadOnly.Rows.Count = 0 AndAlso
                  rHeadOnly.ErrorText.Contains("no data rows"))
            Dim rJunk = Logic.ParseFlatCsv(
                "alpha,beta,gamma" & vbLf & "1,2,3")
            Check("csv junk headings friendly",
                  rJunk.ErrorText.Contains("could not recognise") AndAlso
                  rJunk.ErrorText.Contains("alpha"))
            ' Export -> import roundtrip with commas/quotes.
            Dim flat As New List(Of FlatRow) From {
                New FlatRow With {.Cemetery = "Hollow, Pleasant",
                    .Section = "A", .LotNo = "A-1", .GraveNo = "1",
                    .Status = "Occupied", .FirstName = "Walter",
                    .LastName = "Hartley", .BirthDate = "1879",
                    .Notes = "said ""hi"""}}
            Dim roundtrip = Logic.ParseFlatCsv(Logic.FlatToCsv(flat))
            Eq("csv roundtrip rows", roundtrip.Rows.Count, 1)
            Eq("csv roundtrip cemetery", roundtrip.Rows(0).Cemetery,
               "Hollow, Pleasant")
            Eq("csv roundtrip quotes", roundtrip.Rows(0).Notes,
               "said ""hi""")

            ' ---------------- search --------------------------------
            Dim rows As New List(Of FlatRow) From {
                New FlatRow With {.FirstName = "Walter",
                    .LastName = "Hartley", .BirthDate = "1879-03-02",
                    .DeathDate = "1948-06-15", .LotNo = "A-1",
                    .GraveNo = "1", .Status = "Occupied",
                    .Veteran = "1", .Branch = "Army"},
                New FlatRow With {.FirstName = "Edith",
                    .LastName = "Hartley", .MaidenName = "Collins",
                    .BirthDate = "1884", .DeathDate = "1961-11-30",
                    .LotNo = "A-1", .GraveNo = "2",
                    .Status = "Occupied", .Veteran = "0"},
                New FlatRow With {.LotNo = "A-1", .GraveNo = "4",
                    .Status = "Available", .Veteran = "0"}}
            Eq("search surname",
               Logic.SearchRows(rows, "hartley", "", "", False,
                                "").Count, 2)
            Eq("search maiden",
               Logic.SearchRows(rows, "collins", "", "", False,
                                "").Count, 1)
            Eq("search year",
               Logic.SearchRows(rows, "", "1948", "", False,
                                "").Count, 1)
            Eq("search lot",
               Logic.SearchRows(rows, "", "", "A-1", False,
                                "").Count, 3)
            Eq("search veteran",
               Logic.SearchRows(rows, "", "", "", True, "").Count, 1)
            Eq("search status",
               Logic.SearchRows(rows, "", "", "", False,
                                "Available").Count, 1)
            Eq("search combined none",
               Logic.SearchRows(rows, "hartley", "1948", "", True,
                                "Available").Count, 0)
            Eq("search all blank",
               Logic.SearchRows(rows, "", "", "", False, "").Count, 3)

            ' ---------------- map grid ------------------------------
            Dim grid As New List(Of Grave)()
            For i = 1 To 8
                grid.Add(New Grave With {.Id = i, .GraveNo = i.ToString(),
                    .RowNo = If(i <= 4, 1, 2),
                    .ColNo = If(i <= 4, i, i - 4)})
            Next
            Dim gr As Integer, gc As Integer
            Logic.GridSize(grid, gr, gc)
            Eq("grid rows", gr, 2) : Eq("grid cols", gc, 4)
            Eq("grid hit first",
               Logic.GraveAtPoint(grid, 10, 10, 400, 200), 0)
            Eq("grid hit row2 col3",
               Logic.GraveAtPoint(grid, 250, 150, 400, 200), 6)
            Eq("grid miss outside",
               Logic.GraveAtPoint(grid, 999, 10, 400, 200), -1)
            Dim unplaced As New List(Of Grave)()
            For i = 1 To 5
                unplaced.Add(New Grave With {.Id = i,
                    .GraveNo = i.ToString()})
            Next
            Logic.GridSize(unplaced, gr, gc)
            Eq("grid fallback cols", gc, 3)
            Eq("grid fallback rows", gr, 2)
            Eq("grid fallback hit",
               Logic.GraveAtPoint(unplaced, 10, 150, 300, 200), 3)

            ' ---------------- reports / labels / cfg ----------------
            Dim repRows As New List(Of FlatRow)(rows)
            repRows(1).MarkerCondition = "Cracked"
            repRows(1).MarkerType = "Headstone"
            repRows(0).OwnerName = "Hartley Family"
            repRows(1).OwnerName = "Hartley Family"
            Check("report veterans",
                  Logic.ReportText("Veterans", repRows, "2026-12-31").
                      Contains("1 record(s)"))
            Check("report available",
                  Logic.ReportText("Available graves", repRows,
                      "2026-12-31").Contains("1 record(s)"))
            Check("report markers",
                  Logic.ReportText("Markers needing attention",
                      repRows, "2026-12-31").Contains("Cracked"))
            Check("report owners deduped",
                  Logic.ReportText("Lot owners", repRows, "2026-12-31").
                      Contains("1 record(s)"))
            Check("report occupants",
                  Logic.ReportText("All occupants", repRows,
                      "2026-12-31").Contains("2 record(s)"))
            Dim label = Logic.LabelLines(repRows(0))
            Check("label has name and veteran",
                  label(0).Contains("Hartley") AndAlso
                  String.Join("|", label).Contains("Veteran"))
            Dim cfg = Logic.ParseConfig(
                "# comment" & vbLf & "database=C:\records\mine.db" &
                vbLf & "junk line")
            Eq("cfg parse", cfg("database"), "C:\records\mine.db")
            Eq("backup name",
               Logic.BackupFileName("plotkeeper.db",
                   New DateTime(2026, 12, 31, 8, 15, 0)),
               "plotkeeper-backup-2026-12-31-0815.db")

            ' ---------------- database roundtrip --------------------
            Dim tmp = Path.Combine(Path.GetTempPath(),
                "plotkeeper-tests-" & Guid.NewGuid().ToString("N"))
            Directory.CreateDirectory(tmp)
            Try
                Dim dbPath = Path.Combine(tmp, "test.db")
                Dim db As New Db(dbPath, AddressOf CreateConnection)
                Eq("clean cemeteries", db.Count("cemeteries"), 0)
                Eq("clean occupants", db.Count("occupants"), 0)
                ' Schema exactness: table + column names.
                Dim tables = Convert.ToString(db.Scalar(
                    "SELECT group_concat(name,',') FROM " &
                    "(SELECT name FROM sqlite_master WHERE " &
                    "type='table' AND name NOT LIKE 'sqlite_%' " &
                    "ORDER BY name)"))
                Eq("schema tables", tables,
                   "cemeteries,deeds,graves,lots,meta,occupants," &
                   "sections")
                Dim occCols = Convert.ToString(db.Scalar(
                    "SELECT group_concat(name,',') FROM " &
                    "pragma_table_info('occupants')"))
                Eq("schema occupants columns", occCols,
                   "id,grave_id,first_name,middle_name,last_name," &
                   "maiden_name,birth_date,death_date,burial_date," &
                   "veteran,branch,notes")
                Dim graveCols = Convert.ToString(db.Scalar(
                    "SELECT group_concat(name,',') FROM " &
                    "pragma_table_info('graves')"))
                Eq("schema graves columns", graveCols,
                   "id,lot_id,grave_no,row_no,col_no,status," &
                   "marker_type,marker_condition,photo_path,notes")
                ' CRUD roundtrip.
                Dim cemId = db.SaveCemetery(New Cemetery With {
                    .Name = "Test Hollow", .Town = "Exampleton",
                    .State = "IL"})
                Dim secId = db.SaveSection(New SectionRec With {
                    .CemeteryId = cemId, .Name = "Section A"})
                Dim lotId = db.SaveLot(New Lot With {
                    .SectionId = secId, .LotNo = "A-1",
                    .OwnerName = "Hartley Family", .DeedNo = "D-1",
                    .DeedDate = "1928", .PricePaid = 40})
                db.SaveDeed(New Deed With {.LotId = lotId,
                    .OwnerName = "Hartley Family", .DeedNo = "D-1",
                    .DeedDate = "1928", .PricePaid = 40})
                Dim graveId = db.SaveGrave(New Grave With {
                    .LotId = lotId, .GraveNo = "1", .RowNo = 1,
                    .ColNo = 1, .Status = "Occupied",
                    .MarkerType = "Headstone",
                    .MarkerCondition = "Good"})
                Dim occId = db.SaveOccupant(New Occupant With {
                    .GraveId = graveId, .FirstName = "Walter",
                    .LastName = "Hartley", .BirthDate = "1879",
                    .DeathDate = "1948-06-15", .Veteran = True,
                    .Branch = "Army"})
                Check("ids assigned", cemId > 0 AndAlso occId > 0)
                Eq("read back occupant",
                   db.ListOccupants(graveId)(0).LastName, "Hartley")
                Eq("read back veteran",
                   db.ListOccupants(graveId)(0).Veteran, True)
                ' Update in place.
                Dim upd = db.ListOccupants(graveId)(0)
                upd.Branch = "Navy"
                db.SaveOccupant(upd)
                Eq("update occupant", db.ListOccupants(graveId)(0).Branch,
                   "Navy")
                Eq("still one occupant", db.Count("occupants"), 1)
                ' Flat rows + CSV import into same db reuses parents.
                Eq("flat rows", db.FlatRows().Count, 1)
                Dim summary = db.ImportFlat(r1.Rows)
                Check("import summary", summary.Contains("Imported 2"))
                Eq("import occupants total", db.Count("occupants"), 2)
                ' Walter imported again under Pleasant Hollow (new
                ' cemetery), Edith-free available grave added.
                Eq("import cemeteries", db.Count("cemeteries"), 2)
                ' Backup is a real dated copy that opens.
                Dim backup = db.BackupNow(
                    New DateTime(2026, 12, 31, 8, 15, 0))
                Check("backup exists", File.Exists(backup))
                Check("backup dated name",
                      backup.EndsWith(
                          "test-backup-2026-12-31-0815.db"))
                Dim backupDb As New Db(backup,
                                       AddressOf CreateConnection)
                Eq("backup occupants", backupDb.Count("occupants"), 2)
                ' Cascade delete.
                db.DeleteCemetery(cemId)
                Eq("cascade occupants left", db.Count("occupants"), 1)
                Eq("cascade lots left", db.Count("lots"), 1)

                ' Demo seed: exact fictional counts, refuses re-seed.
                Dim demoPath = Path.Combine(tmp, "demo.db")
                Dim demo As New Db(demoPath,
                                   AddressOf CreateConnection)
                Eq("demo seed ok", demo.SeedDemo(), "")
                Eq("demo cemeteries", demo.Count("cemeteries"), 1)
                Eq("demo sections", demo.Count("sections"), 2)
                Eq("demo lots", demo.Count("lots"), 3)
                Eq("demo graves", demo.Count("graves"), 12)
                Eq("demo occupants", demo.Count("occupants"), 5)
                Eq("demo deeds", demo.Count("deeds"), 3)
                Dim demoRows = demo.FlatRows()
                Eq("demo flat rows", demoRows.Count, 12)
                Eq("demo veterans",
                   Logic.SearchRows(demoRows, "", "", "", True,
                                    "").Count, 2)
                Eq("demo available",
                   Logic.SearchRows(demoRows, "", "", "", False,
                                    "Available").Count, 4)
                Check("demo seed refuses second run",
                      demo.SeedDemo() <> "")
                Eq("demo counts unchanged", demo.Count("occupants"), 5)
                Check("demo clearly fictional",
                      demo.ListCemeteries()(0).Name.Contains("(Demo)"))
            Finally
                Try
                    Directory.Delete(tmp, True)
                Catch
                End Try
            End Try

            Console.WriteLine(_passed & " passed, " & _failed &
                              " failed, " & (_passed + _failed) &
                              " checks total.")
            Environment.ExitCode = If(_failed = 0, 0, 1)
        End Sub

    End Module

End Namespace
