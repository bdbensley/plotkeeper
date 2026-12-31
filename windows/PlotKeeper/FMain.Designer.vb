' PlotKeeper - Small Cemetery Records
' Copyright (c) 2026 Brett Bensley and Mark Bensley.
' See TERMS.txt: provided "as is", no warranty.
Option Strict On
Option Explicit On

Namespace PlotKeeper

    ' FMain designer file - open FMain in the Visual Studio form
    ' designer and drag controls around as you like. Everything
    ' visible is declared and placed here; FMain.vb only holds
    ' behaviour. The section map panel is drawn in FMain.vb
    ' (Paint event) because its contents come from the data.
    Partial Public Class FMain
        Inherits System.Windows.Forms.Form

        Private components As System.ComponentModel.IContainer

        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        Private Sub InitializeComponent()
            Me.components = New System.ComponentModel.Container()
            Me.SuspendLayout()
            Me.mnuMain = New System.Windows.Forms.MenuStrip()
            Me.mnuFile = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuHelp = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuOpenDb = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuOpenDemo = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuOpenReal = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuBackup = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuImportCsv = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuExportCsv = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuExit = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuAbout = New System.Windows.Forms.ToolStripMenuItem()
            Me.mnuSep1 = New System.Windows.Forms.ToolStripSeparator()
            Me.mnuSep2 = New System.Windows.Forms.ToolStripSeparator()
            Me.mnuSep3 = New System.Windows.Forms.ToolStripSeparator()
            Me.mnuFile.Text = "&File"
            Me.mnuHelp.Text = "&Help"
            Me.mnuOpenDb.Text = "&Open another database..."
            Me.mnuOpenDemo.Text = "Open &demo database"
            Me.mnuOpenReal.Text = "Open &real records"
            Me.mnuBackup.Text = "&Back up database now"
            Me.mnuImportCsv.Text = "&Import CSV..."
            Me.mnuExportCsv.Text = "Export &CSV..."
            Me.mnuExit.Text = "E&xit"
            Me.mnuAbout.Text = "&About PlotKeeper"
            Me.mnuExit.ShortcutKeys = System.Windows.Forms.Keys.Control Or System.Windows.Forms.Keys.Q
            Me.mnuFile.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuOpenDb, Me.mnuOpenDemo, Me.mnuOpenReal, Me.mnuSep1, Me.mnuBackup, Me.mnuSep2, Me.mnuImportCsv, Me.mnuExportCsv, Me.mnuSep3, Me.mnuExit})
            Me.mnuHelp.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuAbout})
            Me.mnuMain.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.mnuFile, Me.mnuHelp})
            Me.tabMain = New System.Windows.Forms.TabControl()
            Me.tabMain.Location = New System.Drawing.Point(8, 32)
            Me.tabMain.Size = New System.Drawing.Size(1164, 656)
            Me.tabMain.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.Controls.Add(Me.tabMain)
            Me.tabCem = New System.Windows.Forms.TabPage()
            Me.tabCem.Text = "Cemeteries && Sections"
            Me.tabMain.Controls.Add(Me.tabCem)
            Me.tabLots = New System.Windows.Forms.TabPage()
            Me.tabLots.Text = "Lots && Deeds"
            Me.tabMain.Controls.Add(Me.tabLots)
            Me.tabGraves = New System.Windows.Forms.TabPage()
            Me.tabGraves.Text = "Graves"
            Me.tabMain.Controls.Add(Me.tabGraves)
            Me.tabOcc = New System.Windows.Forms.TabPage()
            Me.tabOcc.Text = "Occupants"
            Me.tabMain.Controls.Add(Me.tabOcc)
            Me.tabSearch = New System.Windows.Forms.TabPage()
            Me.tabSearch.Text = "Search"
            Me.tabMain.Controls.Add(Me.tabSearch)
            Me.tabMap = New System.Windows.Forms.TabPage()
            Me.tabMap.Text = "Map"
            Me.tabMain.Controls.Add(Me.tabMap)
            Me.tabReports = New System.Windows.Forms.TabPage()
            Me.tabReports.Text = "Reports"
            Me.tabMain.Controls.Add(Me.tabReports)
            Me.lblStatus = New System.Windows.Forms.Label()
            Me.lblStatus.Location = New System.Drawing.Point(8, 696)
            Me.lblStatus.Size = New System.Drawing.Size(1164, 22)
            Me.lblStatus.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.Controls.Add(Me.lblStatus)
            Me.lblCemList = New System.Windows.Forms.Label()
            Me.lblCemList.Location = New System.Drawing.Point(12, 12)
            Me.lblCemList.Size = New System.Drawing.Size(340, 20)
            Me.lblCemList.Text = "Cemeteries:"
            Me.tabCem.Controls.Add(Me.lblCemList)
            Me.lstCemeteries = New System.Windows.Forms.ListBox()
            Me.lstCemeteries.Location = New System.Drawing.Point(12, 36)
            Me.lstCemeteries.Size = New System.Drawing.Size(340, 400)
            Me.lstCemeteries.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom
            Me.tabCem.Controls.Add(Me.lstCemeteries)
            Me.btnCemNew = New System.Windows.Forms.Button()
            Me.btnCemNew.Location = New System.Drawing.Point(12, 448)
            Me.btnCemNew.Size = New System.Drawing.Size(108, 32)
            Me.btnCemNew.Text = "New cemetery"
            Me.tabCem.Controls.Add(Me.btnCemNew)
            Me.btnCemSave = New System.Windows.Forms.Button()
            Me.btnCemSave.Location = New System.Drawing.Point(128, 448)
            Me.btnCemSave.Size = New System.Drawing.Size(108, 32)
            Me.btnCemSave.Text = "Save"
            Me.tabCem.Controls.Add(Me.btnCemSave)
            Me.btnCemDelete = New System.Windows.Forms.Button()
            Me.btnCemDelete.Location = New System.Drawing.Point(244, 448)
            Me.btnCemDelete.Size = New System.Drawing.Size(108, 32)
            Me.btnCemDelete.Text = "Delete"
            Me.tabCem.Controls.Add(Me.btnCemDelete)
            Me.lblCemName = New System.Windows.Forms.Label()
            Me.lblCemName.Location = New System.Drawing.Point(372, 12)
            Me.lblCemName.Size = New System.Drawing.Size(320, 20)
            Me.lblCemName.Text = "Cemetery name:"
            Me.tabCem.Controls.Add(Me.lblCemName)
            Me.txtCemName = New System.Windows.Forms.TextBox()
            Me.txtCemName.Location = New System.Drawing.Point(372, 36)
            Me.txtCemName.Size = New System.Drawing.Size(320, 24)
            Me.tabCem.Controls.Add(Me.txtCemName)
            Me.lblCemTown = New System.Windows.Forms.Label()
            Me.lblCemTown.Location = New System.Drawing.Point(372, 70)
            Me.lblCemTown.Size = New System.Drawing.Size(200, 20)
            Me.lblCemTown.Text = "Town:"
            Me.tabCem.Controls.Add(Me.lblCemTown)
            Me.txtCemTown = New System.Windows.Forms.TextBox()
            Me.txtCemTown.Location = New System.Drawing.Point(372, 94)
            Me.txtCemTown.Size = New System.Drawing.Size(200, 24)
            Me.tabCem.Controls.Add(Me.txtCemTown)
            Me.lblCemState = New System.Windows.Forms.Label()
            Me.lblCemState.Location = New System.Drawing.Point(588, 70)
            Me.lblCemState.Size = New System.Drawing.Size(104, 20)
            Me.lblCemState.Text = "State:"
            Me.tabCem.Controls.Add(Me.lblCemState)
            Me.txtCemState = New System.Windows.Forms.TextBox()
            Me.txtCemState.Location = New System.Drawing.Point(588, 94)
            Me.txtCemState.Size = New System.Drawing.Size(104, 24)
            Me.tabCem.Controls.Add(Me.txtCemState)
            Me.lblCemNotes = New System.Windows.Forms.Label()
            Me.lblCemNotes.Location = New System.Drawing.Point(372, 128)
            Me.lblCemNotes.Size = New System.Drawing.Size(320, 20)
            Me.lblCemNotes.Text = "Notes:"
            Me.tabCem.Controls.Add(Me.lblCemNotes)
            Me.txtCemNotes = New System.Windows.Forms.TextBox()
            Me.txtCemNotes.Location = New System.Drawing.Point(372, 152)
            Me.txtCemNotes.Size = New System.Drawing.Size(320, 120)
            Me.txtCemNotes.Multiline = True
            Me.txtCemNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.tabCem.Controls.Add(Me.txtCemNotes)
            Me.lblCemHint = New System.Windows.Forms.Label()
            Me.lblCemHint.Location = New System.Drawing.Point(372, 286)
            Me.lblCemHint.Size = New System.Drawing.Size(320, 20)
            Me.lblCemHint.Text = "Pick a cemetery, edit, then Save."
            Me.tabCem.Controls.Add(Me.lblCemHint)
            Me.lblCemHint2 = New System.Windows.Forms.Label()
            Me.lblCemHint2.Location = New System.Drawing.Point(372, 310)
            Me.lblCemHint2.Size = New System.Drawing.Size(320, 60)
            Me.lblCemHint2.AutoSize = False
            Me.lblCemHint2.Text = "Deleting a cemetery also deletes its sections, lots, graves, occupants and deeds. You will be asked first."
            Me.tabCem.Controls.Add(Me.lblCemHint2)
            Me.lblSecList = New System.Windows.Forms.Label()
            Me.lblSecList.Location = New System.Drawing.Point(724, 12)
            Me.lblSecList.Size = New System.Drawing.Size(420, 20)
            Me.lblSecList.Text = "Sections in the selected cemetery:"
            Me.tabCem.Controls.Add(Me.lblSecList)
            Me.lstSections = New System.Windows.Forms.ListBox()
            Me.lstSections.Location = New System.Drawing.Point(724, 36)
            Me.lstSections.Size = New System.Drawing.Size(420, 220)
            Me.lstSections.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom
            Me.tabCem.Controls.Add(Me.lstSections)
            Me.lblSecName = New System.Windows.Forms.Label()
            Me.lblSecName.Location = New System.Drawing.Point(724, 268)
            Me.lblSecName.Size = New System.Drawing.Size(420, 20)
            Me.lblSecName.Text = "Section name:"
            Me.tabCem.Controls.Add(Me.lblSecName)
            Me.txtSecName = New System.Windows.Forms.TextBox()
            Me.txtSecName.Location = New System.Drawing.Point(724, 292)
            Me.txtSecName.Size = New System.Drawing.Size(420, 24)
            Me.tabCem.Controls.Add(Me.txtSecName)
            Me.lblSecNotes = New System.Windows.Forms.Label()
            Me.lblSecNotes.Location = New System.Drawing.Point(724, 326)
            Me.lblSecNotes.Size = New System.Drawing.Size(420, 20)
            Me.lblSecNotes.Text = "Section notes:"
            Me.tabCem.Controls.Add(Me.lblSecNotes)
            Me.txtSecNotes = New System.Windows.Forms.TextBox()
            Me.txtSecNotes.Location = New System.Drawing.Point(724, 350)
            Me.txtSecNotes.Size = New System.Drawing.Size(420, 70)
            Me.txtSecNotes.Multiline = True
            Me.txtSecNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.tabCem.Controls.Add(Me.txtSecNotes)
            Me.btnSecNew = New System.Windows.Forms.Button()
            Me.btnSecNew.Location = New System.Drawing.Point(724, 432)
            Me.btnSecNew.Size = New System.Drawing.Size(132, 32)
            Me.btnSecNew.Text = "New section"
            Me.tabCem.Controls.Add(Me.btnSecNew)
            Me.btnSecSave = New System.Windows.Forms.Button()
            Me.btnSecSave.Location = New System.Drawing.Point(864, 432)
            Me.btnSecSave.Size = New System.Drawing.Size(132, 32)
            Me.btnSecSave.Text = "Save section"
            Me.tabCem.Controls.Add(Me.btnSecSave)
            Me.btnSecDelete = New System.Windows.Forms.Button()
            Me.btnSecDelete.Location = New System.Drawing.Point(1004, 432)
            Me.btnSecDelete.Size = New System.Drawing.Size(140, 32)
            Me.btnSecDelete.Text = "Delete section"
            Me.tabCem.Controls.Add(Me.btnSecDelete)
            Me.lblLotSection = New System.Windows.Forms.Label()
            Me.lblLotSection.Location = New System.Drawing.Point(12, 12)
            Me.lblLotSection.Size = New System.Drawing.Size(340, 20)
            Me.lblLotSection.Text = "Section:"
            Me.tabLots.Controls.Add(Me.lblLotSection)
            Me.cboLotSection = New System.Windows.Forms.ComboBox()
            Me.cboLotSection.Location = New System.Drawing.Point(12, 36)
            Me.cboLotSection.Size = New System.Drawing.Size(340, 24)
            Me.cboLotSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabLots.Controls.Add(Me.cboLotSection)
            Me.lblLotList = New System.Windows.Forms.Label()
            Me.lblLotList.Location = New System.Drawing.Point(12, 70)
            Me.lblLotList.Size = New System.Drawing.Size(340, 20)
            Me.lblLotList.Text = "Lots in that section:"
            Me.tabLots.Controls.Add(Me.lblLotList)
            Me.lstLots = New System.Windows.Forms.ListBox()
            Me.lstLots.Location = New System.Drawing.Point(12, 94)
            Me.lstLots.Size = New System.Drawing.Size(340, 342)
            Me.lstLots.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom
            Me.tabLots.Controls.Add(Me.lstLots)
            Me.btnLotNew = New System.Windows.Forms.Button()
            Me.btnLotNew.Location = New System.Drawing.Point(12, 448)
            Me.btnLotNew.Size = New System.Drawing.Size(108, 32)
            Me.btnLotNew.Text = "New lot"
            Me.tabLots.Controls.Add(Me.btnLotNew)
            Me.btnLotSave = New System.Windows.Forms.Button()
            Me.btnLotSave.Location = New System.Drawing.Point(128, 448)
            Me.btnLotSave.Size = New System.Drawing.Size(108, 32)
            Me.btnLotSave.Text = "Save lot"
            Me.tabLots.Controls.Add(Me.btnLotSave)
            Me.btnLotDelete = New System.Windows.Forms.Button()
            Me.btnLotDelete.Location = New System.Drawing.Point(244, 448)
            Me.btnLotDelete.Size = New System.Drawing.Size(108, 32)
            Me.btnLotDelete.Text = "Delete lot"
            Me.tabLots.Controls.Add(Me.btnLotDelete)
            Me.lblLotNo = New System.Windows.Forms.Label()
            Me.lblLotNo.Location = New System.Drawing.Point(372, 12)
            Me.lblLotNo.Size = New System.Drawing.Size(150, 20)
            Me.lblLotNo.Text = "Lot number:"
            Me.tabLots.Controls.Add(Me.lblLotNo)
            Me.txtLotNo = New System.Windows.Forms.TextBox()
            Me.txtLotNo.Location = New System.Drawing.Point(372, 36)
            Me.txtLotNo.Size = New System.Drawing.Size(150, 24)
            Me.tabLots.Controls.Add(Me.txtLotNo)
            Me.lblLotOwner = New System.Windows.Forms.Label()
            Me.lblLotOwner.Location = New System.Drawing.Point(372, 70)
            Me.lblLotOwner.Size = New System.Drawing.Size(320, 20)
            Me.lblLotOwner.Text = "Owner name:"
            Me.tabLots.Controls.Add(Me.lblLotOwner)
            Me.txtLotOwner = New System.Windows.Forms.TextBox()
            Me.txtLotOwner.Location = New System.Drawing.Point(372, 94)
            Me.txtLotOwner.Size = New System.Drawing.Size(320, 24)
            Me.tabLots.Controls.Add(Me.txtLotOwner)
            Me.lblLotDeedNo = New System.Windows.Forms.Label()
            Me.lblLotDeedNo.Location = New System.Drawing.Point(372, 128)
            Me.lblLotDeedNo.Size = New System.Drawing.Size(150, 20)
            Me.lblLotDeedNo.Text = "Deed number:"
            Me.tabLots.Controls.Add(Me.lblLotDeedNo)
            Me.txtLotDeedNo = New System.Windows.Forms.TextBox()
            Me.txtLotDeedNo.Location = New System.Drawing.Point(372, 152)
            Me.txtLotDeedNo.Size = New System.Drawing.Size(150, 24)
            Me.tabLots.Controls.Add(Me.txtLotDeedNo)
            Me.lblLotDeedDate = New System.Windows.Forms.Label()
            Me.lblLotDeedDate.Location = New System.Drawing.Point(538, 128)
            Me.lblLotDeedDate.Size = New System.Drawing.Size(154, 20)
            Me.lblLotDeedDate.Text = "Deed date:"
            Me.tabLots.Controls.Add(Me.lblLotDeedDate)
            Me.txtLotDeedDate = New System.Windows.Forms.TextBox()
            Me.txtLotDeedDate.Location = New System.Drawing.Point(538, 152)
            Me.txtLotDeedDate.Size = New System.Drawing.Size(154, 24)
            Me.tabLots.Controls.Add(Me.txtLotDeedDate)
            Me.lblLotPrice = New System.Windows.Forms.Label()
            Me.lblLotPrice.Location = New System.Drawing.Point(372, 186)
            Me.lblLotPrice.Size = New System.Drawing.Size(150, 20)
            Me.lblLotPrice.Text = "Price paid ($):"
            Me.tabLots.Controls.Add(Me.lblLotPrice)
            Me.txtLotPrice = New System.Windows.Forms.TextBox()
            Me.txtLotPrice.Location = New System.Drawing.Point(372, 210)
            Me.txtLotPrice.Size = New System.Drawing.Size(150, 24)
            Me.tabLots.Controls.Add(Me.txtLotPrice)
            Me.lblLotNotes = New System.Windows.Forms.Label()
            Me.lblLotNotes.Location = New System.Drawing.Point(372, 244)
            Me.lblLotNotes.Size = New System.Drawing.Size(320, 20)
            Me.lblLotNotes.Text = "Lot notes:"
            Me.tabLots.Controls.Add(Me.lblLotNotes)
            Me.txtLotNotes = New System.Windows.Forms.TextBox()
            Me.txtLotNotes.Location = New System.Drawing.Point(372, 268)
            Me.txtLotNotes.Size = New System.Drawing.Size(320, 100)
            Me.txtLotNotes.Multiline = True
            Me.txtLotNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.tabLots.Controls.Add(Me.txtLotNotes)
            Me.lblLotHint = New System.Windows.Forms.Label()
            Me.lblLotHint.Location = New System.Drawing.Point(372, 382)
            Me.lblLotHint.Size = New System.Drawing.Size(320, 60)
            Me.lblLotHint.AutoSize = False
            Me.lblLotHint.Text = "Dates may be yyyy, yyyy-mm or yyyy-mm-dd. Deed history for the selected lot is on the right."
            Me.tabLots.Controls.Add(Me.lblLotHint)
            Me.lblDeedList = New System.Windows.Forms.Label()
            Me.lblDeedList.Location = New System.Drawing.Point(724, 12)
            Me.lblDeedList.Size = New System.Drawing.Size(420, 20)
            Me.lblDeedList.Text = "Deeds for the selected lot:"
            Me.tabLots.Controls.Add(Me.lblDeedList)
            Me.lstDeeds = New System.Windows.Forms.ListBox()
            Me.lstDeeds.Location = New System.Drawing.Point(724, 36)
            Me.lstDeeds.Size = New System.Drawing.Size(420, 150)
            Me.lstDeeds.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom
            Me.tabLots.Controls.Add(Me.lstDeeds)
            Me.lblDeedOwner = New System.Windows.Forms.Label()
            Me.lblDeedOwner.Location = New System.Drawing.Point(724, 198)
            Me.lblDeedOwner.Size = New System.Drawing.Size(420, 20)
            Me.lblDeedOwner.Text = "Deed owner name:"
            Me.tabLots.Controls.Add(Me.lblDeedOwner)
            Me.txtDeedOwner = New System.Windows.Forms.TextBox()
            Me.txtDeedOwner.Location = New System.Drawing.Point(724, 222)
            Me.txtDeedOwner.Size = New System.Drawing.Size(420, 24)
            Me.tabLots.Controls.Add(Me.txtDeedOwner)
            Me.lblDeedNo = New System.Windows.Forms.Label()
            Me.lblDeedNo.Location = New System.Drawing.Point(724, 256)
            Me.lblDeedNo.Size = New System.Drawing.Size(200, 20)
            Me.lblDeedNo.Text = "Deed number:"
            Me.tabLots.Controls.Add(Me.lblDeedNo)
            Me.txtDeedNo = New System.Windows.Forms.TextBox()
            Me.txtDeedNo.Location = New System.Drawing.Point(724, 280)
            Me.txtDeedNo.Size = New System.Drawing.Size(200, 24)
            Me.tabLots.Controls.Add(Me.txtDeedNo)
            Me.lblDeedDate = New System.Windows.Forms.Label()
            Me.lblDeedDate.Location = New System.Drawing.Point(940, 256)
            Me.lblDeedDate.Size = New System.Drawing.Size(204, 20)
            Me.lblDeedDate.Text = "Deed date:"
            Me.tabLots.Controls.Add(Me.lblDeedDate)
            Me.txtDeedDate = New System.Windows.Forms.TextBox()
            Me.txtDeedDate.Location = New System.Drawing.Point(940, 280)
            Me.txtDeedDate.Size = New System.Drawing.Size(204, 24)
            Me.tabLots.Controls.Add(Me.txtDeedDate)
            Me.lblDeedPrice = New System.Windows.Forms.Label()
            Me.lblDeedPrice.Location = New System.Drawing.Point(724, 314)
            Me.lblDeedPrice.Size = New System.Drawing.Size(200, 20)
            Me.lblDeedPrice.Text = "Price paid ($):"
            Me.tabLots.Controls.Add(Me.lblDeedPrice)
            Me.txtDeedPrice = New System.Windows.Forms.TextBox()
            Me.txtDeedPrice.Location = New System.Drawing.Point(724, 338)
            Me.txtDeedPrice.Size = New System.Drawing.Size(200, 24)
            Me.tabLots.Controls.Add(Me.txtDeedPrice)
            Me.lblDeedNotes = New System.Windows.Forms.Label()
            Me.lblDeedNotes.Location = New System.Drawing.Point(724, 372)
            Me.lblDeedNotes.Size = New System.Drawing.Size(420, 20)
            Me.lblDeedNotes.Text = "Deed notes:"
            Me.tabLots.Controls.Add(Me.lblDeedNotes)
            Me.txtDeedNotes = New System.Windows.Forms.TextBox()
            Me.txtDeedNotes.Location = New System.Drawing.Point(724, 396)
            Me.txtDeedNotes.Size = New System.Drawing.Size(420, 44)
            Me.txtDeedNotes.Multiline = True
            Me.tabLots.Controls.Add(Me.txtDeedNotes)
            Me.btnDeedNew = New System.Windows.Forms.Button()
            Me.btnDeedNew.Location = New System.Drawing.Point(724, 448)
            Me.btnDeedNew.Size = New System.Drawing.Size(132, 32)
            Me.btnDeedNew.Text = "New deed"
            Me.tabLots.Controls.Add(Me.btnDeedNew)
            Me.btnDeedSave = New System.Windows.Forms.Button()
            Me.btnDeedSave.Location = New System.Drawing.Point(864, 448)
            Me.btnDeedSave.Size = New System.Drawing.Size(132, 32)
            Me.btnDeedSave.Text = "Save deed"
            Me.tabLots.Controls.Add(Me.btnDeedSave)
            Me.btnDeedDelete = New System.Windows.Forms.Button()
            Me.btnDeedDelete.Location = New System.Drawing.Point(1004, 448)
            Me.btnDeedDelete.Size = New System.Drawing.Size(140, 32)
            Me.btnDeedDelete.Text = "Delete deed"
            Me.tabLots.Controls.Add(Me.btnDeedDelete)
            Me.lblGraveLot = New System.Windows.Forms.Label()
            Me.lblGraveLot.Location = New System.Drawing.Point(12, 12)
            Me.lblGraveLot.Size = New System.Drawing.Size(420, 20)
            Me.lblGraveLot.Text = "Lot:"
            Me.tabGraves.Controls.Add(Me.lblGraveLot)
            Me.cboGraveLot = New System.Windows.Forms.ComboBox()
            Me.cboGraveLot.Location = New System.Drawing.Point(12, 36)
            Me.cboGraveLot.Size = New System.Drawing.Size(420, 24)
            Me.cboGraveLot.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabGraves.Controls.Add(Me.cboGraveLot)
            Me.lblGraveList = New System.Windows.Forms.Label()
            Me.lblGraveList.Location = New System.Drawing.Point(12, 70)
            Me.lblGraveList.Size = New System.Drawing.Size(420, 20)
            Me.lblGraveList.Text = "Graves in that lot:"
            Me.tabGraves.Controls.Add(Me.lblGraveList)
            Me.lstGraves = New System.Windows.Forms.ListBox()
            Me.lstGraves.Location = New System.Drawing.Point(12, 94)
            Me.lstGraves.Size = New System.Drawing.Size(420, 342)
            Me.lstGraves.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom
            Me.tabGraves.Controls.Add(Me.lstGraves)
            Me.btnGraveNew = New System.Windows.Forms.Button()
            Me.btnGraveNew.Location = New System.Drawing.Point(12, 448)
            Me.btnGraveNew.Size = New System.Drawing.Size(132, 32)
            Me.btnGraveNew.Text = "New grave"
            Me.tabGraves.Controls.Add(Me.btnGraveNew)
            Me.btnGraveSave = New System.Windows.Forms.Button()
            Me.btnGraveSave.Location = New System.Drawing.Point(152, 448)
            Me.btnGraveSave.Size = New System.Drawing.Size(132, 32)
            Me.btnGraveSave.Text = "Save grave"
            Me.tabGraves.Controls.Add(Me.btnGraveSave)
            Me.btnGraveDelete = New System.Windows.Forms.Button()
            Me.btnGraveDelete.Location = New System.Drawing.Point(292, 448)
            Me.btnGraveDelete.Size = New System.Drawing.Size(140, 32)
            Me.btnGraveDelete.Text = "Delete grave"
            Me.tabGraves.Controls.Add(Me.btnGraveDelete)
            Me.lblGraveNo = New System.Windows.Forms.Label()
            Me.lblGraveNo.Location = New System.Drawing.Point(464, 12)
            Me.lblGraveNo.Size = New System.Drawing.Size(160, 20)
            Me.lblGraveNo.Text = "Grave number:"
            Me.tabGraves.Controls.Add(Me.lblGraveNo)
            Me.txtGraveNo = New System.Windows.Forms.TextBox()
            Me.txtGraveNo.Location = New System.Drawing.Point(464, 36)
            Me.txtGraveNo.Size = New System.Drawing.Size(160, 24)
            Me.tabGraves.Controls.Add(Me.txtGraveNo)
            Me.lblGraveRow = New System.Windows.Forms.Label()
            Me.lblGraveRow.Location = New System.Drawing.Point(640, 12)
            Me.lblGraveRow.Size = New System.Drawing.Size(110, 20)
            Me.lblGraveRow.Text = "Map row:"
            Me.tabGraves.Controls.Add(Me.lblGraveRow)
            Me.txtGraveRow = New System.Windows.Forms.TextBox()
            Me.txtGraveRow.Location = New System.Drawing.Point(640, 36)
            Me.txtGraveRow.Size = New System.Drawing.Size(110, 24)
            Me.tabGraves.Controls.Add(Me.txtGraveRow)
            Me.lblGraveCol = New System.Windows.Forms.Label()
            Me.lblGraveCol.Location = New System.Drawing.Point(766, 12)
            Me.lblGraveCol.Size = New System.Drawing.Size(110, 20)
            Me.lblGraveCol.Text = "Map column:"
            Me.tabGraves.Controls.Add(Me.lblGraveCol)
            Me.txtGraveCol = New System.Windows.Forms.TextBox()
            Me.txtGraveCol.Location = New System.Drawing.Point(766, 36)
            Me.txtGraveCol.Size = New System.Drawing.Size(110, 24)
            Me.tabGraves.Controls.Add(Me.txtGraveCol)
            Me.lblGraveStatus = New System.Windows.Forms.Label()
            Me.lblGraveStatus.Location = New System.Drawing.Point(464, 70)
            Me.lblGraveStatus.Size = New System.Drawing.Size(200, 20)
            Me.lblGraveStatus.Text = "Status:"
            Me.tabGraves.Controls.Add(Me.lblGraveStatus)
            Me.cboGraveStatus = New System.Windows.Forms.ComboBox()
            Me.cboGraveStatus.Location = New System.Drawing.Point(464, 94)
            Me.cboGraveStatus.Size = New System.Drawing.Size(200, 24)
            Me.cboGraveStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabGraves.Controls.Add(Me.cboGraveStatus)
            Me.lblMarkerType = New System.Windows.Forms.Label()
            Me.lblMarkerType.Location = New System.Drawing.Point(680, 70)
            Me.lblMarkerType.Size = New System.Drawing.Size(220, 20)
            Me.lblMarkerType.Text = "Marker type:"
            Me.tabGraves.Controls.Add(Me.lblMarkerType)
            Me.cboMarkerType = New System.Windows.Forms.ComboBox()
            Me.cboMarkerType.Location = New System.Drawing.Point(680, 94)
            Me.cboMarkerType.Size = New System.Drawing.Size(220, 24)
            Me.tabGraves.Controls.Add(Me.cboMarkerType)
            Me.lblMarkerCond = New System.Windows.Forms.Label()
            Me.lblMarkerCond.Location = New System.Drawing.Point(916, 70)
            Me.lblMarkerCond.Size = New System.Drawing.Size(228, 20)
            Me.lblMarkerCond.Text = "Marker condition:"
            Me.tabGraves.Controls.Add(Me.lblMarkerCond)
            Me.cboMarkerCondition = New System.Windows.Forms.ComboBox()
            Me.cboMarkerCondition.Location = New System.Drawing.Point(916, 94)
            Me.cboMarkerCondition.Size = New System.Drawing.Size(228, 24)
            Me.tabGraves.Controls.Add(Me.cboMarkerCondition)
            Me.lblPhotoPath = New System.Windows.Forms.Label()
            Me.lblPhotoPath.Location = New System.Drawing.Point(464, 128)
            Me.lblPhotoPath.Size = New System.Drawing.Size(500, 20)
            Me.lblPhotoPath.Text = "Marker photo file (path, optional):"
            Me.tabGraves.Controls.Add(Me.lblPhotoPath)
            Me.txtPhotoPath = New System.Windows.Forms.TextBox()
            Me.txtPhotoPath.Location = New System.Drawing.Point(464, 152)
            Me.txtPhotoPath.Size = New System.Drawing.Size(500, 24)
            Me.tabGraves.Controls.Add(Me.txtPhotoPath)
            Me.btnPhotoBrowse = New System.Windows.Forms.Button()
            Me.btnPhotoBrowse.Location = New System.Drawing.Point(980, 148)
            Me.btnPhotoBrowse.Size = New System.Drawing.Size(164, 32)
            Me.btnPhotoBrowse.Text = "Browse..."
            Me.tabGraves.Controls.Add(Me.btnPhotoBrowse)
            Me.lblGraveNotes = New System.Windows.Forms.Label()
            Me.lblGraveNotes.Location = New System.Drawing.Point(464, 190)
            Me.lblGraveNotes.Size = New System.Drawing.Size(680, 20)
            Me.lblGraveNotes.Text = "Grave notes:"
            Me.tabGraves.Controls.Add(Me.lblGraveNotes)
            Me.txtGraveNotes = New System.Windows.Forms.TextBox()
            Me.txtGraveNotes.Location = New System.Drawing.Point(464, 214)
            Me.txtGraveNotes.Size = New System.Drawing.Size(680, 110)
            Me.txtGraveNotes.Multiline = True
            Me.txtGraveNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.tabGraves.Controls.Add(Me.txtGraveNotes)
            Me.lblGraveHint = New System.Windows.Forms.Label()
            Me.lblGraveHint.Location = New System.Drawing.Point(464, 338)
            Me.lblGraveHint.Size = New System.Drawing.Size(680, 80)
            Me.lblGraveHint.AutoSize = False
            Me.lblGraveHint.Text = "Status: Occupied, Reserved, Available or Unknown. Map row/column place the grave on the Map tab (1 = first row/column). Leave them 0 and the map lays graves out in order."
            Me.tabGraves.Controls.Add(Me.lblGraveHint)
            Me.lblOccGrave = New System.Windows.Forms.Label()
            Me.lblOccGrave.Location = New System.Drawing.Point(12, 12)
            Me.lblOccGrave.Size = New System.Drawing.Size(420, 20)
            Me.lblOccGrave.Text = "Grave:"
            Me.tabOcc.Controls.Add(Me.lblOccGrave)
            Me.cboOccGrave = New System.Windows.Forms.ComboBox()
            Me.cboOccGrave.Location = New System.Drawing.Point(12, 36)
            Me.cboOccGrave.Size = New System.Drawing.Size(420, 24)
            Me.cboOccGrave.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabOcc.Controls.Add(Me.cboOccGrave)
            Me.lblOccList = New System.Windows.Forms.Label()
            Me.lblOccList.Location = New System.Drawing.Point(12, 70)
            Me.lblOccList.Size = New System.Drawing.Size(420, 20)
            Me.lblOccList.Text = "Occupants of that grave:"
            Me.tabOcc.Controls.Add(Me.lblOccList)
            Me.lstOccupants = New System.Windows.Forms.ListBox()
            Me.lstOccupants.Location = New System.Drawing.Point(12, 94)
            Me.lstOccupants.Size = New System.Drawing.Size(420, 342)
            Me.lstOccupants.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Bottom
            Me.tabOcc.Controls.Add(Me.lstOccupants)
            Me.btnOccNew = New System.Windows.Forms.Button()
            Me.btnOccNew.Location = New System.Drawing.Point(12, 448)
            Me.btnOccNew.Size = New System.Drawing.Size(140, 32)
            Me.btnOccNew.Text = "New occupant"
            Me.tabOcc.Controls.Add(Me.btnOccNew)
            Me.btnOccSave = New System.Windows.Forms.Button()
            Me.btnOccSave.Location = New System.Drawing.Point(160, 448)
            Me.btnOccSave.Size = New System.Drawing.Size(140, 32)
            Me.btnOccSave.Text = "Save occupant"
            Me.tabOcc.Controls.Add(Me.btnOccSave)
            Me.btnOccDelete = New System.Windows.Forms.Button()
            Me.btnOccDelete.Location = New System.Drawing.Point(308, 448)
            Me.btnOccDelete.Size = New System.Drawing.Size(124, 32)
            Me.btnOccDelete.Text = "Delete"
            Me.tabOcc.Controls.Add(Me.btnOccDelete)
            Me.lblFirst = New System.Windows.Forms.Label()
            Me.lblFirst.Location = New System.Drawing.Point(464, 12)
            Me.lblFirst.Size = New System.Drawing.Size(210, 20)
            Me.lblFirst.Text = "First name:"
            Me.tabOcc.Controls.Add(Me.lblFirst)
            Me.txtFirstName = New System.Windows.Forms.TextBox()
            Me.txtFirstName.Location = New System.Drawing.Point(464, 36)
            Me.txtFirstName.Size = New System.Drawing.Size(210, 24)
            Me.tabOcc.Controls.Add(Me.txtFirstName)
            Me.lblMiddle = New System.Windows.Forms.Label()
            Me.lblMiddle.Location = New System.Drawing.Point(690, 12)
            Me.lblMiddle.Size = New System.Drawing.Size(210, 20)
            Me.lblMiddle.Text = "Middle name:"
            Me.tabOcc.Controls.Add(Me.lblMiddle)
            Me.txtMiddleName = New System.Windows.Forms.TextBox()
            Me.txtMiddleName.Location = New System.Drawing.Point(690, 36)
            Me.txtMiddleName.Size = New System.Drawing.Size(210, 24)
            Me.tabOcc.Controls.Add(Me.txtMiddleName)
            Me.lblLast = New System.Windows.Forms.Label()
            Me.lblLast.Location = New System.Drawing.Point(916, 12)
            Me.lblLast.Size = New System.Drawing.Size(228, 20)
            Me.lblLast.Text = "Last name:"
            Me.tabOcc.Controls.Add(Me.lblLast)
            Me.txtLastName = New System.Windows.Forms.TextBox()
            Me.txtLastName.Location = New System.Drawing.Point(916, 36)
            Me.txtLastName.Size = New System.Drawing.Size(228, 24)
            Me.tabOcc.Controls.Add(Me.txtLastName)
            Me.lblMaiden = New System.Windows.Forms.Label()
            Me.lblMaiden.Location = New System.Drawing.Point(464, 70)
            Me.lblMaiden.Size = New System.Drawing.Size(210, 20)
            Me.lblMaiden.Text = "Maiden name:"
            Me.tabOcc.Controls.Add(Me.lblMaiden)
            Me.txtMaidenName = New System.Windows.Forms.TextBox()
            Me.txtMaidenName.Location = New System.Drawing.Point(464, 94)
            Me.txtMaidenName.Size = New System.Drawing.Size(210, 24)
            Me.tabOcc.Controls.Add(Me.txtMaidenName)
            Me.chkVeteran = New System.Windows.Forms.CheckBox()
            Me.chkVeteran.Location = New System.Drawing.Point(690, 94)
            Me.chkVeteran.Size = New System.Drawing.Size(160, 24)
            Me.chkVeteran.Text = "Veteran"
            Me.tabOcc.Controls.Add(Me.chkVeteran)
            Me.lblBranch = New System.Windows.Forms.Label()
            Me.lblBranch.Location = New System.Drawing.Point(866, 70)
            Me.lblBranch.Size = New System.Drawing.Size(278, 20)
            Me.lblBranch.Text = "Branch of service:"
            Me.tabOcc.Controls.Add(Me.lblBranch)
            Me.cboBranch = New System.Windows.Forms.ComboBox()
            Me.cboBranch.Location = New System.Drawing.Point(866, 94)
            Me.cboBranch.Size = New System.Drawing.Size(278, 24)
            Me.tabOcc.Controls.Add(Me.cboBranch)
            Me.lblBirth = New System.Windows.Forms.Label()
            Me.lblBirth.Location = New System.Drawing.Point(464, 128)
            Me.lblBirth.Size = New System.Drawing.Size(210, 20)
            Me.lblBirth.Text = "Birth date:"
            Me.tabOcc.Controls.Add(Me.lblBirth)
            Me.txtBirthDate = New System.Windows.Forms.TextBox()
            Me.txtBirthDate.Location = New System.Drawing.Point(464, 152)
            Me.txtBirthDate.Size = New System.Drawing.Size(210, 24)
            Me.tabOcc.Controls.Add(Me.txtBirthDate)
            Me.lblDeath = New System.Windows.Forms.Label()
            Me.lblDeath.Location = New System.Drawing.Point(690, 128)
            Me.lblDeath.Size = New System.Drawing.Size(210, 20)
            Me.lblDeath.Text = "Death date:"
            Me.tabOcc.Controls.Add(Me.lblDeath)
            Me.txtDeathDate = New System.Windows.Forms.TextBox()
            Me.txtDeathDate.Location = New System.Drawing.Point(690, 152)
            Me.txtDeathDate.Size = New System.Drawing.Size(210, 24)
            Me.tabOcc.Controls.Add(Me.txtDeathDate)
            Me.lblBurial = New System.Windows.Forms.Label()
            Me.lblBurial.Location = New System.Drawing.Point(916, 128)
            Me.lblBurial.Size = New System.Drawing.Size(228, 20)
            Me.lblBurial.Text = "Burial date:"
            Me.tabOcc.Controls.Add(Me.lblBurial)
            Me.txtBurialDate = New System.Windows.Forms.TextBox()
            Me.txtBurialDate.Location = New System.Drawing.Point(916, 152)
            Me.txtBurialDate.Size = New System.Drawing.Size(228, 24)
            Me.tabOcc.Controls.Add(Me.txtBurialDate)
            Me.lblAge = New System.Windows.Forms.Label()
            Me.lblAge.Location = New System.Drawing.Point(464, 190)
            Me.lblAge.Size = New System.Drawing.Size(680, 24)
            Me.tabOcc.Controls.Add(Me.lblAge)
            Me.lblOccNotes = New System.Windows.Forms.Label()
            Me.lblOccNotes.Location = New System.Drawing.Point(464, 224)
            Me.lblOccNotes.Size = New System.Drawing.Size(680, 20)
            Me.lblOccNotes.Text = "Occupant notes:"
            Me.tabOcc.Controls.Add(Me.lblOccNotes)
            Me.txtOccNotes = New System.Windows.Forms.TextBox()
            Me.txtOccNotes.Location = New System.Drawing.Point(464, 248)
            Me.txtOccNotes.Size = New System.Drawing.Size(680, 100)
            Me.txtOccNotes.Multiline = True
            Me.txtOccNotes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            Me.tabOcc.Controls.Add(Me.txtOccNotes)
            Me.lblOccHint = New System.Windows.Forms.Label()
            Me.lblOccHint.Location = New System.Drawing.Point(464, 362)
            Me.lblOccHint.Size = New System.Drawing.Size(680, 60)
            Me.lblOccHint.AutoSize = False
            Me.lblOccHint.Text = "Dates may be yyyy, yyyy-mm or yyyy-mm-dd - old stones often give only a year. Age is shown only as exactly as the dates allow."
            Me.tabOcc.Controls.Add(Me.lblOccHint)
            Me.lblSearchName = New System.Windows.Forms.Label()
            Me.lblSearchName.Location = New System.Drawing.Point(12, 12)
            Me.lblSearchName.Size = New System.Drawing.Size(300, 20)
            Me.lblSearchName.Text = "Name (any part, maiden too):"
            Me.tabSearch.Controls.Add(Me.lblSearchName)
            Me.txtSearchName = New System.Windows.Forms.TextBox()
            Me.txtSearchName.Location = New System.Drawing.Point(12, 36)
            Me.txtSearchName.Size = New System.Drawing.Size(300, 24)
            Me.tabSearch.Controls.Add(Me.txtSearchName)
            Me.lblSearchDate = New System.Windows.Forms.Label()
            Me.lblSearchDate.Location = New System.Drawing.Point(328, 12)
            Me.lblSearchDate.Size = New System.Drawing.Size(200, 20)
            Me.lblSearchDate.Text = "Date / year:"
            Me.tabSearch.Controls.Add(Me.lblSearchDate)
            Me.txtSearchDate = New System.Windows.Forms.TextBox()
            Me.txtSearchDate.Location = New System.Drawing.Point(328, 36)
            Me.txtSearchDate.Size = New System.Drawing.Size(200, 24)
            Me.tabSearch.Controls.Add(Me.txtSearchDate)
            Me.lblSearchLot = New System.Windows.Forms.Label()
            Me.lblSearchLot.Location = New System.Drawing.Point(544, 12)
            Me.lblSearchLot.Size = New System.Drawing.Size(180, 20)
            Me.lblSearchLot.Text = "Lot / grave no.:"
            Me.tabSearch.Controls.Add(Me.lblSearchLot)
            Me.txtSearchLot = New System.Windows.Forms.TextBox()
            Me.txtSearchLot.Location = New System.Drawing.Point(544, 36)
            Me.txtSearchLot.Size = New System.Drawing.Size(180, 24)
            Me.tabSearch.Controls.Add(Me.txtSearchLot)
            Me.lblSearchStatus = New System.Windows.Forms.Label()
            Me.lblSearchStatus.Location = New System.Drawing.Point(740, 12)
            Me.lblSearchStatus.Size = New System.Drawing.Size(180, 20)
            Me.lblSearchStatus.Text = "Status:"
            Me.tabSearch.Controls.Add(Me.lblSearchStatus)
            Me.cboSearchStatus = New System.Windows.Forms.ComboBox()
            Me.cboSearchStatus.Location = New System.Drawing.Point(740, 36)
            Me.cboSearchStatus.Size = New System.Drawing.Size(180, 24)
            Me.cboSearchStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabSearch.Controls.Add(Me.cboSearchStatus)
            Me.chkSearchVeteran = New System.Windows.Forms.CheckBox()
            Me.chkSearchVeteran.Location = New System.Drawing.Point(936, 38)
            Me.chkSearchVeteran.Size = New System.Drawing.Size(160, 24)
            Me.chkSearchVeteran.Text = "Veterans only"
            Me.tabSearch.Controls.Add(Me.chkSearchVeteran)
            Me.btnSearch = New System.Windows.Forms.Button()
            Me.btnSearch.Location = New System.Drawing.Point(12, 74)
            Me.btnSearch.Size = New System.Drawing.Size(140, 32)
            Me.btnSearch.Text = "Search"
            Me.tabSearch.Controls.Add(Me.btnSearch)
            Me.btnSearchAll = New System.Windows.Forms.Button()
            Me.btnSearchAll.Location = New System.Drawing.Point(164, 74)
            Me.btnSearchAll.Size = New System.Drawing.Size(140, 32)
            Me.btnSearchAll.Text = "Show all"
            Me.tabSearch.Controls.Add(Me.btnSearchAll)
            Me.lblSearchCount = New System.Windows.Forms.Label()
            Me.lblSearchCount.Location = New System.Drawing.Point(320, 80)
            Me.lblSearchCount.Size = New System.Drawing.Size(700, 24)
            Me.tabSearch.Controls.Add(Me.lblSearchCount)
            Me.lstSearchResults = New System.Windows.Forms.ListBox()
            Me.lstSearchResults.Location = New System.Drawing.Point(12, 118)
            Me.lstSearchResults.Size = New System.Drawing.Size(1132, 420)
            Me.lstSearchResults.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.tabSearch.Controls.Add(Me.lstSearchResults)
            Me.lblSearchHint = New System.Windows.Forms.Label()
            Me.lblSearchHint.Location = New System.Drawing.Point(12, 550)
            Me.lblSearchHint.Size = New System.Drawing.Size(1132, 40)
            Me.lblSearchHint.AutoSize = False
            Me.lblSearchHint.Text = "Every box you fill in must match. Date matches birth, death or burial - type just a year (for example 1948) to find everyone with that year."
            Me.tabSearch.Controls.Add(Me.lblSearchHint)
            Me.lblMapSection = New System.Windows.Forms.Label()
            Me.lblMapSection.Location = New System.Drawing.Point(12, 12)
            Me.lblMapSection.Size = New System.Drawing.Size(500, 20)
            Me.lblMapSection.Text = "Section:"
            Me.tabMap.Controls.Add(Me.lblMapSection)
            Me.cboMapSection = New System.Windows.Forms.ComboBox()
            Me.cboMapSection.Location = New System.Drawing.Point(12, 36)
            Me.cboMapSection.Size = New System.Drawing.Size(500, 24)
            Me.cboMapSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabMap.Controls.Add(Me.cboMapSection)
            Me.lblLegendOccupied = New System.Windows.Forms.Label()
            Me.lblLegendOccupied.Location = New System.Drawing.Point(540, 36)
            Me.lblLegendOccupied.Size = New System.Drawing.Size(140, 24)
            Me.lblLegendOccupied.Text = "Occupied"
            Me.lblLegendOccupied.BackColor = System.Drawing.Color.LightCoral
            Me.lblLegendOccupied.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblLegendOccupied.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.tabMap.Controls.Add(Me.lblLegendOccupied)
            Me.lblLegendReserved = New System.Windows.Forms.Label()
            Me.lblLegendReserved.Location = New System.Drawing.Point(690, 36)
            Me.lblLegendReserved.Size = New System.Drawing.Size(140, 24)
            Me.lblLegendReserved.Text = "Reserved"
            Me.lblLegendReserved.BackColor = System.Drawing.Color.Khaki
            Me.lblLegendReserved.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblLegendReserved.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.tabMap.Controls.Add(Me.lblLegendReserved)
            Me.lblLegendAvailable = New System.Windows.Forms.Label()
            Me.lblLegendAvailable.Location = New System.Drawing.Point(840, 36)
            Me.lblLegendAvailable.Size = New System.Drawing.Size(140, 24)
            Me.lblLegendAvailable.Text = "Available"
            Me.lblLegendAvailable.BackColor = System.Drawing.Color.LightGreen
            Me.lblLegendAvailable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblLegendAvailable.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.tabMap.Controls.Add(Me.lblLegendAvailable)
            Me.lblLegendUnknown = New System.Windows.Forms.Label()
            Me.lblLegendUnknown.Location = New System.Drawing.Point(990, 36)
            Me.lblLegendUnknown.Size = New System.Drawing.Size(140, 24)
            Me.lblLegendUnknown.Text = "Unknown"
            Me.lblLegendUnknown.BackColor = System.Drawing.Color.LightGray
            Me.lblLegendUnknown.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
            Me.lblLegendUnknown.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.tabMap.Controls.Add(Me.lblLegendUnknown)
            Me.pnlMap = New System.Windows.Forms.Panel()
            Me.pnlMap.Location = New System.Drawing.Point(12, 74)
            Me.pnlMap.Size = New System.Drawing.Size(1132, 430)
            Me.pnlMap.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.pnlMap.BackColor = System.Drawing.Color.White
            Me.pnlMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
            Me.tabMap.Controls.Add(Me.pnlMap)
            Me.lblMapInfo = New System.Windows.Forms.Label()
            Me.lblMapInfo.Location = New System.Drawing.Point(12, 516)
            Me.lblMapInfo.Size = New System.Drawing.Size(1132, 60)
            Me.lblMapInfo.AutoSize = False
            Me.lblMapInfo.Text = "Click a grave on the map to select it."
            Me.lblMapInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.tabMap.Controls.Add(Me.lblMapInfo)
            Me.lblReport = New System.Windows.Forms.Label()
            Me.lblReport.Location = New System.Drawing.Point(12, 12)
            Me.lblReport.Size = New System.Drawing.Size(300, 20)
            Me.lblReport.Text = "Report:"
            Me.tabReports.Controls.Add(Me.lblReport)
            Me.cboReport = New System.Windows.Forms.ComboBox()
            Me.cboReport.Location = New System.Drawing.Point(12, 36)
            Me.cboReport.Size = New System.Drawing.Size(300, 24)
            Me.cboReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            Me.tabReports.Controls.Add(Me.cboReport)
            Me.btnReportGen = New System.Windows.Forms.Button()
            Me.btnReportGen.Location = New System.Drawing.Point(328, 32)
            Me.btnReportGen.Size = New System.Drawing.Size(150, 32)
            Me.btnReportGen.Text = "Make report"
            Me.tabReports.Controls.Add(Me.btnReportGen)
            Me.btnReportPreview = New System.Windows.Forms.Button()
            Me.btnReportPreview.Location = New System.Drawing.Point(490, 32)
            Me.btnReportPreview.Size = New System.Drawing.Size(170, 32)
            Me.btnReportPreview.Text = "Print preview"
            Me.tabReports.Controls.Add(Me.btnReportPreview)
            Me.btnReportPrint = New System.Windows.Forms.Button()
            Me.btnReportPrint.Location = New System.Drawing.Point(672, 32)
            Me.btnReportPrint.Size = New System.Drawing.Size(130, 32)
            Me.btnReportPrint.Text = "Print"
            Me.tabReports.Controls.Add(Me.btnReportPrint)
            Me.btnReportExport = New System.Windows.Forms.Button()
            Me.btnReportExport.Location = New System.Drawing.Point(814, 32)
            Me.btnReportExport.Size = New System.Drawing.Size(170, 32)
            Me.btnReportExport.Text = "Export as text..."
            Me.tabReports.Controls.Add(Me.btnReportExport)
            Me.btnLabelsPreview = New System.Windows.Forms.Button()
            Me.btnLabelsPreview.Location = New System.Drawing.Point(12, 74)
            Me.btnLabelsPreview.Size = New System.Drawing.Size(220, 32)
            Me.btnLabelsPreview.Text = "Grave labels preview"
            Me.tabReports.Controls.Add(Me.btnLabelsPreview)
            Me.btnLabelsPrint = New System.Windows.Forms.Button()
            Me.btnLabelsPrint.Location = New System.Drawing.Point(244, 74)
            Me.btnLabelsPrint.Size = New System.Drawing.Size(200, 32)
            Me.btnLabelsPrint.Text = "Print grave labels"
            Me.tabReports.Controls.Add(Me.btnLabelsPrint)
            Me.lblReportHint = New System.Windows.Forms.Label()
            Me.lblReportHint.Location = New System.Drawing.Point(460, 80)
            Me.lblReportHint.Size = New System.Drawing.Size(684, 24)
            Me.lblReportHint.Text = "Labels print one per grave (name, dates, location)."
            Me.tabReports.Controls.Add(Me.lblReportHint)
            Me.txtReport = New System.Windows.Forms.TextBox()
            Me.txtReport.Location = New System.Drawing.Point(12, 118)
            Me.txtReport.Size = New System.Drawing.Size(1132, 450)
            Me.txtReport.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Me.txtReport.Multiline = True
            Me.txtReport.ReadOnly = True
            Me.txtReport.ScrollBars = System.Windows.Forms.ScrollBars.Both
            Me.txtReport.WordWrap = False
            Me.txtReport.Font = New System.Drawing.Font("Consolas", 10.0!)
            Me.tabReports.Controls.Add(Me.txtReport)
            Me.Controls.Add(Me.mnuMain)
            Me.MainMenuStrip = Me.mnuMain
            Me.Text = "PlotKeeper - Small Cemetery Records"
            Me.ClientSize = New System.Drawing.Size(1180, 730)
            Me.MinimumSize = New System.Drawing.Size(980, 620)
            Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
            Me.ResumeLayout(False)
            Me.PerformLayout()
        End Sub

        Friend WithEvents mnuMain As System.Windows.Forms.MenuStrip
        Friend WithEvents mnuFile As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuHelp As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuOpenDb As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuOpenDemo As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuOpenReal As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuBackup As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuImportCsv As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuExportCsv As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuExit As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuAbout As System.Windows.Forms.ToolStripMenuItem
        Friend WithEvents mnuSep1 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents mnuSep2 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents mnuSep3 As System.Windows.Forms.ToolStripSeparator
        Friend WithEvents tabMain As System.Windows.Forms.TabControl
        Friend WithEvents tabCem As System.Windows.Forms.TabPage
        Friend WithEvents tabLots As System.Windows.Forms.TabPage
        Friend WithEvents tabGraves As System.Windows.Forms.TabPage
        Friend WithEvents tabOcc As System.Windows.Forms.TabPage
        Friend WithEvents tabSearch As System.Windows.Forms.TabPage
        Friend WithEvents tabMap As System.Windows.Forms.TabPage
        Friend WithEvents tabReports As System.Windows.Forms.TabPage
        Friend WithEvents lblStatus As System.Windows.Forms.Label
        Friend WithEvents lblCemList As System.Windows.Forms.Label
        Friend WithEvents lstCemeteries As System.Windows.Forms.ListBox
        Friend WithEvents btnCemNew As System.Windows.Forms.Button
        Friend WithEvents btnCemSave As System.Windows.Forms.Button
        Friend WithEvents btnCemDelete As System.Windows.Forms.Button
        Friend WithEvents lblCemName As System.Windows.Forms.Label
        Friend WithEvents txtCemName As System.Windows.Forms.TextBox
        Friend WithEvents lblCemTown As System.Windows.Forms.Label
        Friend WithEvents txtCemTown As System.Windows.Forms.TextBox
        Friend WithEvents lblCemState As System.Windows.Forms.Label
        Friend WithEvents txtCemState As System.Windows.Forms.TextBox
        Friend WithEvents lblCemNotes As System.Windows.Forms.Label
        Friend WithEvents txtCemNotes As System.Windows.Forms.TextBox
        Friend WithEvents lblCemHint As System.Windows.Forms.Label
        Friend WithEvents lblCemHint2 As System.Windows.Forms.Label
        Friend WithEvents lblSecList As System.Windows.Forms.Label
        Friend WithEvents lstSections As System.Windows.Forms.ListBox
        Friend WithEvents lblSecName As System.Windows.Forms.Label
        Friend WithEvents txtSecName As System.Windows.Forms.TextBox
        Friend WithEvents lblSecNotes As System.Windows.Forms.Label
        Friend WithEvents txtSecNotes As System.Windows.Forms.TextBox
        Friend WithEvents btnSecNew As System.Windows.Forms.Button
        Friend WithEvents btnSecSave As System.Windows.Forms.Button
        Friend WithEvents btnSecDelete As System.Windows.Forms.Button
        Friend WithEvents lblLotSection As System.Windows.Forms.Label
        Friend WithEvents cboLotSection As System.Windows.Forms.ComboBox
        Friend WithEvents lblLotList As System.Windows.Forms.Label
        Friend WithEvents lstLots As System.Windows.Forms.ListBox
        Friend WithEvents btnLotNew As System.Windows.Forms.Button
        Friend WithEvents btnLotSave As System.Windows.Forms.Button
        Friend WithEvents btnLotDelete As System.Windows.Forms.Button
        Friend WithEvents lblLotNo As System.Windows.Forms.Label
        Friend WithEvents txtLotNo As System.Windows.Forms.TextBox
        Friend WithEvents lblLotOwner As System.Windows.Forms.Label
        Friend WithEvents txtLotOwner As System.Windows.Forms.TextBox
        Friend WithEvents lblLotDeedNo As System.Windows.Forms.Label
        Friend WithEvents txtLotDeedNo As System.Windows.Forms.TextBox
        Friend WithEvents lblLotDeedDate As System.Windows.Forms.Label
        Friend WithEvents txtLotDeedDate As System.Windows.Forms.TextBox
        Friend WithEvents lblLotPrice As System.Windows.Forms.Label
        Friend WithEvents txtLotPrice As System.Windows.Forms.TextBox
        Friend WithEvents lblLotNotes As System.Windows.Forms.Label
        Friend WithEvents txtLotNotes As System.Windows.Forms.TextBox
        Friend WithEvents lblLotHint As System.Windows.Forms.Label
        Friend WithEvents lblDeedList As System.Windows.Forms.Label
        Friend WithEvents lstDeeds As System.Windows.Forms.ListBox
        Friend WithEvents lblDeedOwner As System.Windows.Forms.Label
        Friend WithEvents txtDeedOwner As System.Windows.Forms.TextBox
        Friend WithEvents lblDeedNo As System.Windows.Forms.Label
        Friend WithEvents txtDeedNo As System.Windows.Forms.TextBox
        Friend WithEvents lblDeedDate As System.Windows.Forms.Label
        Friend WithEvents txtDeedDate As System.Windows.Forms.TextBox
        Friend WithEvents lblDeedPrice As System.Windows.Forms.Label
        Friend WithEvents txtDeedPrice As System.Windows.Forms.TextBox
        Friend WithEvents lblDeedNotes As System.Windows.Forms.Label
        Friend WithEvents txtDeedNotes As System.Windows.Forms.TextBox
        Friend WithEvents btnDeedNew As System.Windows.Forms.Button
        Friend WithEvents btnDeedSave As System.Windows.Forms.Button
        Friend WithEvents btnDeedDelete As System.Windows.Forms.Button
        Friend WithEvents lblGraveLot As System.Windows.Forms.Label
        Friend WithEvents cboGraveLot As System.Windows.Forms.ComboBox
        Friend WithEvents lblGraveList As System.Windows.Forms.Label
        Friend WithEvents lstGraves As System.Windows.Forms.ListBox
        Friend WithEvents btnGraveNew As System.Windows.Forms.Button
        Friend WithEvents btnGraveSave As System.Windows.Forms.Button
        Friend WithEvents btnGraveDelete As System.Windows.Forms.Button
        Friend WithEvents lblGraveNo As System.Windows.Forms.Label
        Friend WithEvents txtGraveNo As System.Windows.Forms.TextBox
        Friend WithEvents lblGraveRow As System.Windows.Forms.Label
        Friend WithEvents txtGraveRow As System.Windows.Forms.TextBox
        Friend WithEvents lblGraveCol As System.Windows.Forms.Label
        Friend WithEvents txtGraveCol As System.Windows.Forms.TextBox
        Friend WithEvents lblGraveStatus As System.Windows.Forms.Label
        Friend WithEvents cboGraveStatus As System.Windows.Forms.ComboBox
        Friend WithEvents lblMarkerType As System.Windows.Forms.Label
        Friend WithEvents cboMarkerType As System.Windows.Forms.ComboBox
        Friend WithEvents lblMarkerCond As System.Windows.Forms.Label
        Friend WithEvents cboMarkerCondition As System.Windows.Forms.ComboBox
        Friend WithEvents lblPhotoPath As System.Windows.Forms.Label
        Friend WithEvents txtPhotoPath As System.Windows.Forms.TextBox
        Friend WithEvents btnPhotoBrowse As System.Windows.Forms.Button
        Friend WithEvents lblGraveNotes As System.Windows.Forms.Label
        Friend WithEvents txtGraveNotes As System.Windows.Forms.TextBox
        Friend WithEvents lblGraveHint As System.Windows.Forms.Label
        Friend WithEvents lblOccGrave As System.Windows.Forms.Label
        Friend WithEvents cboOccGrave As System.Windows.Forms.ComboBox
        Friend WithEvents lblOccList As System.Windows.Forms.Label
        Friend WithEvents lstOccupants As System.Windows.Forms.ListBox
        Friend WithEvents btnOccNew As System.Windows.Forms.Button
        Friend WithEvents btnOccSave As System.Windows.Forms.Button
        Friend WithEvents btnOccDelete As System.Windows.Forms.Button
        Friend WithEvents lblFirst As System.Windows.Forms.Label
        Friend WithEvents txtFirstName As System.Windows.Forms.TextBox
        Friend WithEvents lblMiddle As System.Windows.Forms.Label
        Friend WithEvents txtMiddleName As System.Windows.Forms.TextBox
        Friend WithEvents lblLast As System.Windows.Forms.Label
        Friend WithEvents txtLastName As System.Windows.Forms.TextBox
        Friend WithEvents lblMaiden As System.Windows.Forms.Label
        Friend WithEvents txtMaidenName As System.Windows.Forms.TextBox
        Friend WithEvents chkVeteran As System.Windows.Forms.CheckBox
        Friend WithEvents lblBranch As System.Windows.Forms.Label
        Friend WithEvents cboBranch As System.Windows.Forms.ComboBox
        Friend WithEvents lblBirth As System.Windows.Forms.Label
        Friend WithEvents txtBirthDate As System.Windows.Forms.TextBox
        Friend WithEvents lblDeath As System.Windows.Forms.Label
        Friend WithEvents txtDeathDate As System.Windows.Forms.TextBox
        Friend WithEvents lblBurial As System.Windows.Forms.Label
        Friend WithEvents txtBurialDate As System.Windows.Forms.TextBox
        Friend WithEvents lblAge As System.Windows.Forms.Label
        Friend WithEvents lblOccNotes As System.Windows.Forms.Label
        Friend WithEvents txtOccNotes As System.Windows.Forms.TextBox
        Friend WithEvents lblOccHint As System.Windows.Forms.Label
        Friend WithEvents lblSearchName As System.Windows.Forms.Label
        Friend WithEvents txtSearchName As System.Windows.Forms.TextBox
        Friend WithEvents lblSearchDate As System.Windows.Forms.Label
        Friend WithEvents txtSearchDate As System.Windows.Forms.TextBox
        Friend WithEvents lblSearchLot As System.Windows.Forms.Label
        Friend WithEvents txtSearchLot As System.Windows.Forms.TextBox
        Friend WithEvents lblSearchStatus As System.Windows.Forms.Label
        Friend WithEvents cboSearchStatus As System.Windows.Forms.ComboBox
        Friend WithEvents chkSearchVeteran As System.Windows.Forms.CheckBox
        Friend WithEvents btnSearch As System.Windows.Forms.Button
        Friend WithEvents btnSearchAll As System.Windows.Forms.Button
        Friend WithEvents lblSearchCount As System.Windows.Forms.Label
        Friend WithEvents lstSearchResults As System.Windows.Forms.ListBox
        Friend WithEvents lblSearchHint As System.Windows.Forms.Label
        Friend WithEvents lblMapSection As System.Windows.Forms.Label
        Friend WithEvents cboMapSection As System.Windows.Forms.ComboBox
        Friend WithEvents lblLegendOccupied As System.Windows.Forms.Label
        Friend WithEvents lblLegendReserved As System.Windows.Forms.Label
        Friend WithEvents lblLegendAvailable As System.Windows.Forms.Label
        Friend WithEvents lblLegendUnknown As System.Windows.Forms.Label
        Friend WithEvents pnlMap As System.Windows.Forms.Panel
        Friend WithEvents lblMapInfo As System.Windows.Forms.Label
        Friend WithEvents lblReport As System.Windows.Forms.Label
        Friend WithEvents cboReport As System.Windows.Forms.ComboBox
        Friend WithEvents btnReportGen As System.Windows.Forms.Button
        Friend WithEvents btnReportPreview As System.Windows.Forms.Button
        Friend WithEvents btnReportPrint As System.Windows.Forms.Button
        Friend WithEvents btnReportExport As System.Windows.Forms.Button
        Friend WithEvents btnLabelsPreview As System.Windows.Forms.Button
        Friend WithEvents btnLabelsPrint As System.Windows.Forms.Button
        Friend WithEvents lblReportHint As System.Windows.Forms.Label
        Friend WithEvents txtReport As System.Windows.Forms.TextBox
    End Class

End Namespace
