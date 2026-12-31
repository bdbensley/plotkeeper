' PlotKeeper - Small Cemetery Records
' Copyright (c) 2026 Brett Bensley and Mark Bensley.
' See TERMS.txt: provided "as is", no warranty. Verify every record
' against the cemetery's own books before relying on it.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Text

Namespace PlotKeeper

    Public Class Cemetery
        Public Property Id As Integer = 0
        Public Property Name As String = ""
        Public Property Town As String = ""
        Public Property State As String = ""
        Public Property Notes As String = ""
        Public Overrides Function ToString() As String
            Dim s = Name
            If Town <> "" Then s &= " (" & Town &
                If(State <> "", ", " & State, "") & ")"
            Return s
        End Function
    End Class

    Public Class SectionRec
        Public Property Id As Integer = 0
        Public Property CemeteryId As Integer = 0
        Public Property Name As String = ""
        Public Property Notes As String = ""
        Public Property CemeteryName As String = ""
        Public Overrides Function ToString() As String
            Return If(CemeteryName <> "", CemeteryName & " - ", "") & Name
        End Function
    End Class

    Public Class Lot
        Public Property Id As Integer = 0
        Public Property SectionId As Integer = 0
        Public Property LotNo As String = ""
        Public Property OwnerName As String = ""
        Public Property DeedNo As String = ""
        Public Property DeedDate As String = ""
        Public Property PricePaid As Double = 0
        Public Property Notes As String = ""
        Public Property SectionName As String = ""
        Public Property CemeteryName As String = ""
        Public Overrides Function ToString() As String
            Dim s = "Lot " & LotNo
            If OwnerName <> "" Then s &= " - " & OwnerName
            If SectionName <> "" Then s &= " (" & SectionName & ")"
            Return s
        End Function
    End Class

    Public Class Grave
        Public Property Id As Integer = 0
        Public Property LotId As Integer = 0
        Public Property GraveNo As String = ""
        Public Property RowNo As Integer = 0
        Public Property ColNo As Integer = 0
        Public Property Status As String = "Unknown"
        Public Property MarkerType As String = ""
        Public Property MarkerCondition As String = ""
        Public Property PhotoPath As String = ""
        Public Property Notes As String = ""
        Public Property LotNo As String = ""
        Public Property SectionName As String = ""
        Public Property CemeteryName As String = ""
        Public Overrides Function ToString() As String
            Dim s = "Grave " & GraveNo & " [" & Status & "]"
            If LotNo <> "" Then s &= " Lot " & LotNo
            If RowNo > 0 OrElse ColNo > 0 Then
                s &= " R" & RowNo & " C" & ColNo
            End If
            Return s
        End Function
    End Class

    Public Class Occupant
        Public Property Id As Integer = 0
        Public Property GraveId As Integer = 0
        Public Property FirstName As String = ""
        Public Property MiddleName As String = ""
        Public Property LastName As String = ""
        Public Property MaidenName As String = ""
        Public Property BirthDate As String = ""
        Public Property DeathDate As String = ""
        Public Property BurialDate As String = ""
        Public Property Veteran As Boolean = False
        Public Property Branch As String = ""
        Public Property Notes As String = ""
        Public Property GraveNo As String = ""
        Public Property LotNo As String = ""
        Public Property SectionName As String = ""
        Public Property CemeteryName As String = ""
        Public Overrides Function ToString() As String
            Dim s = Logic.FullName(Me)
            If BirthDate <> "" OrElse DeathDate <> "" Then
                s &= " (" & BirthDate & " - " & DeathDate & ")"
            End If
            If Veteran Then s &= " [Veteran]"
            Return s
        End Function
    End Class

    Public Class Deed
        Public Property Id As Integer = 0
        Public Property LotId As Integer = 0
        Public Property OwnerName As String = ""
        Public Property DeedNo As String = ""
        Public Property DeedDate As String = ""
        Public Property PricePaid As Double = 0
        Public Property Notes As String = ""
        Public Property LotNo As String = ""
        Public Overrides Function ToString() As String
            Dim s = OwnerName
            If DeedNo <> "" Then s &= " - Deed " & DeedNo
            If DeedDate <> "" Then s &= " (" & DeedDate & ")"
            If LotNo <> "" Then s &= " Lot " & LotNo
            Return s
        End Function
    End Class

    ' One flat joined row: the shape CSV import/export, search and
    ' reports all speak. Any level may be blank on import; missing
    ' parents are created by name (see Db.ImportFlat).
    Public Class FlatRow
        Public Property Cemetery As String = ""
        Public Property Town As String = ""
        Public Property State As String = ""
        Public Property Section As String = ""
        Public Property LotNo As String = ""
        Public Property OwnerName As String = ""
        Public Property DeedNo As String = ""
        Public Property DeedDate As String = ""
        Public Property PricePaid As String = ""
        Public Property GraveNo As String = ""
        Public Property RowNo As String = ""
        Public Property ColNo As String = ""
        Public Property Status As String = ""
        Public Property MarkerType As String = ""
        Public Property MarkerCondition As String = ""
        Public Property PhotoPath As String = ""
        Public Property FirstName As String = ""
        Public Property MiddleName As String = ""
        Public Property LastName As String = ""
        Public Property MaidenName As String = ""
        Public Property BirthDate As String = ""
        Public Property DeathDate As String = ""
        Public Property BurialDate As String = ""
        Public Property Veteran As String = ""
        Public Property Branch As String = ""
        Public Property Notes As String = ""
    End Class

    ' Core rules, GUI-free: the headless tests exercise exactly the
    ' code the window uses. The Gambas3 Linux version follows the
    ' same rules against the same SQLite file.
    Public Module Logic

        Public ReadOnly Statuses As String() =
            {"Occupied", "Reserved", "Available", "Unknown"}

        Public ReadOnly MarkerTypes As String() =
            {"", "Headstone", "Flat marker", "Monument", "Obelisk",
             "Footstone", "Temporary marker", "None", "Other"}

        Public ReadOnly MarkerConditions As String() =
            {"", "Good", "Fair", "Poor", "Cracked", "Broken",
             "Fallen", "Sunk", "Illegible", "Missing", "Needs cleaning"}

        Public ReadOnly Branches As String() =
            {"", "Army", "Navy", "Air Force", "Marines",
             "Coast Guard", "Space Force", "National Guard",
             "Reserves", "Other"}

        Public ReadOnly ReportNames As String() =
            {"All occupants", "Available graves", "Veterans",
             "Markers needing attention", "Lot owners"}

        ' ---------------------------------------------------- dates
        ' Dates are ISO text; partial dates are welcome because old
        ' stones and old books often give only a year:
        '   yyyy   yyyy-mm   yyyy-mm-dd
        ' Returns "" when valid (or blank), else a friendly message.
        Public Function ValidatePartialDate(text As String,
                fieldLabel As String) As String
            Dim t = If(text, "").Trim()
            If t = "" Then Return ""
            Dim y As Integer, m As Integer, d As Integer
            If Not TryParsePartialDate(t, y, m, d) Then
                Return fieldLabel & " """ & t & """ is not a date " &
                    "PlotKeeper understands. Use yyyy, yyyy-mm or " &
                    "yyyy-mm-dd (for example 1948, 1948-06 or " &
                    "1948-06-15), or leave it blank."
            End If
            Return ""
        End Function

        ' m/d come back 0 when the partial date does not give them.
        Public Function TryParsePartialDate(text As String,
                ByRef y As Integer, ByRef m As Integer,
                ByRef d As Integer) As Boolean
            y = 0 : m = 0 : d = 0
            Dim t = If(text, "").Trim()
            If t = "" Then Return False
            Dim parts = t.Split("-"c)
            If parts.Length < 1 OrElse parts.Length > 3 Then Return False
            If parts(0).Length <> 4 OrElse
               Not Integer.TryParse(parts(0), y) Then Return False
            If y < 1 OrElse y > 9999 Then Return False
            If parts.Length >= 2 Then
                If parts(1).Length <> 2 OrElse
                   Not Integer.TryParse(parts(1), m) Then Return False
                If m < 1 OrElse m > 12 Then Return False
            End If
            If parts.Length = 3 Then
                If parts(2).Length <> 2 OrElse
                   Not Integer.TryParse(parts(2), d) Then Return False
                If d < 1 OrElse d > DateTime.DaysInMonth(y, m) Then
                    Return False
                End If
            End If
            Return True
        End Function

        Public Function IsFullDate(text As String) As Boolean
            Dim y As Integer, m As Integer, d As Integer
            Return TryParsePartialDate(text, y, m, d) AndAlso
                   m > 0 AndAlso d > 0
        End Function

        ' Age at death in whole years, or -1 when either date is
        ' missing/partial or death precedes birth. Partial dates
        ' never produce a guessed age.
        Public Function AgeAtDeath(birth As String,
                death As String) As Integer
            Dim by As Integer, bm As Integer, bd As Integer
            Dim dy As Integer, dm As Integer, dd As Integer
            If Not TryParsePartialDate(birth, by, bm, bd) Then Return -1
            If Not TryParsePartialDate(death, dy, dm, dd) Then Return -1
            If bm = 0 OrElse bd = 0 OrElse dm = 0 OrElse dd = 0 Then
                Return -1
            End If
            Dim age = dy - by
            If dm < bm OrElse (dm = bm AndAlso dd < bd) Then age -= 1
            If age < 0 Then Return -1
            Return age
        End Function

        ' "aged 73" / "aged about 73 (year only)" / "" - honest
        ' about what partial dates can and cannot say.
        Public Function AgeText(birth As String, death As String) As String
            Dim age = AgeAtDeath(birth, death)
            If age >= 0 Then Return "aged " & age
            Dim by As Integer, bm As Integer, bd As Integer
            Dim dy As Integer, dm As Integer, dd As Integer
            If TryParsePartialDate(birth, by, bm, bd) AndAlso
               TryParsePartialDate(death, dy, dm, dd) AndAlso dy >= by Then
                Return "aged about " & (dy - by) & " (partial dates)"
            End If
            Return ""
        End Function

        ' Order check that only complains when both dates are full
        ' enough to prove the order wrong.
        Public Function DateOrderError(earlier As String,
                later As String, earlierLabel As String,
                laterLabel As String) As String
            Dim ey As Integer, em As Integer, ed As Integer
            Dim ly As Integer, lm As Integer, ld As Integer
            If Not TryParsePartialDate(earlier, ey, em, ed) Then Return ""
            If Not TryParsePartialDate(later, ly, lm, ld) Then Return ""
            ' Compare only the parts both dates actually give.
            If ly < ey Then GoTo Wrong
            If ly = ey AndAlso em > 0 AndAlso lm > 0 AndAlso lm < em Then
                GoTo Wrong
            End If
            If ly = ey AndAlso lm = em AndAlso em > 0 AndAlso
               ed > 0 AndAlso ld > 0 AndAlso ld < ed Then GoTo Wrong
            Return ""
Wrong:
            Return laterLabel & " (" & later.Trim() & ") is before " &
                   earlierLabel & " (" & earlier.Trim() &
                   "). Please check both dates."
        End Function

        ' --------------------------------------------------- names
        Public Function FullName(o As Occupant) As String
            Dim parts As New List(Of String)()
            If o.FirstName.Trim() <> "" Then parts.Add(o.FirstName.Trim())
            If o.MiddleName.Trim() <> "" Then parts.Add(o.MiddleName.Trim())
            If o.LastName.Trim() <> "" Then parts.Add(o.LastName.Trim())
            Dim s = String.Join(" ", parts)
            If o.MaidenName.Trim() <> "" Then
                s &= " (nee " & o.MaidenName.Trim() & ")"
            End If
            If s = "" Then s = "(no name recorded)"
            Return s
        End Function

        Public Function NormalizeStatus(text As String) As String
            Dim t = If(text, "").Trim()
            For Each s In Statuses
                If String.Equals(s, t,
                        StringComparison.OrdinalIgnoreCase) Then Return s
            Next
            Select Case t.ToLowerInvariant()
                Case "occ", "filled", "buried", "in use"
                    Return "Occupied"
                Case "res", "sold", "held"
                    Return "Reserved"
                Case "avail", "open", "empty", "vacant", "free"
                    Return "Available"
                Case Else
                    Return "Unknown"
            End Select
        End Function

        Public Function ParseYesNo(text As String) As Boolean
            Select Case If(text, "").Trim().ToLowerInvariant()
                Case "1", "y", "yes", "true", "veteran", "vet", "x"
                    Return True
                Case Else
                    Return False
            End Select
        End Function

        Public Function ParseMoney(text As String,
                ByRef value As Double) As Boolean
            value = 0
            Dim t = If(text, "").Trim().Replace("$", "").Replace(",", "")
            If t = "" Then Return True
            Return Double.TryParse(t, NumberStyles.Any,
                                   CultureInfo.InvariantCulture, value)
        End Function

        Public Function MoneyText(value As Double) As String
            If value = 0 Then Return ""
            Return value.ToString("0.00", CultureInfo.InvariantCulture)
        End Function

        ' A marker needs attention when its condition is anything
        ' worse than Good/Fair/blank, or it is recorded missing.
        Public Function MarkerNeedsAttention(condition As String) As Boolean
            Select Case If(condition, "").Trim().ToLowerInvariant()
                Case "", "good", "fair"
                    Return False
                Case Else
                    Return True
            End Select
        End Function

        ' ---------------------------------------------- duplicates
        ' Friendly duplicate warnings: same name+dates occupant,
        ' same grave number in a lot, same lot number in a section.
        ' Returns "" or a warning the user may override.
        Public Function DuplicateOccupantWarning(candidate As Occupant,
                existing As List(Of Occupant)) As String
            For Each o In existing
                If o.Id <> 0 AndAlso o.Id = candidate.Id Then Continue For
                If SameText(o.FirstName, candidate.FirstName) AndAlso
                   SameText(o.LastName, candidate.LastName) AndAlso
                   candidate.LastName.Trim() <> "" AndAlso
                   SameText(o.BirthDate, candidate.BirthDate) AndAlso
                   SameText(o.DeathDate, candidate.DeathDate) Then
                    Return "There is already an occupant named " &
                        FullName(o) & " with the same birth/death " &
                        "dates. Save anyway?"
                End If
            Next
            Return ""
        End Function

        Public Function DuplicateGraveWarning(candidate As Grave,
                existing As List(Of Grave)) As String
            For Each g In existing
                If g.Id <> 0 AndAlso g.Id = candidate.Id Then Continue For
                If g.LotId = candidate.LotId AndAlso
                   candidate.GraveNo.Trim() <> "" AndAlso
                   SameText(g.GraveNo, candidate.GraveNo) Then
                    Return "Lot already has a grave numbered """ &
                        candidate.GraveNo.Trim() & """. Save anyway?"
                End If
            Next
            Return ""
        End Function

        Public Function DuplicateLotWarning(candidate As Lot,
                existing As List(Of Lot)) As String
            For Each l In existing
                If l.Id <> 0 AndAlso l.Id = candidate.Id Then Continue For
                If l.SectionId = candidate.SectionId AndAlso
                   candidate.LotNo.Trim() <> "" AndAlso
                   SameText(l.LotNo, candidate.LotNo) Then
                    Return "This section already has a lot numbered """ &
                        candidate.LotNo.Trim() & """. Save anyway?"
                End If
            Next
            Return ""
        End Function

        Public Function SameText(a As String, b As String) As Boolean
            Return String.Equals(If(a, "").Trim(), If(b, "").Trim(),
                                 StringComparison.OrdinalIgnoreCase)
        End Function

        ' -------------------------------------------------- search
        ' Every supplied filter must match. Name searches first,
        ' middle, last and maiden names plus owner; date matches
        ' birth/death/burial text (so "1948" finds the year);
        ' lot matches lot or grave number.
        Public Function RowMatches(r As FlatRow, name As String,
                dateText As String, lot As String,
                veteranOnly As Boolean, status As String) As Boolean
            If name.Trim() <> "" Then
                Dim hay = (r.FirstName & " " & r.MiddleName & " " &
                           r.LastName & " " & r.MaidenName & " " &
                           r.OwnerName).ToLowerInvariant()
                For Each word In name.Trim().ToLowerInvariant().
                        Split(New Char() {" "c},
                              StringSplitOptions.RemoveEmptyEntries)
                    If Not hay.Contains(word) Then Return False
                Next
            End If
            If dateText.Trim() <> "" Then
                Dim q = dateText.Trim()
                If Not (r.BirthDate.Contains(q) OrElse
                        r.DeathDate.Contains(q) OrElse
                        r.BurialDate.Contains(q)) Then Return False
            End If
            If lot.Trim() <> "" Then
                Dim q = lot.Trim()
                If Not (SameText(r.LotNo, q) OrElse
                        SameText(r.GraveNo, q) OrElse
                        r.LotNo.IndexOf(q,
                            StringComparison.OrdinalIgnoreCase) >= 0) Then
                    Return False
                End If
            End If
            If veteranOnly AndAlso Not ParseYesNo(r.Veteran) Then
                Return False
            End If
            If status.Trim() <> "" AndAlso
               NormalizeStatus(r.Status) <>
               NormalizeStatus(status) Then Return False
            Return True
        End Function

        Public Function SearchRows(rows As List(Of FlatRow),
                name As String, dateText As String, lot As String,
                veteranOnly As Boolean,
                status As String) As List(Of FlatRow)
            Dim out As New List(Of FlatRow)()
            For Each r In rows
                If RowMatches(r, name, dateText, lot, veteranOnly,
                              status) Then out.Add(r)
            Next
            Return out
        End Function

        Public Function RowSummary(r As FlatRow) As String
            Dim occ As New Occupant With {
                .FirstName = r.FirstName, .MiddleName = r.MiddleName,
                .LastName = r.LastName, .MaidenName = r.MaidenName}
            Dim s = FullName(occ)
            If r.BirthDate <> "" OrElse r.DeathDate <> "" Then
                s &= " (" & r.BirthDate & " - " & r.DeathDate & ")"
            End If
            Dim where As New List(Of String)()
            If r.Cemetery <> "" Then where.Add(r.Cemetery)
            If r.Section <> "" Then where.Add(r.Section)
            If r.LotNo <> "" Then where.Add("Lot " & r.LotNo)
            If r.GraveNo <> "" Then where.Add("Grave " & r.GraveNo)
            If where.Count > 0 Then s &= " - " & String.Join(", ", where)
            If r.Status <> "" Then s &= " [" & NormalizeStatus(r.Status) & "]"
            If ParseYesNo(r.Veteran) Then s &= " [Veteran]"
            Return s
        End Function

        ' ------------------------------------------------ map grid
        ' Grid size for a section's graves: use recorded row/col
        ' when present, else lay graves out left-to-right in
        ' square-ish rows so every grave still shows on the map.
        Public Sub GridSize(graves As List(Of Grave),
                ByRef rows As Integer, ByRef cols As Integer)
            rows = 0 : cols = 0
            For Each g In graves
                If g.RowNo > rows Then rows = g.RowNo
                If g.ColNo > cols Then cols = g.ColNo
            Next
            If rows = 0 OrElse cols = 0 Then
                Dim n = Math.Max(1, graves.Count)
                cols = CInt(Math.Ceiling(Math.Sqrt(n)))
                rows = CInt(Math.Ceiling(n / cols))
            End If
        End Sub

        ' Cell (row,col) 1-based for the grave at list index i:
        ' its recorded position, or its fallback grid position.
        Public Sub GraveCell(graves As List(Of Grave), index As Integer,
                ByRef row As Integer, ByRef col As Integer)
            Dim g = graves(index)
            If g.RowNo > 0 AndAlso g.ColNo > 0 Then
                row = g.RowNo : col = g.ColNo : Return
            End If
            Dim rows As Integer, cols As Integer
            GridSize(graves, rows, cols)
            row = (index \ cols) + 1
            col = (index Mod cols) + 1
        End Sub

        ' Index of the grave whose cell contains point (x,y) in a
        ' panel of the given size, or -1. Mirrors the paint code.
        Public Function GraveAtPoint(graves As List(Of Grave),
                x As Integer, y As Integer,
                panelW As Integer, panelH As Integer) As Integer
            If graves.Count = 0 OrElse panelW <= 0 OrElse panelH <= 0 Then
                Return -1
            End If
            Dim rows As Integer, cols As Integer
            GridSize(graves, rows, cols)
            Dim cw = panelW \ cols, ch = panelH \ rows
            If cw <= 0 OrElse ch <= 0 Then Return -1
            Dim col = (x \ cw) + 1, row = (y \ ch) + 1
            If col > cols OrElse row > rows Then Return -1
            For i = 0 To graves.Count - 1
                Dim r As Integer, c As Integer
                GraveCell(graves, i, r, c)
                If r = row AndAlso c = col Then Return i
            Next
            Return -1
        End Function

        ' ---------------------------------------------------- CSV
        Public ReadOnly CsvColumns As String() =
            {"cemetery", "town", "state", "section", "lot_no",
             "owner_name", "deed_no", "deed_date", "price_paid",
             "grave_no", "row_no", "col_no", "status", "marker_type",
             "marker_condition", "photo_path", "first_name",
             "middle_name", "last_name", "maiden_name", "birth_date",
             "death_date", "burial_date", "veteran", "branch", "notes"}

        ' Tolerant heading map: case, spaces, underscores and common
        ' synonyms all land on the canonical column, so a file from
        ' a spreadsheet or another program still imports.
        Public Function CanonicalColumn(heading As String) As String
            Dim h = If(heading, "").Trim().ToLowerInvariant().
                Replace(" ", "").Replace("_", "").Replace("-", "").
                Replace(".", "").Replace("#", "no")
            Select Case h
                Case "cemetery", "cemeteryname", "grounds"
                    Return "cemetery"
                Case "town", "city"
                    Return "town"
                Case "state", "st"
                    Return "state"
                Case "section", "sectionname", "block", "area"
                    Return "section"
                Case "lotno", "lot", "lotnumber", "plot", "plotno"
                    Return "lot_no"
                Case "ownername", "owner", "lotowner", "purchaser"
                    Return "owner_name"
                Case "deedno", "deed", "deednumber"
                    Return "deed_no"
                Case "deeddate", "purchasedate", "saledate"
                    Return "deed_date"
                Case "pricepaid", "price", "amount", "cost"
                    Return "price_paid"
                Case "graveno", "grave", "gravenumber", "space",
                     "spaceno", "burialspace"
                    Return "grave_no"
                Case "rowno", "row"
                    Return "row_no"
                Case "colno", "col", "column", "columnno"
                    Return "col_no"
                Case "status", "gravestatus"
                    Return "status"
                Case "markertype", "marker", "stone", "headstone"
                    Return "marker_type"
                Case "markercondition", "condition", "stonecondition"
                    Return "marker_condition"
                Case "photopath", "photo", "picture"
                    Return "photo_path"
                Case "firstname", "first", "givenname"
                    Return "first_name"
                Case "middlename", "middle"
                    Return "middle_name"
                Case "lastname", "last", "surname", "familyname"
                    Return "last_name"
                Case "maidenname", "maiden"
                    Return "maiden_name"
                Case "birthdate", "born", "dob", "birth"
                    Return "birth_date"
                Case "deathdate", "died", "dod", "death"
                    Return "death_date"
                Case "burialdate", "buried", "intermentdate", "interred"
                    Return "burial_date"
                Case "veteran", "vet", "military"
                    Return "veteran"
                Case "branch", "service", "servicebranch"
                    Return "branch"
                Case "notes", "note", "comments", "comment", "remarks"
                    Return "notes"
                Case Else
                    Return ""
            End Select
        End Function

        Public Function DetectDelimiter(firstLine As String) As Char
            Dim best As Char = ","c, bestCount = -1
            For Each cand In New Char() {","c, ";"c,
                    ControlChars.Tab, "|"c}
                Dim n = 0
                Dim inQ = False
                For Each ch In If(firstLine, "")
                    If ch = """"c Then inQ = Not inQ
                    If Not inQ AndAlso ch = cand Then n += 1
                Next
                If n > bestCount Then bestCount = n : best = cand
            Next
            Return best
        End Function

        ' Full CSV reader: quoted fields, doubled quotes, embedded
        ' delimiters and newlines. Returns rows of raw fields.
        Public Function ParseCsv(text As String,
                delimiter As Char) As List(Of List(Of String))
            Dim rows As New List(Of List(Of String))()
            Dim row As New List(Of String)()
            Dim field As New StringBuilder()
            Dim inQuotes = False
            Dim t = If(text, "")
            Dim i = 0
            While i < t.Length
                Dim ch = t(i)
                If inQuotes Then
                    If ch = """"c Then
                        If i + 1 < t.Length AndAlso t(i + 1) = """"c Then
                            field.Append(""""c) : i += 1
                        Else
                            inQuotes = False
                        End If
                    Else
                        field.Append(ch)
                    End If
                ElseIf ch = """"c AndAlso field.Length = 0 Then
                    inQuotes = True
                ElseIf ch = delimiter Then
                    row.Add(field.ToString()) : field.Clear()
                ElseIf ch = ControlChars.Cr OrElse ch = ControlChars.Lf Then
                    If ch = ControlChars.Cr AndAlso i + 1 < t.Length AndAlso
                       t(i + 1) = ControlChars.Lf Then i += 1
                    row.Add(field.ToString()) : field.Clear()
                    rows.Add(row) : row = New List(Of String)()
                Else
                    field.Append(ch)
                End If
                i += 1
            End While
            If field.Length > 0 OrElse row.Count > 0 Then
                row.Add(field.ToString())
                rows.Add(row)
            End If
            ' Drop wholly blank rows.
            rows.RemoveAll(Function(r)
                               For Each f In r
                                   If f.Trim() <> "" Then Return False
                               Next
                               Return True
                           End Function)
            Return rows
        End Function

        Public Class CsvImportResult
            Public Property Rows As New List(Of FlatRow)()
            Public Property ErrorText As String = ""
            Public Property ColumnsFound As New List(Of String)()
            Public Property Skipped As Integer = 0
        End Class

        ' Parse flat CSV text into rows. A file with no recognisable
        ' headings, or headings but no data, gets a friendly error
        ' naming the columns PlotKeeper looks for - never a silent
        ' zero-row import.
        Public Function ParseFlatCsv(text As String) As CsvImportResult
            Dim res As New CsvImportResult()
            Dim clean = If(text, "").TrimStart(
                ChrW(&HFEFF), " "c, ControlChars.Cr, ControlChars.Lf)
            If clean.Trim() = "" Then
                res.ErrorText = "That file is empty. PlotKeeper " &
                    "expects a heading row naming columns such as: " &
                    String.Join(", ", CsvColumns) & "."
                Return res
            End If
            Dim firstLine = clean.Split(
                New Char() {ControlChars.Cr, ControlChars.Lf},
                StringSplitOptions.RemoveEmptyEntries)(0)
            Dim delim = DetectDelimiter(firstLine)
            Dim table = ParseCsv(clean, delim)
            If table.Count = 0 Then
                res.ErrorText = "No rows could be read from that file."
                Return res
            End If
            Dim map As New List(Of String)()
            For Each h In table(0)
                Dim c = CanonicalColumn(h)
                map.Add(c)
                If c <> "" AndAlso Not res.ColumnsFound.Contains(c) Then
                    res.ColumnsFound.Add(c)
                End If
            Next
            If res.ColumnsFound.Count = 0 Then
                res.ErrorText = "PlotKeeper could not recognise any " &
                    "column headings in that file. The first row " &
                    "should name columns such as: " &
                    String.Join(", ", CsvColumns) &
                    ". Headings it found: " &
                    String.Join(", ", table(0)) & "."
                Return res
            End If
            For r = 1 To table.Count - 1
                Dim fr As New FlatRow()
                Dim any = False
                For c = 0 To Math.Min(map.Count, table(r).Count) - 1
                    If map(c) = "" Then Continue For
                    Dim v = table(r)(c).Trim()
                    If v <> "" Then any = True
                    SetFlatField(fr, map(c), v)
                Next
                If any Then
                    res.Rows.Add(fr)
                Else
                    res.Skipped += 1
                End If
            Next
            If res.Rows.Count = 0 Then
                res.ErrorText = "That file has headings (" &
                    String.Join(", ", res.ColumnsFound) &
                    ") but no data rows under them, so nothing was " &
                    "imported. Add one row per grave/occupant below " &
                    "the heading row and try again."
            End If
            Return res
        End Function

        Public Sub SetFlatField(r As FlatRow, column As String,
                value As String)
            Select Case column
                Case "cemetery" : r.Cemetery = value
                Case "town" : r.Town = value
                Case "state" : r.State = value
                Case "section" : r.Section = value
                Case "lot_no" : r.LotNo = value
                Case "owner_name" : r.OwnerName = value
                Case "deed_no" : r.DeedNo = value
                Case "deed_date" : r.DeedDate = value
                Case "price_paid" : r.PricePaid = value
                Case "grave_no" : r.GraveNo = value
                Case "row_no" : r.RowNo = value
                Case "col_no" : r.ColNo = value
                Case "status" : r.Status = value
                Case "marker_type" : r.MarkerType = value
                Case "marker_condition" : r.MarkerCondition = value
                Case "photo_path" : r.PhotoPath = value
                Case "first_name" : r.FirstName = value
                Case "middle_name" : r.MiddleName = value
                Case "last_name" : r.LastName = value
                Case "maiden_name" : r.MaidenName = value
                Case "birth_date" : r.BirthDate = value
                Case "death_date" : r.DeathDate = value
                Case "burial_date" : r.BurialDate = value
                Case "veteran" : r.Veteran = value
                Case "branch" : r.Branch = value
                Case "notes" : r.Notes = value
            End Select
        End Sub

        Public Function GetFlatField(r As FlatRow,
                column As String) As String
            Select Case column
                Case "cemetery" : Return r.Cemetery
                Case "town" : Return r.Town
                Case "state" : Return r.State
                Case "section" : Return r.Section
                Case "lot_no" : Return r.LotNo
                Case "owner_name" : Return r.OwnerName
                Case "deed_no" : Return r.DeedNo
                Case "deed_date" : Return r.DeedDate
                Case "price_paid" : Return r.PricePaid
                Case "grave_no" : Return r.GraveNo
                Case "row_no" : Return r.RowNo
                Case "col_no" : Return r.ColNo
                Case "status" : Return r.Status
                Case "marker_type" : Return r.MarkerType
                Case "marker_condition" : Return r.MarkerCondition
                Case "photo_path" : Return r.PhotoPath
                Case "first_name" : Return r.FirstName
                Case "middle_name" : Return r.MiddleName
                Case "last_name" : Return r.LastName
                Case "maiden_name" : Return r.MaidenName
                Case "birth_date" : Return r.BirthDate
                Case "death_date" : Return r.DeathDate
                Case "burial_date" : Return r.BurialDate
                Case "veteran" : Return r.Veteran
                Case "branch" : Return r.Branch
                Case "notes" : Return r.Notes
                Case Else : Return ""
            End Select
        End Function

        Public Function CsvEscape(value As String) As String
            Dim v = If(value, "")
            If v.Contains(",") OrElse v.Contains("""") OrElse
               v.Contains(ControlChars.Lf) OrElse
               v.Contains(ControlChars.Cr) Then
                Return """" & v.Replace("""", """""") & """"
            End If
            Return v
        End Function

        Public Function FlatToCsv(rows As List(Of FlatRow)) As String
            Dim sb As New StringBuilder()
            sb.AppendLine(String.Join(",", CsvColumns))
            For Each r In rows
                Dim fields As New List(Of String)()
                For Each c In CsvColumns
                    fields.Add(CsvEscape(GetFlatField(r, c)))
                Next
                sb.AppendLine(String.Join(",", fields))
            Next
            Return sb.ToString()
        End Function

        ' ------------------------------------------------ reports
        Public Function ReportText(reportName As String,
                rows As List(Of FlatRow),
                generated As String) As String
            Dim sb As New StringBuilder()
            sb.AppendLine("PlotKeeper - " & reportName)
            sb.AppendLine("Generated " & generated &
                          "  (verify against the cemetery books)")
            sb.AppendLine(New String("="c, 64))
            Dim shown = 0
            Select Case reportName
                Case "Available graves"
                    For Each r In rows
                        If NormalizeStatus(r.Status) <> "Available" Then
                            Continue For
                        End If
                        sb.AppendLine(WhereText(r) &
                            If(r.OwnerName <> "",
                               "  Owner: " & r.OwnerName, ""))
                        shown += 1
                    Next
                Case "Veterans"
                    For Each r In rows
                        If Not ParseYesNo(r.Veteran) Then Continue For
                        sb.AppendLine(RowSummary(r) &
                            If(r.Branch <> "", "  " & r.Branch, ""))
                        shown += 1
                    Next
                Case "Markers needing attention"
                    For Each r In rows
                        If Not MarkerNeedsAttention(
                                r.MarkerCondition) Then Continue For
                        sb.AppendLine(WhereText(r) & "  " &
                            If(r.MarkerType <> "", r.MarkerType & ", ",
                               "") & r.MarkerCondition &
                            If(r.LastName <> "",
                               "  (" & r.FirstName & " " &
                               r.LastName & ")", ""))
                        shown += 1
                    Next
                Case "Lot owners"
                    Dim seen As New HashSet(Of String)(
                        StringComparer.OrdinalIgnoreCase)
                    For Each r In rows
                        If r.OwnerName.Trim() = "" Then Continue For
                        Dim key = r.Cemetery & "|" & r.Section & "|" &
                                  r.LotNo & "|" & r.OwnerName
                        If Not seen.Add(key) Then Continue For
                        sb.AppendLine(r.OwnerName & " - " &
                            WhereText(r, False) &
                            If(r.DeedNo <> "", "  Deed " & r.DeedNo, "") &
                            If(r.DeedDate <> "", " " & r.DeedDate, "") &
                            If(r.PricePaid <> "",
                               "  $" & r.PricePaid, ""))
                        shown += 1
                    Next
                Case Else ' All occupants
                    For Each r In rows
                        If r.FirstName.Trim() = "" AndAlso
                           r.LastName.Trim() = "" Then Continue For
                        Dim age = AgeText(r.BirthDate, r.DeathDate)
                        sb.AppendLine(RowSummary(r) &
                            If(age <> "", "  " & age, "") &
                            If(r.BurialDate <> "",
                               "  Buried " & r.BurialDate, ""))
                        shown += 1
                    Next
            End Select
            If shown = 0 Then sb.AppendLine("(none recorded)")
            sb.AppendLine(New String("-"c, 64))
            sb.AppendLine(shown & " record(s). PlotKeeper by Brett " &
                          "Bensley and Mark Bensley.")
            Return sb.ToString()
        End Function

        Public Function WhereText(r As FlatRow,
                Optional includeGrave As Boolean = True) As String
            Dim parts As New List(Of String)()
            If r.Cemetery <> "" Then parts.Add(r.Cemetery)
            If r.Section <> "" Then parts.Add(r.Section)
            If r.LotNo <> "" Then parts.Add("Lot " & r.LotNo)
            If includeGrave AndAlso r.GraveNo <> "" Then
                parts.Add("Grave " & r.GraveNo)
            End If
            If parts.Count = 0 Then Return "(location not recorded)"
            Return String.Join(", ", parts)
        End Function

        ' One printable label per grave (for marker/plot labels).
        Public Function LabelLines(r As FlatRow) As List(Of String)
            Dim lines As New List(Of String)()
            Dim occ As New Occupant With {
                .FirstName = r.FirstName, .MiddleName = r.MiddleName,
                .LastName = r.LastName, .MaidenName = r.MaidenName}
            If r.FirstName.Trim() <> "" OrElse
               r.LastName.Trim() <> "" Then
                lines.Add(FullName(occ))
            Else
                lines.Add("(" & NormalizeStatus(r.Status) & ")")
            End If
            If r.BirthDate <> "" OrElse r.DeathDate <> "" Then
                lines.Add(r.BirthDate & " - " & r.DeathDate)
            End If
            lines.Add(WhereText(r))
            If ParseYesNo(r.Veteran) Then
                lines.Add("Veteran" &
                    If(r.Branch <> "", " - " & r.Branch, ""))
            End If
            Return lines
        End Function

        ' ------------------------------------------- config/backup
        ' Plain PlotKeeper.cfg beside the exe: key=value lines,
        ' # comments. No .exe.config anywhere.
        Public Function ParseConfig(text As String) _
                As Dictionary(Of String, String)
            Dim d As New Dictionary(Of String, String)(
                StringComparer.OrdinalIgnoreCase)
            For Each raw In If(text, "").Split(
                    New Char() {ControlChars.Cr, ControlChars.Lf},
                    StringSplitOptions.RemoveEmptyEntries)
                Dim line = raw.Trim()
                If line = "" OrElse line.StartsWith("#") Then Continue For
                Dim eq = line.IndexOf("="c)
                If eq <= 0 Then Continue For
                d(line.Substring(0, eq).Trim()) =
                    line.Substring(eq + 1).Trim()
            Next
            Return d
        End Function

        Public Function ConfigText(dbPath As String) As String
            Dim sb As New StringBuilder()
            sb.AppendLine("# PlotKeeper settings - plain text, edit " &
                          "with Notepad if you like.")
            sb.AppendLine("# database= is the records file PlotKeeper " &
                          "opens at startup.")
            sb.AppendLine("# Leave it blank for plotkeeper.db beside " &
                          "the program.")
            sb.AppendLine("database=" & dbPath)
            Return sb.ToString()
        End Function

        ' plotkeeper-backup-2026-12-31-0815.db style dated name.
        Public Function BackupFileName(dbFileName As String,
                whenAt As DateTime) As String
            Dim base = dbFileName
            If base.ToLowerInvariant().EndsWith(".db") Then
                base = base.Substring(0, base.Length - 3)
            End If
            Return base & "-backup-" &
                whenAt.ToString("yyyy-MM-dd-HHmm",
                                CultureInfo.InvariantCulture) & ".db"
        End Function

        Public Function Today() As String
            Return DateTime.Now.ToString("yyyy-MM-dd",
                                         CultureInfo.InvariantCulture)
        End Function

    End Module

End Namespace
