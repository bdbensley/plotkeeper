#!/usr/bin/env python3
import os, html
from reportlab.lib import colors
from reportlab.lib.enums import TA_CENTER, TA_JUSTIFY
from reportlab.lib.pagesizes import LETTER
from reportlab.lib.styles import ParagraphStyle, getSampleStyleSheet
from reportlab.lib.units import inch
from reportlab.platypus import (BaseDocTemplate, Frame, Image, PageBreak,
 PageTemplate, Paragraph, Spacer, Table, TableStyle)
from reportlab.platypus.tableofcontents import TableOfContents
HERE=os.path.dirname(os.path.abspath(__file__)); WS=os.path.dirname(HERE)
OUT=os.path.join(HERE,"plotkeeper-manual.pdf")
TERMS=open(os.path.join(WS,"plotkeeper","TERMS.txt")).read()
NAVY=colors.HexColor("#2E4A3A"); PALE=colors.HexColor("#E6EDE8")
ss=getSampleStyleSheet()
S={
 "ct":ParagraphStyle("ct",parent=ss["Title"],fontName="Times-Bold",fontSize=42,leading=48,textColor=NAVY),
 "cs":ParagraphStyle("cs",parent=ss["Normal"],fontName="Times-Italic",fontSize=15,leading=20,alignment=TA_CENTER),
 "cb":ParagraphStyle("cb",parent=ss["Normal"],fontName="Times-Roman",fontSize=13,leading=18,alignment=TA_CENTER),
 "h1":ParagraphStyle("h1",parent=ss["Heading1"],fontName="Times-Bold",fontSize=17,leading=21,textColor=NAVY,spaceBefore=6,spaceAfter=10),
 "h2":ParagraphStyle("h2",parent=ss["Heading2"],fontName="Times-Bold",fontSize=13.5,leading=17,textColor=colors.HexColor("#3A5A48"),spaceBefore=12,spaceAfter=6),
 "b":ParagraphStyle("b",parent=ss["Normal"],fontName="Times-Roman",fontSize=11.5,leading=16,alignment=TA_JUSTIFY,spaceAfter=7),
 "bul":ParagraphStyle("bul",parent=ss["Normal"],fontName="Times-Roman",fontSize=11.5,leading=16,leftIndent=22,bulletIndent=8,spaceAfter=4),
 "mono":ParagraphStyle("mono",parent=ss["Code"],fontName="Courier",fontSize=9,leading=12.5,leftIndent=14,spaceAfter=7),
 "cap":ParagraphStyle("cap",parent=ss["Normal"],fontName="Times-Italic",fontSize=10,leading=13,alignment=TA_CENTER,spaceAfter=10),
 "cell":ParagraphStyle("cell",parent=ss["Normal"],fontName="Times-Roman",fontSize=10.5,leading=14),
 "cellb":ParagraphStyle("cellb",parent=ss["Normal"],fontName="Times-Bold",fontSize=10.5,leading=14,textColor=colors.white),
 "toc1":ParagraphStyle("toc1",parent=ss["Normal"],fontName="Times-Roman",fontSize=12,leading=19,leftIndent=6),
}
class Doc(BaseDocTemplate):
 def afterFlowable(self,f):
  if isinstance(f,Paragraph):
   st=f.style.name
   if st=="h1": self.notify("TOCEntry",(0,f.getPlainText(),self.page))
def deco(c,d):
 c.saveState()
 if d.page>1:
  c.setFont("Times-Roman",9); c.setFillColor(colors.HexColor("#555555"))
  c.drawString(0.85*inch,10.55*inch,"PlotKeeper — Small Cemetery Records")
  c.drawRightString(7.65*inch,0.55*inch,"Page %d"%d.page)
 c.restoreState()
doc=Doc(OUT,pagesize=LETTER,leftMargin=0.85*inch,rightMargin=0.85*inch,topMargin=0.8*inch,bottomMargin=0.75*inch,
 title="PlotKeeper Manual",author="Brett Bensley and Mark Bensley")
frame=Frame(doc.leftMargin,doc.bottomMargin,doc.width,doc.height,id="f")
doc.addPageTemplates([PageTemplate(id="p",frames=[frame],onPage=deco)])
story=[]
def P(t,s="b"): story.append(Paragraph(t,S[s]))
def H(t): P(t,"h1")
def H2(t): P(t,"h2")
def B(t): story.append(Paragraph(t,S["bul"],bulletText="•"))
def SP(n=10): story.append(Spacer(1,n))
# Cover
SP(90); P("PlotKeeper","ct"); SP(6); P("Small Cemetery Records","cs"); SP(30)
P("Cemeteries, sections, lots and deeds,<br/>grave spaces, markers, and the people who rest in them","cs"); SP(50)
P("by Brett Bensley and Mark Bensley","cb"); SP(14)
P("Version 1.0 — December 2026<br/>For Windows and Linux (Gambas 3)","cb"); SP(60)
P("A record-keeping helper for the small cemetery.<br/>Not a substitute for the official plat map, deed book, or burial register.","cs")
story.append(PageBreak())
P("Contents","h2"); toc=TableOfContents(); toc.levelStyles=[S["toc1"]]; story.append(toc); story.append(PageBreak())

H("Chapter 1 — What PlotKeeper Is")
P("PlotKeeper keeps the records of a small cemetery in one place on your own computer: the cemeteries you tend, their sections, the lots and who owns them (with deed numbers, dates, and prices), each grave space with its status and marker condition, and the people buried in those spaces — including veterans, whose service deserves to be remembered and found again on Memorial Day.")
P("It works entirely offline. There are no accounts, no cloud, no advertising, and nothing is sent anywhere. Your records live in one SQLite database file that both the Windows and Linux editions read and write identically, so the file can travel between machines on a USB stick.")
P("<b>An important word first.</b> PlotKeeper is a helper, not the official record. It is not legal advice and not a substitute for the plat map, deed book, or burial register. Before selling a lot, digging a grave, or telling a family where someone lies, verify against the original documents and the grounds themselves. Old records contain errors; PlotKeeper faithfully keeps whatever is typed into it, right or wrong. See the Terms in the Appendix.")
H2("The shape of the records")
rows=[["Level","What it holds"],
["Cemetery","Name, town, state, notes. One database can hold several."],
["Section","A named part of a cemetery — North, Old Ground, Block A."],
["Lot","A numbered lot in a section, its owner, deed number and date, price paid."],
["Deed","Each ownership record for a lot, so transfers over the years stay on file."],
["Grave space","One space in a lot: number, map row and column, status, marker type and condition, photo note."],
["Occupant","The person: names including maiden name, birth, death and burial dates, veteran and branch, notes."]]
t=Table([[Paragraph(c,S["cellb"] if i==0 else S["cell"]) for c in r] for i,r in enumerate(rows)],colWidths=[1.5*inch,5.1*inch])
t.setStyle(TableStyle([("BACKGROUND",(0,0),(-1,0),NAVY),("ROWBACKGROUNDS",(0,1),(-1,-1),[colors.white,PALE]),("GRID",(0,0),(-1,-1),0.5,colors.HexColor("#999999")),("VALIGN",(0,0),(-1,-1),"TOP"),("TOPPADDING",(0,0),(-1,-1),5),("BOTTOMPADDING",(0,0),(-1,-1),5)]))
story.append(t); SP(6)
P("A grave space is always one of four statuses: <b>Occupied</b>, <b>Reserved</b>, <b>Available</b>, or <b>Unknown</b> — the honest answer for old ground where nobody is quite sure. Unknown is a useful status; it flags spaces to check before anyone promises them.")

H("Chapter 2 — Getting Started")
H2("Extract first")
P("Extract the zip to a real folder before running anything. Do not run PlotKeeper from inside the zip or a temporary preview folder — your database and backups can vanish with that folder.")
H2("Windows")
P("Open the extracted folder and run <b>PlotKeeper.exe</b>. Keep the <b>x86</b> and <b>x64</b> folders beside it; they hold the database engine. The program is not code-signed, so Windows may show a blue “Windows protected your PC” box the first time: choose <b>More info</b>, then <b>Run anyway</b>, for a copy you got from the authors. Settings live in plain <b>PlotKeeper.cfg</b> beside the program.")
H2("Linux")
P("You need Gambas 3 with the gb.gui, gb.form, gb.db, and gb.db.sqlite3 components (on Debian/Ubuntu: <font face='Courier'>sudo apt install gambas3</font>). Then, from the extracted folder:")
P("gbr3 plotkeeper.gambas&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;# your real records<br/>gbr3 plotkeeper.gambas demo&nbsp;&nbsp;# the fictional demo cemetery","mono")
P("Settings live in plain <b>plotkeeper.cfg</b> beside the program — a simple key=value file you may edit or delete.")
H2("Demo and real records")
P("Two databases ship in the folder. <b>plotkeeper.db</b> is clean and empty, ready for real records. <b>plotkeeper-demo.db</b> holds one fictional cemetery — Pleasant Valley Cemetery in Exampleton — with two sections, lots, grave spaces, invented occupants, two veterans, reserved and available spaces, and markers needing attention, so every screen, the map, search, and reports can be seen working before a single real name is typed. Demo data is never mixed into real records. The window title and status line always say which database is open, and whether it is the demo. Check that line before typing real records.")

H("Chapter 3 — Cemeteries and Sections")
P("Start on the <b>Cemeteries &amp; Sections</b> tab. Add the cemetery, then its sections. A small churchyard may need only one section; a township cemetery may have Old Ground, North Addition, and a veterans' row. Name sections the way the plat map names them, so the program and the paper agree.")
P("Deleting is guarded: the program tells you how many lots, spaces, and occupants hang below the record and asks before removing anything. Deleting a cemetery deletes everything under it. There is no undo — which is why Chapter 10 on backups matters.")

H("Chapter 4 — Lots, Owners, and Deeds")
P("On the <b>Lots &amp; Deeds</b> tab, each lot carries its number, current owner, deed number, deed date, and price paid. When a lot changes hands — sold, inherited, transferred back — add a deed record for the new owner rather than erasing the old one. The deed list becomes the lot's history, and the owners report (Chapter 8) reads from it.")
P("If you type a lot number that already exists in the section, PlotKeeper warns you and lets you decide. Duplicate numbers do occur in old grounds, sometimes honestly; the warning is there so a typing slip does not quietly create a second Lot 14.")
P("Prices are kept as plain numbers for the record. PlotKeeper does not do accounting, and a price typed here is only as good as the deed it came from.")

H("Chapter 5 — Grave Spaces and Markers")
P("The <b>Graves</b> tab holds one row per space: its lot, grave number, map row and column, status, marker type (upright stone, flat marker, obelisk, none, and so on), marker condition, a photo note (the file name or where the photograph is kept), and notes.")
P("Marker condition is worth keeping honestly — Good, Fair, Poor, Illegible, Fallen, Missing. The markers-needing-attention report gathers the poor ones into a work list for a Saturday with a brush, a level, and a bag of gravel.")
P("Row and column place the space on the section map (Chapter 7). Number rows and columns the way you would walk the ground, and the map will look like the ground. Two spaces may not share a map cell without a warning.")

H("Chapter 6 — Occupants")
P("The <b>Occupants</b> tab records the person: first, middle, last, and maiden names; birth, death, and burial dates; veteran flag and branch of service; and notes — funeral home, cause, family plot remarks, “stone reads 1879, register says 1880,” whatever the next caretaker should know.")
P("Dates may be partial. Old stones often give only a year, so <b>1879</b> and <b>1879-06</b> are accepted alongside full dates, and searches understand them. If a death date falls before a birth date, the program says so in plain words rather than saving nonsense silently.")
P("Mark veterans and their branch. The veterans report then produces the flag list for Memorial Day without a walk of every row — though the walk is still a good idea.")

H("Chapter 7 — Search and the Section Map")
P("The <b>Search</b> tab finds people by any part of a name (maiden names included), by death or burial date range, by lot number, veterans only, or by grave status — in any combination. A granddaughter asking for “Grandma Miller, died sometime in the fifties” is a name and a date range, and the answer comes with section, lot, and grave.")
shot=os.path.join(WS,"plotkeeper","screenshot-tab5.png")
if os.path.exists(shot):
 story.append(Image(shot,width=6.6*inch,height=6.6*inch*980/1624))
 P("Figure 1 — The section map: spaces coloured by status, surnames shown, markers needing attention flagged.","cap")
P("The <b>Map</b> tab draws a section as a grid from each space's row and column, coloured by status — occupied, reserved, available, unknown — with surnames and a flag on markers needing attention. Click a space to select it and open it on the Graves tab. Print the map before walking the ground; pencil corrections on paper, then type them in at home.")

H("Chapter 8 — Reports and Labels")
P("The <b>Reports</b> tab produces five reports, each printable and exportable as plain text:")
for x in ["<b>Occupants</b> — everyone on record, with dates and location.",
"<b>Available spaces</b> — what can honestly be offered, by section and lot.",
"<b>Veterans</b> — the flag list, with branch of service.",
"<b>Markers needing attention</b> — poor, illegible, fallen, and missing markers as a work list.",
"<b>Owners and deeds</b> — lot ownership and deed history."]:
 B(x)
P("<b>Grave labels</b> print in two columns — name, dates, section, lot, and grave — sized for a binder, a card file, or temporary markers while work is done on the ground. Check the first printed page against your printer before running a full set; printers differ, and label stock is not free.")

H("Chapter 9 — CSV Import and Export")
P("Records move in and out as flat CSV — one row per grave space with its occupant, lot, section, and cemetery — the shape a spreadsheet or an old typed list can be coaxed into. Export writes that file; import reads it, creating cemeteries, sections, lots, and spaces as needed and reusing ones that already match by name and number.")
P("Import is tolerant of the headings real lists use — Surname, DOB, DOD, Lot, Block, Vet, and their kin — and of comma, semicolon, tab, or pipe separators and quoted fields. If a file yields no usable rows, PlotKeeper says so and names the columns it found, so the heading to fix is obvious. Import only adds; it never updates or deletes existing occupants, so importing the same file twice doubles the people. Import into a backup copy first if the file is new to you.")
P("One example row, headings and all:")
P("Cemetery,Section,Lot,Grave,Status,Last,First,Birth,Death,Burial,Veteran,Branch,Marker,Condition<br/>Pleasant Valley,North,14,3,Occupied,Miller,Anna,1879,1954-06-02,1954-06-05,No,,Upright stone,Fair","mono")

H("Chapter 10 — Backups and Care of the File")
P("<b>File → Back up database now</b> writes a dated copy beside the database and never overwrites an earlier backup. Back up before a big typing session, after it, and before importing anything. Keep a copy somewhere other than this computer — a USB stick at home, a copy with the township clerk or church secretary. A cemetery's records are irreplaceable in a way a computer is not.")
P("Anyone who can open the database file can read it; there is no password. Treat the file, its backups, and exports with the same care as the deed book. If the file is ever damaged, restore the newest backup and re-enter what came after it — another reason backups should be frequent and dated.")
P("The database is ordinary SQLite. Other tools can read it, and the Windows and Linux editions share it exactly. Do not edit it with two copies of PlotKeeper at once from a shared folder; take turns, or work on a copy and swap files deliberately.")

H("Chapter 11 — A Worked Example")
P("Open the demo database and walk the tabs in order. On Cemeteries &amp; Sections, Pleasant Valley has North and Old Ground. On Lots &amp; Deeds, find a lot with two deeds — an original sale and a later transfer. On Graves, note the reserved and available spaces and one marker in poor condition. On Occupants, find the two veterans. Search the surname of an invented occupant with a date range around the death year. Open the Map for North and click an occupied space; the Graves tab opens on it. Finally, run the veterans report and the markers report, and print one page of labels. That is the whole program, exercised end to end on invented people, in about ten minutes.")

H("Chapter 12 — Troubleshooting")
rows=[["Symptom","What to check"],
["“Windows protected your PC”","The program is unsigned. More info → Run anyway, for a copy from the authors."],
["Database seems empty","Check the title/status line — you may have opened the clean real database, or the demo. File menu opens the other."],
["Import loaded nothing","Read the message: it names the columns found. Rename headings toward Chapter 9's example and retry."],
["Import doubled people","Import only adds. Restore the pre-import backup and import once."],
["Map looks wrong","Rows and columns on the Graves tab place each space. Fix the numbers to match the ground."],
["Duplicate warnings","A lot or grave number, or map cell, already exists. Save anyway only if the ground truly says so."],
["Printer labels misalign","Print one page on plain paper first; adjust printer margins before using label stock."]]
t=Table([[Paragraph(c,S["cellb"] if i==0 else S["cell"]) for c in r] for i,r in enumerate(rows)],colWidths=[2.0*inch,4.6*inch])
t.setStyle(TableStyle([("BACKGROUND",(0,0),(-1,0),NAVY),("ROWBACKGROUNDS",(0,1),(-1,-1),[colors.white,PALE]),("GRID",(0,0),(-1,-1),0.5,colors.HexColor("#999999")),("VALIGN",(0,0),(-1,-1),"TOP"),("TOPPADDING",(0,0),(-1,-1),5),("BOTTOMPADDING",(0,0),(-1,-1),5)]))
story.append(t)

H("Glossary")
for term,defn in [("Section","A named division of a cemetery."),
("Lot","A numbered parcel in a section, owned under a deed, holding grave spaces."),
("Grave space","One burial space within a lot."),
("Deed","The ownership record for a lot; PlotKeeper keeps each transfer."),
("Occupant","The person buried in a space."),
("Marker","The stone or plaque at a grave; its condition is tracked for repair lists."),
("Plat map","The official surveyed map of sections and lots. PlotKeeper's map is a helper, not the plat."),
("CSV","Comma-separated values: a plain-text table spreadsheets can read and write."),
("SQLite","The single-file database format PlotKeeper uses, shared by both editions.")]:
 P("<b>%s.</b> %s"%(term,defn))

H("Quick Reference")
for x in ["Extract the zip to a real folder; never run from inside the zip.",
"Demo: plotkeeper-demo.db (invented people). Real: plotkeeper.db (clean). Check the status line.",
"Order of entry: cemetery → section → lot → grave space → occupant.",
"Partial dates are fine: 1879 or 1879-06.",
"Search by name, date range, lot, veteran, or status; map click opens the space.",
"Reports: occupants, available, veterans, markers, owners; plus grave labels.",
"CSV import adds only — back up first, import once.",
"File → Back up database now, often, and keep a copy off this computer.",
"Verify against plat, deed book, and grounds before selling or digging."]:
 B(x)

H("Appendix — Terms of Use")
for para in TERMS.split("\n\n"):
 para=para.strip()
 if para: P(html.escape(para).replace("\n"," "))
SP(14)
P("PlotKeeper by Brett Bensley and Mark Bensley. If it helps your cemetery, contributions toward the work are welcome: Venmo @Brett-Bensley-2, or PayPal https://www.paypal.me/BrettBensley or bdbensley@gmail.com. Thank you — and thank you for tending the ground and the names on it.")
doc.multiBuild(story)
print("built",OUT,os.path.getsize(OUT))
