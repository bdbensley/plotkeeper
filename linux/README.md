PlotKeeper - Small Cemetery Records

by Brett Bensley and Mark Bensley

Keep the records of a small cemetery in one place: cemeteries and
their sections, lots and who owns them (with deed numbers, dates and
prices), grave spaces with their status and marker condition, and
the people buried in them - including veterans. Search by name,
date range, lot number or status; see a section as a coloured map
and click a space to open it; print occupant, available-space,
veteran, marker-attention and lot-owner reports, plus grave labels.

PlotKeeper is a record-keeping helper, not legal advice and not a
substitute for the official plat map, deed book or burial register.
Verify records, ownership and grave locations against the original
documents and the grounds themselves before selling a lot, digging,
or telling a family where someone lies. See TERMS.txt.

Privacy first

PlotKeeper works entirely offline. It has no network code, no
accounts, no cloud sync, no advertising and no tracking, and it
sends nothing anywhere. Your records live in one SQLite database
file on your own computer. Anyone who can open that file can read
it, so keep the file, your backups and your exports safe - and back
up regularly (File > Back up database now writes a dated copy),
keeping a copy somewhere other than this computer.

Getting started (Linux)

Extract the zip to a real folder first - do not run the program
from inside the zip or a temporary preview folder, or your data
files and backups can vanish with it.

You need Gambas 3 with the gb.gui, gb.form, gb.db and
gb.db.sqlite3 components (on Debian/Ubuntu: sudo apt install
gambas3). Then, from the extracted folder:


gbr3 plotkeeper.gambas            # your real records
gbr3 plotkeeper.gambas demo       # fictional demo cemetery
gbr3 plotkeeper.gambas /path/to/somefile.db


Your real records are plotkeeper.db beside the program if one is
already there (a clean, empty one is included), otherwise the last
database you opened (remembered in plotkeeper.cfg, a plain
key=value settings file beside the program - safe to edit or
delete), otherwise ~/plotkeeper-data/plotkeeper.db, created clean
and empty on first run.

The demo database (plotkeeper-demo.db) holds one fictional
cemetery, Pleasant Valley Cemetery in Exampleton: 2 sections,
6 lots, 12 grave spaces and 6 invented occupants, including two
veterans, reserved and available spaces, and markers needing
attention - so you can see the map, search and reports working.
Demo data is never mixed into your real records, and the demo
seeding refuses a database that already has records. The window
title and status line always say which database is open, and
whether it is the demo.

The same database file opens in the Windows version, and vice
versa - one set of records, either computer.

Recording your cemetery

Work down the tabs; each list on the left picks the record shown in
the form beside it. New starts a blank record, Save stores it,
Delete removes it (with a warning naming everything under it -
deleting a cemetery deletes its sections, lots, grave spaces,
occupants and deeds; there is no undo).

- Cemeteries & Sections: name, town, state, notes; then sections
  (North Hill, Block A, ...) belonging to a cemetery.
- Lots & Deeds: a lot belongs to a section and carries the lot
  number from the plat map, the current owner, and the deed
  number/date/price. Deed records keep the ownership history -
  one row per deed. If a section already has a lot with the same
  number, the program warns and asks before saving a second one.
- Graves: a grave space belongs to a lot. Status is Occupied,
  Reserved, Available or Unknown. Map row and column place the
  space on the Map tab (0 = not placed yet). Marker type and
  condition (Good, Fair, Poor, Leaning, Broken, Illegible, ...)
  feed the markers-needing-attention report. A photo file path can
  be noted. Duplicate grave numbers in a lot, and two spaces in
  the same map cell, draw a warning before saving.
- Occupants: the person in a grave space - first, middle, last
  and maiden names; birth, death and burial dates; veteran flag
  and branch of service. Dates may be partial: yyyy, yyyy-mm or
  yyyy-mm-dd, because old stones often give only a year. Age at
  death shows when it can be told ("about 83" for year-only
  dates).

Finding records

- Search tab: name words (every word must match first, middle,
  last, maiden or owner name), lot number, status, veterans only,
  and a death/burial date range. Partial range dates work: from
  1900 to 1950 finds deaths and burials in those years.
- Map tab: pick a section and its grave spaces are drawn by map
  row and column, coloured by status - blue Occupied, yellow
  Reserved, green Available, grey Unknown - with lot/grave numbers
  and occupant surnames. Click a space to select it, then Open
  selected grave jumps to it on the Graves tab. Spaces with no
  row/column are counted under the map, not drawn.

Reports, labels and printing

Reports tab: Occupants list, Available grave spaces, Veterans,
Markers needing attention, and Lot owners and deeds. Print report
prints through your normal printer dialog (or to PDF), Export as
text saves the same report to a file, and Print grave labels
prints a boxed label per grave space to cut apart for a card file
or a walk of the grounds.

CSV import and export

File > Export CSV writes one flat row per grave space and occupant
(spaces with no occupant appear once; lots with no grave spaces do
not appear - the owners report covers those). Columns:

cemetery,town,state,section,lot_no,owner_name,deed_no,deed_date,
grave_no,row_no,col_no,status,marker_type,marker_condition,
photo_path,first_name,middle_name,last_name,maiden_name,
birth_date,death_date,burial_date,veteran,branch,notes,
grave_notes,lot_notes,section_notes,cemetery_notes

File > Import CSV reads that format and tolerates real-world
spreadsheets: comma, semicolon, tab or pipe separators; variant
headings (Surname, First Name, DOB, DOD, Lot, Grave, Block, Vet,
and the like); a combined Name column ("Brown, Alice M"); quoted
fields; partial dates. Missing cemetery/section/lot/grave values
get friendly defaults (Imported cemetery / Main / lot 1 / grave 1)
so a simple name list still lands somewhere sensible. Existing
cemeteries, sections, lots and grave spaces are matched by name
and reused, not duplicated. A file with no recognizable columns,
or headings but no data rows, imports nothing and says so, naming
the columns it found - a zero-row import is never silent. Bad
dates are left blank with a warning, never guessed.

Example record (one CSV row): a veteran in North Hill, Lot 1,
Grave 1, map row 1 column 1 -

Pleasant Valley Cemetery (demo),Exampleton,IL,North Hill,1,
Harold Miller,D-101,1962-04-10,1,1,1,Occupied,Upright stone,
Good,,Harold,J,Miller,,1918-03-02,1989-11-20,1989-11-24,yes,
Army,Demo record.,,,,,

Backups

File > Back up database now writes a dated copy beside the
database (for example plotkeeper-backup-2026-12-31.db; a second
backup the same day gets -2, -3, ... and never overwrites). Copy
backups to a USB flash drive or another computer, and check now
and then that a backup opens (File > Open another database).

Your data file

One SQLite file, shared schema with the Windows version:

- cemeteries(id, name, town, state, notes)
- sections(id, cemetery_id, name, notes)
- lots(id, section_id, lot_no, owner_name, deed_no, deed_date,
  price_paid, notes)
- graves(id, lot_id, grave_no, row_no, col_no, status,
  marker_type, marker_condition, photo_path, notes)
- occupants(id, grave_id, first_name, middle_name, last_name,
  maiden_name, birth_date, death_date, burial_date, veteran,
  branch, notes)
- deeds(id, lot_id, owner_name, deed_no, deed_date, price_paid,
  notes)
- meta(key, value) - app='PlotKeeper', schema='1'

Dates are ISO text (yyyy, yyyy-mm or yyyy-mm-dd), veteran is 0/1,
status is Occupied/Reserved/Available/Unknown. To move your
records, copy the .db file. Settings live in plotkeeper.cfg beside
the program (plain key=value: last_db, last_tab, last_section_id).

Limits, plainly

- One database open at a time, one user at a time. Two people
  editing the same file at once (for example over a network
  share) can clash; take turns, and keep backups.
- The map is a row/column grid, not a survey: it shows the layout
  you recorded, not measured positions. Irregular grounds may need
  blank cells left between spaces.
- Photo paths are noted, not displayed, and the photo files
  themselves are not copied into the database.
- CSV export omits lots that have no grave spaces yet (see
  above); importing cannot delete or update an occupant already
  recorded - it adds. Check the import summary and warnings.
- Duplicate warnings ask, they do not forbid: two lots numbered
  alike can be saved if that is truly how the plat reads.

Terms

Plain English, in full in TERMS.txt and in the manual appendix:
the program is provided as-is, with no warranty of any kind; you
use it at your own risk; you are responsible for checking what it
records and reports, for verifying ownership and grave locations
against the original documents, and for your own backups; it is
not legal advice; and to the fullest extent permitted by law the
authors' liability is limited to the amount you paid for the
program, which may be nothing. By installing, copying or using
PlotKeeper you accept those terms.

If you would like to support the effort, contributions are welcome
via Venmo @Brett-Bensley-2, or PayPal
https://www.paypal.me/BrettBensley or bdbensley@gmail.com.
Contributions do not create a warranty or a support contract.

For programmers

The window is a designer-built form (FMain.form - open it in the
Gambas IDE and rearrange controls as you like; the project declares
Component=gb.gui, never a toolkit-specific variant). All rules live
in GUI-free Logic.module, all data access in Data.module, so the
headless tests exercise exactly the code the window uses:


cp .src/Data.module .src/Logic.module tests/.src/
gbc3 tests && gbx3 tests


Useful command lines: --seed-demo=FILE writes a fresh demo
database and exits; --seed-real=FILE writes a clean empty one;
--import-csv=IN.csv, --export-csv=OUT.csv,
--report=occupants|available|veterans|markers|owners with
--export-report=OUT.txt or --print-report-pdf=OUT.pdf, and
--export-labels=OUT.txt run those paths without dialogs;
--tab=N --screenshot=OUT.png captures the window.

Verified with Gambas 3.19.0: clean compile, 138/138 headless
tests, demo seeding, CSV export/import roundtrip (including
variant headings and the zero-row warning), reports and grave
labels as text, owners report to PDF, and GUI screenshots of all
eight tabs under a virtual display. A physical printer and typing
on a real desktop were not exercised here.
