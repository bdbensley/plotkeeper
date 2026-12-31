' PlotKeeper - Small Cemetery Records
' Copyright (c) 2026 Brett Bensley and Mark Bensley.
' See TERMS.txt: provided "as is", no warranty. Verify every
' record against the cemetery's own books before relying on it.
Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

Namespace PlotKeeper

    ' Behaviour only - every visible control is declared and placed
    ' in FMain.Designer.vb. All rules live in Logic.vb, all data
    ' access in Db.vb. Every error reaches the user as a friendly
    ' sentence; raw exceptions are never shown.
    Partial Public Class FMain

        Private _db As Db
        Private _isDemo As Boolean = False
        Private _loading As Boolean = False
        Private _mapGraves As New List(Of Grave)()
        Private _mapNames As New Dictionary(Of Integer, String)()
        Private _mapSelected As Integer = -1
        Private _printMode As String = "report"
        Private _printLines As New List(Of String)()
        Private _printIndex As Integer = 0
        Private _labelRows As New List(Of FlatRow)()
        Private _labelIndex As Integer = 0

        Public Sub New(args As String())
            InitializeComponent()
            Dim path As String
            If args.Length >= 1 AndAlso
               String.Equals(args(0), "demo",
                   StringComparison.OrdinalIgnoreCase) Then
                path = Program.DemoDbPath()
                _isDemo = True
            ElseIf args.Length >= 1 AndAlso args(0) <> "" Then
                path = args(0)
            Else
                path = Program.DefaultDbPath()
            End If
            OpenDatabase(path, _isDemo, False)
        End Sub

        ' -------------------------------------------------- helpers
        Private Sub Friendly(title As String, message As String)
            MessageBox.Show(Me, message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub

        Private Function Confirm(message As String) As Boolean
            Return MessageBox.Show(Me, message, "PlotKeeper",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) =
                DialogResult.Yes
        End Function

        Private Sub Fail(action As String, ex As Exception)
            Friendly("PlotKeeper",
                "Sorry - PlotKeeper could not " & action & ". " &
                "Your records file was not changed by this attempt. " &
                "Details for whoever helps you: " & ex.Message)
        End Sub

        Private Sub SetStatus()
            Dim kind = If(_isDemo, "DEMO records (fictional)",
                          "Real records")
            lblStatus.Text = kind & "  |  " & _db.DbPath & "  |  " &
                             _db.CountsSummary()
            Text = "PlotKeeper - Small Cemetery Records" &
                   If(_isDemo, "  [Demo]", "")
        End Sub

        Private Shared Function SelId(list As ListBox) As Integer
            Dim c = TryCast(list.SelectedItem, Cemetery)
            If c IsNot Nothing Then Return c.Id
            Dim s = TryCast(list.SelectedItem, SectionRec)
            If s IsNot Nothing Then Return s.Id
            Dim l = TryCast(list.SelectedItem, Lot)
            If l IsNot Nothing Then Return l.Id
            Dim g = TryCast(list.SelectedItem, Grave)
            If g IsNot Nothing Then Return g.Id
            Dim o = TryCast(list.SelectedItem, Occupant)
            If o IsNot Nothing Then Return o.Id
            Dim d = TryCast(list.SelectedItem, Deed)
            If d IsNot Nothing Then Return d.Id
            Return 0
        End Function

        Private Shared Function ComboId(combo As ComboBox) As Integer
            Dim s = TryCast(combo.SelectedItem, SectionRec)
            If s IsNot Nothing Then Return s.Id
            Dim l = TryCast(combo.SelectedItem, Lot)
            If l IsNot Nothing Then Return l.Id
            Dim g = TryCast(combo.SelectedItem, Grave)
            If g IsNot Nothing Then Return g.Id
            Return 0
        End Function

        Private Shared Sub SelectInList(list As ListBox, id As Integer)
            For i = 0 To list.Items.Count - 1
                Dim item = list.Items(i)
                Dim itemId = 0
                Dim c = TryCast(item, Cemetery)
                If c IsNot Nothing Then itemId = c.Id
                Dim s = TryCast(item, SectionRec)
                If s IsNot Nothing Then itemId = s.Id
                Dim l = TryCast(item, Lot)
                If l IsNot Nothing Then itemId = l.Id
                Dim g = TryCast(item, Grave)
                If g IsNot Nothing Then itemId = g.Id
                Dim o = TryCast(item, Occupant)
                If o IsNot Nothing Then itemId = o.Id
                Dim d = TryCast(item, Deed)
                If d IsNot Nothing Then itemId = d.Id
                If itemId = id AndAlso id <> 0 Then
                    list.SelectedIndex = i : Return
                End If
            Next
            If list.Items.Count > 0 Then list.SelectedIndex = 0
        End Sub

        Private Shared Sub SelectInCombo(combo As ComboBox, id As Integer)
            For i = 0 To combo.Items.Count - 1
                Dim item = combo.Items(i)
                Dim itemId = 0
                Dim s = TryCast(item, SectionRec)
                If s IsNot Nothing Then itemId = s.Id
                Dim l = TryCast(item, Lot)
                If l IsNot Nothing Then itemId = l.Id
                Dim g = TryCast(item, Grave)
                If g IsNot Nothing Then itemId = g.Id
                If itemId = id AndAlso id <> 0 Then
                    combo.SelectedIndex = i : Return
                End If
            Next
            If combo.Items.Count > 0 Then combo.SelectedIndex = 0
        End Sub

        ' --------------------------------------------- open / refresh
        Private Sub OpenDatabase(path As String, isDemo As Boolean,
                remember As Boolean)
            Try
                _db = New Db(path, AddressOf Provider.CreateConnection)
                _isDemo = isDemo
                If isDemo Then
                    Dim err = _db.SeedDemo()
                    ' "already has records" just means the demo file
                    ' was seeded on an earlier run - open it as-is.
                    If err <> "" AndAlso _db.Count("cemeteries") = 0 Then
                        Friendly("PlotKeeper demo", err)
                    End If
                End If
                If remember AndAlso Not isDemo Then
                    Program.SaveConfiguredDbPath(path)
                End If
                InitCombos()
                RefreshAll()
            Catch ex As Exception
                Fail("open that records file", ex)
            End Try
        End Sub

        Private Sub InitCombos()
            cboGraveStatus.Items.Clear()
            cboGraveStatus.Items.AddRange(Logic.Statuses)
            cboGraveStatus.SelectedItem = "Unknown"
            cboMarkerType.Items.Clear()
            cboMarkerType.Items.AddRange(Logic.MarkerTypes)
            cboMarkerCondition.Items.Clear()
            cboMarkerCondition.Items.AddRange(Logic.MarkerConditions)
            cboBranch.Items.Clear()
            cboBranch.Items.AddRange(Logic.Branches)
            cboSearchStatus.Items.Clear()
            cboSearchStatus.Items.Add("")
            cboSearchStatus.Items.AddRange(Logic.Statuses)
            cboSearchStatus.SelectedIndex = 0
            cboReport.Items.Clear()
            cboReport.Items.AddRange(Logic.ReportNames)
            cboReport.SelectedIndex = 0
        End Sub

        Private Sub RefreshAll()
            _loading = True
            Try
                Dim cemId = SelId(lstCemeteries)
                lstCemeteries.Items.Clear()
                For Each c In _db.ListCemeteries()
                    lstCemeteries.Items.Add(c)
                Next
                SelectInList(lstCemeteries, cemId)
                RefreshSections()
                Dim secId = ComboId(cboLotSection)
                Dim mapSecId = ComboId(cboMapSection)
                cboLotSection.Items.Clear()
                cboMapSection.Items.Clear()
                For Each s In _db.ListSections()
                    cboLotSection.Items.Add(s)
                    cboMapSection.Items.Add(s)
                Next
                SelectInCombo(cboLotSection, secId)
                SelectInCombo(cboMapSection, mapSecId)
                RefreshLots()
                RefreshMap()
                SetStatus()
            Finally
                _loading = False
            End Try
            ShowCemetery()
            ShowSection()
            ShowLot()
            ShowDeed()
            ShowGrave()
            ShowOccupant()
        End Sub

        Private Sub RefreshSections()
            Dim secId = SelId(lstSections)
            lstSections.Items.Clear()
            Dim cemId = SelId(lstCemeteries)
            If cemId > 0 Then
                For Each s In _db.ListSections(cemId)
                    lstSections.Items.Add(s)
                Next
            End If
            SelectInList(lstSections, secId)
        End Sub

        Private Sub RefreshLots()
            Dim lotId = SelId(lstLots)
            lstLots.Items.Clear()
            Dim secId = ComboId(cboLotSection)
            If secId > 0 Then
                For Each l In _db.ListLots(secId)
                    lstLots.Items.Add(l)
                Next
            End If
            SelectInList(lstLots, lotId)
            RefreshDeeds()
            Dim graveLotId = ComboId(cboGraveLot)
            cboGraveLot.Items.Clear()
            For Each l In _db.ListLots()
                cboGraveLot.Items.Add(l)
            Next
            SelectInCombo(cboGraveLot,
                          If(graveLotId > 0, graveLotId, SelId(lstLots)))
            RefreshGraves()
        End Sub

        Private Sub RefreshDeeds()
            Dim deedId = SelId(lstDeeds)
            lstDeeds.Items.Clear()
            Dim lotId = SelId(lstLots)
            If lotId > 0 Then
                For Each d In _db.ListDeeds(lotId)
                    lstDeeds.Items.Add(d)
                Next
            End If
            SelectInList(lstDeeds, deedId)
        End Sub

        Private Sub RefreshGraves()
            Dim graveId = SelId(lstGraves)
            lstGraves.Items.Clear()
            Dim lotId = ComboId(cboGraveLot)
            If lotId > 0 Then
                For Each g In _db.ListGraves(lotId)
                    lstGraves.Items.Add(g)
                Next
            End If
            SelectInList(lstGraves, graveId)
            Dim occGraveId = ComboId(cboOccGrave)
            cboOccGrave.Items.Clear()
            For Each g In _db.ListGraves()
                cboOccGrave.Items.Add(g)
            Next
            SelectInCombo(cboOccGrave,
                          If(occGraveId > 0, occGraveId,
                             SelId(lstGraves)))
            RefreshOccupants()
        End Sub

        Private Sub RefreshOccupants()
            Dim occId = SelId(lstOccupants)
            lstOccupants.Items.Clear()
            Dim graveId = ComboId(cboOccGrave)
            If graveId > 0 Then
                For Each o In _db.ListOccupants(graveId)
                    lstOccupants.Items.Add(o)
                Next
            End If
            SelectInList(lstOccupants, occId)
        End Sub

        ' ------------------------------------------------ show fields
        Private Sub ShowCemetery()
            Dim c = TryCast(lstCemeteries.SelectedItem, Cemetery)
            txtCemName.Text = If(c Is Nothing, "", c.Name)
            txtCemTown.Text = If(c Is Nothing, "", c.Town)
            txtCemState.Text = If(c Is Nothing, "", c.State)
            txtCemNotes.Text = If(c Is Nothing, "", c.Notes)
        End Sub

        Private Sub ShowSection()
            Dim s = TryCast(lstSections.SelectedItem, SectionRec)
            txtSecName.Text = If(s Is Nothing, "", s.Name)
            txtSecNotes.Text = If(s Is Nothing, "", s.Notes)
        End Sub

        Private Sub ShowLot()
            Dim l = TryCast(lstLots.SelectedItem, Lot)
            txtLotNo.Text = If(l Is Nothing, "", l.LotNo)
            txtLotOwner.Text = If(l Is Nothing, "", l.OwnerName)
            txtLotDeedNo.Text = If(l Is Nothing, "", l.DeedNo)
            txtLotDeedDate.Text = If(l Is Nothing, "", l.DeedDate)
            txtLotPrice.Text = If(l Is Nothing, "",
                                  Logic.MoneyText(l.PricePaid))
            txtLotNotes.Text = If(l Is Nothing, "", l.Notes)
        End Sub

        Private Sub ShowDeed()
            Dim d = TryCast(lstDeeds.SelectedItem, Deed)
            txtDeedOwner.Text = If(d Is Nothing, "", d.OwnerName)
            txtDeedNo.Text = If(d Is Nothing, "", d.DeedNo)
            txtDeedDate.Text = If(d Is Nothing, "", d.DeedDate)
            txtDeedPrice.Text = If(d Is Nothing, "",
                                   Logic.MoneyText(d.PricePaid))
            txtDeedNotes.Text = If(d Is Nothing, "", d.Notes)
        End Sub

        Private Sub ShowGrave()
            Dim g = TryCast(lstGraves.SelectedItem, Grave)
            txtGraveNo.Text = If(g Is Nothing, "", g.GraveNo)
            txtGraveRow.Text = If(g Is Nothing OrElse g.RowNo = 0, "",
                                  g.RowNo.ToString())
            txtGraveCol.Text = If(g Is Nothing OrElse g.ColNo = 0, "",
                                  g.ColNo.ToString())
            cboGraveStatus.SelectedItem =
                If(g Is Nothing, "Unknown", g.Status)
            cboMarkerType.Text = If(g Is Nothing, "", g.MarkerType)
            cboMarkerCondition.Text =
                If(g Is Nothing, "", g.MarkerCondition)
            txtPhotoPath.Text = If(g Is Nothing, "", g.PhotoPath)
            txtGraveNotes.Text = If(g Is Nothing, "", g.Notes)
        End Sub

        Private Sub ShowOccupant()
            Dim o = TryCast(lstOccupants.SelectedItem, Occupant)
            txtFirstName.Text = If(o Is Nothing, "", o.FirstName)
            txtMiddleName.Text = If(o Is Nothing, "", o.MiddleName)
            txtLastName.Text = If(o Is Nothing, "", o.LastName)
            txtMaidenName.Text = If(o Is Nothing, "", o.MaidenName)
            txtBirthDate.Text = If(o Is Nothing, "", o.BirthDate)
            txtDeathDate.Text = If(o Is Nothing, "", o.DeathDate)
            txtBurialDate.Text = If(o Is Nothing, "", o.BurialDate)
            chkVeteran.Checked = o IsNot Nothing AndAlso o.Veteran
            cboBranch.Text = If(o Is Nothing, "", o.Branch)
            txtOccNotes.Text = If(o Is Nothing, "", o.Notes)
            UpdateAge()
        End Sub

        Private Sub UpdateAge()
            Dim age = Logic.AgeText(txtBirthDate.Text, txtDeathDate.Text)
            lblAge.Text = If(age = "", "", "Age at death: " & age)
        End Sub

        ' --------------------------------------------- selection events
        Private Sub lstCemeteries_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles lstCemeteries.SelectedIndexChanged
            If _loading Then Return
            RefreshSections() : ShowCemetery() : ShowSection()
        End Sub

        Private Sub lstSections_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles lstSections.SelectedIndexChanged
            If _loading Then Return
            ShowSection()
        End Sub

        Private Sub cboLotSection_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles cboLotSection.SelectedIndexChanged
            If _loading Then Return
            RefreshLots() : ShowLot() : ShowDeed() : ShowGrave()
            ShowOccupant()
        End Sub

        Private Sub lstLots_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles lstLots.SelectedIndexChanged
            If _loading Then Return
            RefreshDeeds() : ShowLot() : ShowDeed()
            SelectInCombo(cboGraveLot, SelId(lstLots))
            RefreshGraves() : ShowGrave() : ShowOccupant()
        End Sub

        Private Sub lstDeeds_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles lstDeeds.SelectedIndexChanged
            If _loading Then Return
            ShowDeed()
        End Sub

        Private Sub cboGraveLot_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles cboGraveLot.SelectedIndexChanged
            If _loading Then Return
            RefreshGraves() : ShowGrave() : ShowOccupant()
        End Sub

        Private Sub lstGraves_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles lstGraves.SelectedIndexChanged
            If _loading Then Return
            ShowGrave()
            SelectInCombo(cboOccGrave, SelId(lstGraves))
            RefreshOccupants() : ShowOccupant()
        End Sub

        Private Sub cboOccGrave_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles cboOccGrave.SelectedIndexChanged
            If _loading Then Return
            RefreshOccupants() : ShowOccupant()
        End Sub

        Private Sub lstOccupants_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles lstOccupants.SelectedIndexChanged
            If _loading Then Return
            ShowOccupant()
        End Sub

        Private Sub DateBoxes_TextChanged(sender As Object,
                e As EventArgs) Handles txtBirthDate.TextChanged,
                txtDeathDate.TextChanged
            UpdateAge()
        End Sub

        ' ------------------------------------------------ cemeteries
        Private Sub btnCemNew_Click(sender As Object, e As EventArgs) _
                Handles btnCemNew.Click
            lstCemeteries.SelectedIndex = -1
            txtCemName.Text = "" : txtCemTown.Text = ""
            txtCemState.Text = "" : txtCemNotes.Text = ""
            txtCemName.Focus()
        End Sub

        Private Sub btnCemSave_Click(sender As Object, e As EventArgs) _
                Handles btnCemSave.Click
            Try
                If txtCemName.Text.Trim() = "" Then
                    Friendly("PlotKeeper",
                        "Please give the cemetery a name first.")
                    txtCemName.Focus() : Return
                End If
                Dim c As New Cemetery With {
                    .Id = SelId(lstCemeteries),
                    .Name = txtCemName.Text, .Town = txtCemTown.Text,
                    .State = txtCemState.Text, .Notes = txtCemNotes.Text}
                _db.SaveCemetery(c)
                RefreshAll()
                SelectInList(lstCemeteries, c.Id)
                RefreshSections() : ShowCemetery() : ShowSection()
                SetStatus()
            Catch ex As Exception
                Fail("save that cemetery", ex)
            End Try
        End Sub

        Private Sub btnCemDelete_Click(sender As Object,
                e As EventArgs) Handles btnCemDelete.Click
            Dim c = TryCast(lstCemeteries.SelectedItem, Cemetery)
            If c Is Nothing Then
                Friendly("PlotKeeper", "Pick a cemetery to delete first.")
                Return
            End If
            If Not Confirm("Delete " & c.Name & " and everything in " &
                    "it - sections, lots, graves, occupants and " &
                    "deeds? This cannot be undone (a backup is the " &
                    "only way back).") Then Return
            Try
                _db.DeleteCemetery(c.Id)
                RefreshAll()
            Catch ex As Exception
                Fail("delete that cemetery", ex)
            End Try
        End Sub

        Private Sub btnSecNew_Click(sender As Object, e As EventArgs) _
                Handles btnSecNew.Click
            lstSections.SelectedIndex = -1
            txtSecName.Text = "" : txtSecNotes.Text = ""
            txtSecName.Focus()
        End Sub

        Private Sub btnSecSave_Click(sender As Object, e As EventArgs) _
                Handles btnSecSave.Click
            Try
                Dim cemId = SelId(lstCemeteries)
                If cemId = 0 Then
                    Friendly("PlotKeeper",
                        "Pick (or save) a cemetery first, then add " &
                        "its sections.")
                    Return
                End If
                If txtSecName.Text.Trim() = "" Then
                    Friendly("PlotKeeper",
                        "Please give the section a name first.")
                    txtSecName.Focus() : Return
                End If
                Dim s As New SectionRec With {
                    .Id = SelId(lstSections), .CemeteryId = cemId,
                    .Name = txtSecName.Text, .Notes = txtSecNotes.Text}
                _db.SaveSection(s)
                RefreshAll()
                SelectInList(lstSections, s.Id) : ShowSection()
            Catch ex As Exception
                Fail("save that section", ex)
            End Try
        End Sub

        Private Sub btnSecDelete_Click(sender As Object,
                e As EventArgs) Handles btnSecDelete.Click
            Dim s = TryCast(lstSections.SelectedItem, SectionRec)
            If s Is Nothing Then
                Friendly("PlotKeeper", "Pick a section to delete first.")
                Return
            End If
            If Not Confirm("Delete section " & s.Name & " and its " &
                    "lots, graves, occupants and deeds? This cannot " &
                    "be undone.") Then Return
            Try
                _db.DeleteSection(s.Id)
                RefreshAll()
            Catch ex As Exception
                Fail("delete that section", ex)
            End Try
        End Sub

        ' ------------------------------------------------ lots/deeds
        Private Function ReadPrice(box As TextBox, label As String,
                ByRef value As Double) As Boolean
            If Logic.ParseMoney(box.Text, value) Then Return True
            Friendly("PlotKeeper", label & " """ & box.Text &
                """ is not an amount PlotKeeper understands. " &
                "Type it like 250 or 250.00, or leave it blank.")
            box.Focus()
            Return False
        End Function

        Private Function CheckDate(box As TextBox,
                label As String) As Boolean
            Dim err = Logic.ValidatePartialDate(box.Text, label)
            If err = "" Then Return True
            Friendly("PlotKeeper", err)
            box.Focus()
            Return False
        End Function

        Private Sub btnLotNew_Click(sender As Object, e As EventArgs) _
                Handles btnLotNew.Click
            lstLots.SelectedIndex = -1
            txtLotNo.Text = "" : txtLotOwner.Text = ""
            txtLotDeedNo.Text = "" : txtLotDeedDate.Text = ""
            txtLotPrice.Text = "" : txtLotNotes.Text = ""
            txtLotNo.Focus()
        End Sub

        Private Sub btnLotSave_Click(sender As Object, e As EventArgs) _
                Handles btnLotSave.Click
            Try
                Dim secId = ComboId(cboLotSection)
                If secId = 0 Then
                    Friendly("PlotKeeper",
                        "Add a cemetery and a section first (first " &
                        "tab), then lots can be added here.")
                    Return
                End If
                If txtLotNo.Text.Trim() = "" Then
                    Friendly("PlotKeeper",
                        "Please give the lot a number first.")
                    txtLotNo.Focus() : Return
                End If
                If Not CheckDate(txtLotDeedDate, "Deed date") Then Return
                Dim price As Double
                If Not ReadPrice(txtLotPrice, "Price paid", price) Then
                    Return
                End If
                Dim l As New Lot With {.Id = SelId(lstLots),
                    .SectionId = secId, .LotNo = txtLotNo.Text,
                    .OwnerName = txtLotOwner.Text,
                    .DeedNo = txtLotDeedNo.Text,
                    .DeedDate = txtLotDeedDate.Text,
                    .PricePaid = price, .Notes = txtLotNotes.Text}
                Dim warn = Logic.DuplicateLotWarning(l,
                               _db.ListLots(secId))
                If warn <> "" AndAlso Not Confirm(warn) Then Return
                _db.SaveLot(l)
                RefreshAll()
                SelectInList(lstLots, l.Id)
                RefreshDeeds() : ShowLot() : ShowDeed()
            Catch ex As Exception
                Fail("save that lot", ex)
            End Try
        End Sub

        Private Sub btnLotDelete_Click(sender As Object,
                e As EventArgs) Handles btnLotDelete.Click
            Dim l = TryCast(lstLots.SelectedItem, Lot)
            If l Is Nothing Then
                Friendly("PlotKeeper", "Pick a lot to delete first.")
                Return
            End If
            If Not Confirm("Delete " & l.ToString() & " with its " &
                    "graves, occupants and deeds? This cannot be " &
                    "undone.") Then Return
            Try
                _db.DeleteLot(l.Id)
                RefreshAll()
            Catch ex As Exception
                Fail("delete that lot", ex)
            End Try
        End Sub

        Private Sub btnDeedNew_Click(sender As Object, e As EventArgs) _
                Handles btnDeedNew.Click
            lstDeeds.SelectedIndex = -1
            txtDeedOwner.Text = "" : txtDeedNo.Text = ""
            txtDeedDate.Text = "" : txtDeedPrice.Text = ""
            txtDeedNotes.Text = ""
            txtDeedOwner.Focus()
        End Sub

        Private Sub btnDeedSave_Click(sender As Object,
                e As EventArgs) Handles btnDeedSave.Click
            Try
                Dim lotId = SelId(lstLots)
                If lotId = 0 Then
                    Friendly("PlotKeeper",
                        "Pick (or save) a lot first; deeds belong " &
                        "to a lot.")
                    Return
                End If
                If txtDeedOwner.Text.Trim() = "" AndAlso
                   txtDeedNo.Text.Trim() = "" Then
                    Friendly("PlotKeeper",
                        "Please give the deed an owner name or a " &
                        "deed number first.")
                    txtDeedOwner.Focus() : Return
                End If
                If Not CheckDate(txtDeedDate, "Deed date") Then Return
                Dim price As Double
                If Not ReadPrice(txtDeedPrice, "Price paid", price) Then
                    Return
                End If
                Dim d As New Deed With {.Id = SelId(lstDeeds),
                    .LotId = lotId, .OwnerName = txtDeedOwner.Text,
                    .DeedNo = txtDeedNo.Text,
                    .DeedDate = txtDeedDate.Text, .PricePaid = price,
                    .Notes = txtDeedNotes.Text}
                _db.SaveDeed(d)
                RefreshDeeds()
                SelectInList(lstDeeds, d.Id) : ShowDeed() : SetStatus()
            Catch ex As Exception
                Fail("save that deed", ex)
            End Try
        End Sub

        Private Sub btnDeedDelete_Click(sender As Object,
                e As EventArgs) Handles btnDeedDelete.Click
            Dim d = TryCast(lstDeeds.SelectedItem, Deed)
            If d Is Nothing Then
                Friendly("PlotKeeper", "Pick a deed to delete first.")
                Return
            End If
            If Not Confirm("Delete deed " & d.ToString() &
                    "? This cannot be undone.") Then Return
            Try
                _db.DeleteDeed(d.Id)
                RefreshDeeds() : ShowDeed() : SetStatus()
            Catch ex As Exception
                Fail("delete that deed", ex)
            End Try
        End Sub

        ' ------------------------------------------------ graves
        Private Sub btnGraveNew_Click(sender As Object,
                e As EventArgs) Handles btnGraveNew.Click
            lstGraves.SelectedIndex = -1
            txtGraveNo.Text = "" : txtGraveRow.Text = ""
            txtGraveCol.Text = ""
            cboGraveStatus.SelectedItem = "Unknown"
            cboMarkerType.Text = "" : cboMarkerCondition.Text = ""
            txtPhotoPath.Text = "" : txtGraveNotes.Text = ""
            txtGraveNo.Focus()
        End Sub

        Private Function ReadWholeNumber(box As TextBox,
                label As String, ByRef value As Integer) As Boolean
            value = 0
            Dim t = box.Text.Trim()
            If t = "" Then Return True
            If Integer.TryParse(t, value) AndAlso value >= 0 Then
                Return True
            End If
            Friendly("PlotKeeper", label & " """ & t &
                """ should be a whole number (1, 2, 3...), or blank.")
            box.Focus()
            Return False
        End Function

        Private Sub btnGraveSave_Click(sender As Object,
                e As EventArgs) Handles btnGraveSave.Click
            Try
                Dim lotId = ComboId(cboGraveLot)
                If lotId = 0 Then
                    Friendly("PlotKeeper",
                        "Add a lot first (Lots & Deeds tab); graves " &
                        "belong to a lot.")
                    Return
                End If
                If txtGraveNo.Text.Trim() = "" Then
                    Friendly("PlotKeeper",
                        "Please give the grave a number first.")
                    txtGraveNo.Focus() : Return
                End If
                Dim rowNo As Integer, colNo As Integer
                If Not ReadWholeNumber(txtGraveRow, "Map row",
                                       rowNo) Then Return
                If Not ReadWholeNumber(txtGraveCol, "Map column",
                                       colNo) Then Return
                Dim g As New Grave With {.Id = SelId(lstGraves),
                    .LotId = lotId, .GraveNo = txtGraveNo.Text,
                    .RowNo = rowNo, .ColNo = colNo,
                    .Status = CStr(cboGraveStatus.SelectedItem),
                    .MarkerType = cboMarkerType.Text,
                    .MarkerCondition = cboMarkerCondition.Text,
                    .PhotoPath = txtPhotoPath.Text,
                    .Notes = txtGraveNotes.Text}
                Dim warn = Logic.DuplicateGraveWarning(g,
                               _db.ListGraves(lotId))
                If warn <> "" AndAlso Not Confirm(warn) Then Return
                _db.SaveGrave(g)
                RefreshAll()
                SelectInCombo(cboGraveLot, lotId)
                RefreshGraves()
                SelectInList(lstGraves, g.Id) : ShowGrave()
                SelectInCombo(cboOccGrave, g.Id)
                RefreshOccupants() : ShowOccupant()
            Catch ex As Exception
                Fail("save that grave", ex)
            End Try
        End Sub

        Private Sub btnGraveDelete_Click(sender As Object,
                e As EventArgs) Handles btnGraveDelete.Click
            Dim g = TryCast(lstGraves.SelectedItem, Grave)
            If g Is Nothing Then
                Friendly("PlotKeeper", "Pick a grave to delete first.")
                Return
            End If
            If Not Confirm("Delete " & g.ToString() & " and its " &
                    "occupants? This cannot be undone.") Then Return
            Try
                _db.DeleteGrave(g.Id)
                RefreshAll()
            Catch ex As Exception
                Fail("delete that grave", ex)
            End Try
        End Sub

        Private Sub btnPhotoBrowse_Click(sender As Object,
                e As EventArgs) Handles btnPhotoBrowse.Click
            Using dlg As New OpenFileDialog()
                dlg.Title = "Choose the marker photo"
                dlg.Filter = "Photos|*.jpg;*.jpeg;*.png;*.bmp|" &
                             "All files|*.*"
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    txtPhotoPath.Text = dlg.FileName
                End If
            End Using
        End Sub

        ' ------------------------------------------------ occupants
        Private Sub btnOccNew_Click(sender As Object, e As EventArgs) _
                Handles btnOccNew.Click
            lstOccupants.SelectedIndex = -1
            txtFirstName.Text = "" : txtMiddleName.Text = ""
            txtLastName.Text = "" : txtMaidenName.Text = ""
            txtBirthDate.Text = "" : txtDeathDate.Text = ""
            txtBurialDate.Text = "" : chkVeteran.Checked = False
            cboBranch.Text = "" : txtOccNotes.Text = ""
            UpdateAge()
            txtFirstName.Focus()
        End Sub

        Private Sub btnOccSave_Click(sender As Object, e As EventArgs) _
                Handles btnOccSave.Click
            Try
                Dim graveId = ComboId(cboOccGrave)
                If graveId = 0 Then
                    Friendly("PlotKeeper",
                        "Add a grave first (Graves tab); occupants " &
                        "belong to a grave.")
                    Return
                End If
                If txtFirstName.Text.Trim() = "" AndAlso
                   txtLastName.Text.Trim() = "" Then
                    Friendly("PlotKeeper",
                        "Please give the occupant at least a first " &
                        "or last name.")
                    txtFirstName.Focus() : Return
                End If
                If Not CheckDate(txtBirthDate, "Birth date") Then Return
                If Not CheckDate(txtDeathDate, "Death date") Then Return
                If Not CheckDate(txtBurialDate, "Burial date") Then
                    Return
                End If
                Dim order = Logic.DateOrderError(txtBirthDate.Text,
                    txtDeathDate.Text, "birth date", "death date")
                If order <> "" Then
                    Friendly("PlotKeeper", order) : Return
                End If
                order = Logic.DateOrderError(txtDeathDate.Text,
                    txtBurialDate.Text, "death date", "burial date")
                If order <> "" AndAlso Not Confirm(order &
                        " Save anyway? (Reburials and late " &
                        "recordings do happen.)") Then Return
                Dim o As New Occupant With {.Id = SelId(lstOccupants),
                    .GraveId = graveId,
                    .FirstName = txtFirstName.Text,
                    .MiddleName = txtMiddleName.Text,
                    .LastName = txtLastName.Text,
                    .MaidenName = txtMaidenName.Text,
                    .BirthDate = txtBirthDate.Text,
                    .DeathDate = txtDeathDate.Text,
                    .BurialDate = txtBurialDate.Text,
                    .Veteran = chkVeteran.Checked,
                    .Branch = cboBranch.Text,
                    .Notes = txtOccNotes.Text}
                Dim warn = Logic.DuplicateOccupantWarning(o,
                               _db.ListOccupants())
                If warn <> "" AndAlso Not Confirm(warn) Then Return
                _db.SaveOccupant(o)
                RefreshOccupants()
                SelectInList(lstOccupants, o.Id) : ShowOccupant()
                RefreshMap() : SetStatus()
            Catch ex As Exception
                Fail("save that occupant", ex)
            End Try
        End Sub

        Private Sub btnOccDelete_Click(sender As Object,
                e As EventArgs) Handles btnOccDelete.Click
            Dim o = TryCast(lstOccupants.SelectedItem, Occupant)
            If o Is Nothing Then
                Friendly("PlotKeeper",
                    "Pick an occupant to delete first.")
                Return
            End If
            If Not Confirm("Delete occupant " & o.ToString() &
                    "? This cannot be undone.") Then Return
            Try
                _db.DeleteOccupant(o.Id)
                RefreshOccupants() : ShowOccupant()
                RefreshMap() : SetStatus()
            Catch ex As Exception
                Fail("delete that occupant", ex)
            End Try
        End Sub

        ' ------------------------------------------------ search
        Private Sub btnSearch_Click(sender As Object, e As EventArgs) _
                Handles btnSearch.Click
            Try
                Dim status = If(cboSearchStatus.SelectedItem Is Nothing,
                                "", CStr(cboSearchStatus.SelectedItem))
                Dim found = Logic.SearchRows(_db.FlatRows(),
                    txtSearchName.Text, txtSearchDate.Text,
                    txtSearchLot.Text, chkSearchVeteran.Checked, status)
                lstSearchResults.Items.Clear()
                For Each r In found
                    lstSearchResults.Items.Add(Logic.RowSummary(r))
                Next
                lblSearchCount.Text = found.Count & " match(es)."
                If found.Count = 0 Then
                    lblSearchCount.Text &= " Try fewer boxes, or " &
                        "check the spelling."
                End If
            Catch ex As Exception
                Fail("search the records", ex)
            End Try
        End Sub

        Private Sub btnSearchAll_Click(sender As Object,
                e As EventArgs) Handles btnSearchAll.Click
            txtSearchName.Text = "" : txtSearchDate.Text = ""
            txtSearchLot.Text = "" : chkSearchVeteran.Checked = False
            cboSearchStatus.SelectedIndex = 0
            btnSearch_Click(sender, e)
        End Sub

        ' ------------------------------------------------ map
        Private Sub cboMapSection_SelectedIndexChanged(
                sender As Object, e As EventArgs) _
                Handles cboMapSection.SelectedIndexChanged
            If _loading Then Return
            RefreshMap()
        End Sub

        Private Sub RefreshMap()
            Dim secId = ComboId(cboMapSection)
            _mapGraves = If(secId > 0,
                            _db.ListGraves(0, secId),
                            New List(Of Grave)())
            _mapNames.Clear()
            For Each o In _db.ListOccupants()
                If Not _mapNames.ContainsKey(o.GraveId) Then
                    _mapNames(o.GraveId) = o.LastName
                End If
            Next
            _mapSelected = -1
            lblMapInfo.Text = If(_mapGraves.Count = 0,
                "No graves in this section yet. Add lots and graves, " &
                "give them map rows/columns, and they will draw here.",
                _mapGraves.Count & " grave(s) in this section. " &
                "Click a grave to select it.")
            pnlMap.Invalidate()
        End Sub

        Private Shared Function StatusColor(status As String) As Color
            Select Case Logic.NormalizeStatus(status)
                Case "Occupied" : Return Color.LightCoral
                Case "Reserved" : Return Color.Khaki
                Case "Available" : Return Color.LightGreen
                Case Else : Return Color.LightGray
            End Select
        End Function

        Private Sub pnlMap_Paint(sender As Object,
                e As PaintEventArgs) Handles pnlMap.Paint
            Dim g = e.Graphics
            g.Clear(Color.White)
            If _mapGraves.Count = 0 Then
                Using f As New Font("Segoe UI", 12.0!)
                    g.DrawString("No graves to draw in this section.",
                        f, Brushes.Gray, 16, 16)
                End Using
                Return
            End If
            Dim rows As Integer, cols As Integer
            Logic.GridSize(_mapGraves, rows, cols)
            Dim cw = pnlMap.ClientSize.Width \ cols
            Dim ch = pnlMap.ClientSize.Height \ rows
            Using f As New Font("Segoe UI", 9.0!)
                Using fb As New Font("Segoe UI", 9.0!, FontStyle.Bold)
                    For i = 0 To _mapGraves.Count - 1
                        Dim grave = _mapGraves(i)
                        Dim r As Integer, c As Integer
                        Logic.GraveCell(_mapGraves, i, r, c)
                        Dim rect As New Rectangle((c - 1) * cw + 2,
                            (r - 1) * ch + 2,
                            Math.Max(8, cw - 4), Math.Max(8, ch - 4))
                        Using brush As New SolidBrush(
                                StatusColor(grave.Status))
                            g.FillRectangle(brush, rect)
                        End Using
                        Using pen As New Pen(
                                If(i = _mapSelected, Color.Blue,
                                   Color.DimGray),
                                If(i = _mapSelected, 3.0!, 1.0!))
                            g.DrawRectangle(pen, rect)
                        End Using
                        Dim name As String = ""
                        _mapNames.TryGetValue(grave.Id, name)
                        Dim line1 = "Lot " & grave.LotNo & " #" &
                                    grave.GraveNo
                        g.DrawString(line1, fb, Brushes.Black,
                                     rect.X + 4, rect.Y + 3)
                        If name <> "" AndAlso rect.Height > 34 Then
                            g.DrawString(name, f, Brushes.Black,
                                         rect.X + 4, rect.Y + 20)
                        End If
                        If rect.Height > 50 Then
                            g.DrawString(grave.Status, f, Brushes.Black,
                                         rect.X + 4, rect.Y + 37)
                        End If
                    Next
                End Using
            End Using
        End Sub

        Private Sub pnlMap_MouseClick(sender As Object,
                e As MouseEventArgs) Handles pnlMap.MouseClick
            Dim idx = Logic.GraveAtPoint(_mapGraves, e.X, e.Y,
                pnlMap.ClientSize.Width, pnlMap.ClientSize.Height)
            _mapSelected = idx
            pnlMap.Invalidate()
            If idx < 0 Then
                lblMapInfo.Text = "That spot has no grave recorded. " &
                    "Click a coloured grave to select it."
                Return
            End If
            Dim grave = _mapGraves(idx)
            Dim name As String = ""
            _mapNames.TryGetValue(grave.Id, name)
            lblMapInfo.Text = "Selected: " & grave.CemeteryName &
                ", " & grave.SectionName & ", Lot " & grave.LotNo &
                ", Grave " & grave.GraveNo & " [" & grave.Status &
                "]" & If(name <> "", " - " & name, "") &
                If(grave.MarkerType <> "",
                   "  Marker: " & grave.MarkerType &
                   If(grave.MarkerCondition <> "",
                      " (" & grave.MarkerCondition & ")", ""), "") &
                ". It is also selected on the Graves tab."
            SelectInCombo(cboGraveLot, grave.LotId)
            RefreshGraves()
            SelectInList(lstGraves, grave.Id)
            ShowGrave()
            SelectInCombo(cboOccGrave, grave.Id)
            RefreshOccupants() : ShowOccupant()
        End Sub

        Private Sub pnlMap_Resize(sender As Object, e As EventArgs) _
                Handles pnlMap.Resize
            pnlMap.Invalidate()
        End Sub

        ' ------------------------------------------------ reports/print
        Private Function CurrentReport() As String
            Dim name = If(cboReport.SelectedItem Is Nothing,
                          "All occupants",
                          CStr(cboReport.SelectedItem))
            Return Logic.ReportText(name, _db.FlatRows(),
                DateTime.Now.ToString("yyyy-MM-dd HH:mm"))
        End Function

        Private Sub btnReportGen_Click(sender As Object,
                e As EventArgs) Handles btnReportGen.Click
            Try
                txtReport.Text = CurrentReport()
            Catch ex As Exception
                Fail("make that report", ex)
            End Try
        End Sub

        Private Sub btnReportExport_Click(sender As Object,
                e As EventArgs) Handles btnReportExport.Click
            Try
                If txtReport.Text.Trim() = "" Then
                    txtReport.Text = CurrentReport()
                End If
                Using dlg As New SaveFileDialog()
                    dlg.Title = "Export report as text"
                    dlg.Filter = "Text files|*.txt|All files|*.*"
                    dlg.FileName = "plotkeeper-report.txt"
                    If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                    File.WriteAllText(dlg.FileName, txtReport.Text,
                                      Encoding.UTF8)
                    Friendly("PlotKeeper",
                        "Report written to " & dlg.FileName & ".")
                End Using
            Catch ex As Exception
                Fail("export that report", ex)
            End Try
        End Sub

        Private Sub StartPrint(mode As String, preview As Boolean)
            Try
                _printMode = mode
                If mode = "labels" Then
                    _labelRows = _db.FlatRows()
                    If _labelRows.Count = 0 Then
                        Friendly("PlotKeeper",
                            "There are no graves yet, so there are " &
                            "no labels to print.")
                        Return
                    End If
                    _labelIndex = 0
                Else
                    If txtReport.Text.Trim() = "" Then
                        txtReport.Text = CurrentReport()
                    End If
                    _printLines = New List(Of String)(
                        txtReport.Text.Replace(vbCrLf, vbLf).
                            Split(ControlChars.Lf))
                    _printIndex = 0
                End If
                Using doc As New PrintDocument()
                    doc.DocumentName = If(mode = "labels",
                        "PlotKeeper grave labels", "PlotKeeper report")
                    AddHandler doc.PrintPage, AddressOf PrintPageHandler
                    If preview Then
                        Using dlg As New PrintPreviewDialog()
                            dlg.Document = doc
                            dlg.Width = 900 : dlg.Height = 700
                            dlg.ShowDialog(Me)
                        End Using
                    Else
                        Using dlg As New PrintDialog()
                            dlg.Document = doc
                            If dlg.ShowDialog(Me) = DialogResult.OK Then
                                doc.Print()
                            End If
                        End Using
                    End If
                End Using
            Catch ex As Exception
                Fail("print", ex)
            End Try
        End Sub

        Private Sub PrintPageHandler(sender As Object,
                e As PrintPageEventArgs)
            Dim g = e.Graphics
            Dim bounds = e.MarginBounds
            If _printMode = "labels" Then
                ' Two columns of labels, flowing down the page.
                Dim colW = bounds.Width \ 2
                Dim labelH = 110
                Dim x = bounds.X, y = bounds.Y
                Using f As New Font("Segoe UI", 11.0!)
                    Using fb As New Font("Segoe UI", 12.0!,
                                         FontStyle.Bold)
                        While _labelIndex < _labelRows.Count
                            If y + labelH > bounds.Bottom Then
                                e.HasMorePages = True
                                Return
                            End If
                            Dim lines = Logic.LabelLines(
                                _labelRows(_labelIndex))
                            g.DrawRectangle(Pens.Gray, x, y,
                                            colW - 10, labelH - 10)
                            Dim ly = y + 8
                            For i = 0 To lines.Count - 1
                                g.DrawString(lines(i),
                                    If(i = 0, fb, f), Brushes.Black,
                                    x + 10, ly)
                                ly += 20
                            Next
                            _labelIndex += 1
                            If x = bounds.X Then
                                x += colW
                            Else
                                x = bounds.X : y += labelH
                            End If
                        End While
                    End Using
                End Using
                e.HasMorePages = False
                Return
            End If
            Using f As New Font("Consolas", 10.0!)
                Dim lineH = f.GetHeight(g) + 2
                Dim y = CSng(bounds.Y)
                While _printIndex < _printLines.Count
                    If y + lineH > bounds.Bottom Then
                        e.HasMorePages = True
                        Return
                    End If
                    g.DrawString(_printLines(_printIndex), f,
                                 Brushes.Black, bounds.X, y)
                    y += lineH
                    _printIndex += 1
                End While
            End Using
            e.HasMorePages = False
        End Sub

        Private Sub btnReportPreview_Click(sender As Object,
                e As EventArgs) Handles btnReportPreview.Click
            StartPrint("report", True)
        End Sub

        Private Sub btnReportPrint_Click(sender As Object,
                e As EventArgs) Handles btnReportPrint.Click
            StartPrint("report", False)
        End Sub

        Private Sub btnLabelsPreview_Click(sender As Object,
                e As EventArgs) Handles btnLabelsPreview.Click
            StartPrint("labels", True)
        End Sub

        Private Sub btnLabelsPrint_Click(sender As Object,
                e As EventArgs) Handles btnLabelsPrint.Click
            StartPrint("labels", False)
        End Sub

        ' ------------------------------------------------ file menu
        Private Sub mnuOpenDb_Click(sender As Object, e As EventArgs) _
                Handles mnuOpenDb.Click
            Using dlg As New OpenFileDialog()
                dlg.Title = "Open a PlotKeeper records file"
                dlg.Filter = "PlotKeeper records|*.db|All files|*.*"
                If dlg.ShowDialog(Me) = DialogResult.OK Then
                    OpenDatabase(dlg.FileName, False, True)
                End If
            End Using
        End Sub

        Private Sub mnuOpenDemo_Click(sender As Object,
                e As EventArgs) Handles mnuOpenDemo.Click
            OpenDatabase(Program.DemoDbPath(), True, False)
            Friendly("PlotKeeper demo",
                "You are looking at the fictional demo records. " &
                "Nothing here is a real person, and demo data is " &
                "kept in its own file. File > Open real records " &
                "returns to your own records.")
        End Sub

        Private Sub mnuOpenReal_Click(sender As Object,
                e As EventArgs) Handles mnuOpenReal.Click
            Dim dbPath = Program.ConfiguredDbPath()
            If dbPath = "" OrElse
               String.Equals(dbPath, Program.DemoDbPath(),
                   StringComparison.OrdinalIgnoreCase) Then
                dbPath = Path.Combine(Program.BaseDir(),
                                    "plotkeeper.db")
                If Not File.Exists(dbPath) Then
                    dbPath = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.ApplicationData),
                        "PlotKeeper", "plotkeeper.db")
                End If
            End If
            OpenDatabase(dbPath, False, False)
        End Sub

        Private Sub mnuBackup_Click(sender As Object, e As EventArgs) _
                Handles mnuBackup.Click
            Try
                Dim dest = _db.BackupNow()
                Friendly("PlotKeeper backup",
                    "Backup written to:" & vbCrLf & dest & vbCrLf &
                    vbCrLf & "Copy it somewhere other than this " &
                    "computer (a USB drive, for example), and now " &
                    "and then check that a backup opens.")
            Catch ex As Exception
                Fail("back up the records", ex)
            End Try
        End Sub

        Private Sub mnuImportCsv_Click(sender As Object,
                e As EventArgs) Handles mnuImportCsv.Click
            Try
                Using dlg As New OpenFileDialog()
                    dlg.Title = "Import cemetery records from CSV"
                    dlg.Filter = "CSV / text|*.csv;*.txt;*.tsv|" &
                                 "All files|*.*"
                    If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                    Dim text = File.ReadAllText(dlg.FileName)
                    Dim parsed = Logic.ParseFlatCsv(text)
                    If parsed.ErrorText <> "" Then
                        Friendly("PlotKeeper import", parsed.ErrorText)
                        Return
                    End If
                    If Not Confirm("Import " & parsed.Rows.Count &
                            " row(s) into " &
                            If(_isDemo, "the DEMO records",
                               "your real records") &
                            "? Cemeteries, sections, lots and " &
                            "graves are created or reused by " &
                            "name/number. A backup first is wise " &
                            "(File > Back up database now).") Then
                        Return
                    End If
                    Dim summary = _db.ImportFlat(parsed.Rows)
                    RefreshAll()
                    Friendly("PlotKeeper import", summary)
                End Using
            Catch ex As Exception
                Fail("import that file", ex)
            End Try
        End Sub

        Private Sub mnuExportCsv_Click(sender As Object,
                e As EventArgs) Handles mnuExportCsv.Click
            Try
                Dim rows = _db.FlatRows()
                If rows.Count = 0 Then
                    Friendly("PlotKeeper",
                        "There are no graves yet, so there is " &
                        "nothing to export.")
                    Return
                End If
                Using dlg As New SaveFileDialog()
                    dlg.Title = "Export cemetery records as CSV"
                    dlg.Filter = "CSV files|*.csv|All files|*.*"
                    dlg.FileName = "plotkeeper-export.csv"
                    If dlg.ShowDialog(Me) <> DialogResult.OK Then Return
                    File.WriteAllText(dlg.FileName,
                        Logic.FlatToCsv(rows), Encoding.UTF8)
                    Friendly("PlotKeeper",
                        rows.Count & " row(s) written to " &
                        dlg.FileName & ". Exports contain everything " &
                        "recorded - share them only on purpose.")
                End Using
            Catch ex As Exception
                Fail("export the records", ex)
            End Try
        End Sub

        Private Sub mnuExit_Click(sender As Object, e As EventArgs) _
                Handles mnuExit.Click
            Close()
        End Sub

        Private Sub mnuAbout_Click(sender As Object, e As EventArgs) _
                Handles mnuAbout.Click
            Friendly("About PlotKeeper",
                "PlotKeeper - Small Cemetery Records" & vbCrLf &
                "by Brett Bensley and Mark Bensley" & vbCrLf & vbCrLf &
                "Cemeteries, sections, lots, deeds, graves and " &
                "occupants for a small cemetery, churchyard or " &
                "family plot. Works entirely offline; records stay " &
                "in one file on this computer, shared with the " &
                "Linux version." & vbCrLf & vbCrLf &
                "Terms summary: PlotKeeper is provided ""as is"", " &
                "with no warranty of any kind. Verify every record " &
                "against the cemetery's own books before relying " &
                "on it, and keep your own backups - they are your " &
                "responsibility. To the fullest extent permitted " &
                "by law the authors are not liable for any damages " &
                "from using it. Full terms are in TERMS.txt." &
                vbCrLf & vbCrLf &
                "If you would like to support the effort, " &
                "contributions are welcome via Venmo " &
                "@Brett-Bensley-2, or PayPal " &
                "https://www.paypal.me/BrettBensley or " &
                "bdbensley@gmail.com. Contributions do not create " &
                "a warranty or a support contract.")
        End Sub

    End Class

End Namespace
