# PlotKeeper — Small Cemetery Records

**by Brett Bensley and Mark Bensley**

Records for a small cemetery, churchyard or family plot, for Linux
(Gambas3) and Windows (VB.NET): cemeteries and sections, lots and
their deed history, graves with status and marker condition,
occupants with partial dates and veteran flags, search, a coloured
section map, reports, printable grave labels, and CSV import/export.
Works entirely offline; records live in one SQLite file on your own
computer, and the same file opens in both versions.

PlotKeeper is a record-keeping aid. It is **not a deed, title,
survey or official record**, and it does not prove who owns a lot or
who is buried where. Check the cemetery's own books before selling,
transferring or digging, and before telling a family what the
records say.

## Getting started (Windows)

Extract the zip to a real folder first — do not run the program from
inside the zip or a temporary preview folder, or your data files and
backups can vanish with it.

Run `PlotKeeper.exe`. It needs the .NET Framework 4.8 (already on
Windows 10 and 11; a free Microsoft update on Windows 7 SP1). Keep
the `x64` and `x86` folders beside the exe — they hold the SQLite
engine (`SQLite.Interop.dll`), and the program will not start
without them. The exe is not code-signed, so Windows SmartScreen may
show a "Windows protected your PC" prompt the first time: choose
**More info**, then **Run anyway**, for a copy you got from the
authors.

```
PlotKeeper.exe                 your real records
PlotKeeper.exe demo            fictional demo records
PlotKeeper.exe C:\path\to\somefile.db
```

Your real records are `plotkeeper.db` beside the program if one is
already there (a clean, empty one is included), otherwise
`%AppData%\PlotKeeper\plotkeeper.db`, created clean on first run.
Settings live in plain `PlotKeeper.cfg` beside the exe
(`database=` picks a different records file; edit it with Notepad).
There is no `.exe.config`. The demo database
(`plotkeeper-demo.db`) holds one fictional cemetery — 2 sections,
3 lots, 12 graves, 5 occupants, 3 deeds — so you can see search,
the map and the reports working. Demo data is kept in its own file,
never mixed into your real records, and seeding refuses a database
that already has records.

## Keeping records

Work left to right through the tabs; each level belongs to the one
before it:

- **Cemeteries & Sections** — name, town, state, notes; sections
  (old grounds, new grounds, a churchyard corner…) inside each.
- **Lots & Deeds** — lot number, owner, deed number/date, price
  paid; plus the deed history for the selected lot, so transfers
  over the years stay on record.
- **Graves** — grave number, map row/column, status (**Occupied /
  Reserved / Available / Unknown**), marker type and condition, and
  an optional marker-photo file path.
- **Occupants** — first/middle/last/maiden names, birth, death and
  burial dates, veteran flag and branch. Dates may be partial —
  `yyyy`, `yyyy-mm` or `yyyy-mm-dd` — because old stones and old
  books often give only a year. Age at death is shown only as
  exactly as the dates allow ("aged about 77 (partial dates)").
- **Search** — name (maiden names included), date or just a year,
  lot/grave number, veterans only, status. Every box you fill in
  must match.
- **Map** — the selected section drawn as a grid, coloured by
  status (red occupied, yellow reserved, green available, grey
  unknown). Click a grave to select it; it is also selected on the
  Graves tab. Graves without map rows/columns are laid out in order.
- **Reports** — all occupants, available graves, veterans, markers
  needing attention, lot owners. Print preview, print, export as
  text, and print grave labels (one per grave: name, dates,
  location) for marker or plot labels.

Deletes always ask first and take their children with them (deleting
a cemetery deletes its sections, lots, graves, occupants and deeds).
Duplicate warnings appear when a lot/grave number or an occupant
name-and-dates already exists — you may still save, for the cases
where the duplicate is real. Errors are friendly sentences, never
raw exception dialogs.

## CSV import/export

**File → Export CSV** writes one flat row per grave/occupant.
**File → Import CSV** reads the same shape back, creating or reusing
cemeteries, sections, lots and graves by name/number. Headings are
tolerant — case, spaces and common synonyms (`Lot #`, `Surname`,
`Born`, `Vet`…) are understood, and comma, semicolon, tab and pipe
delimiters are detected. A file with no recognisable headings, or
headings but no data, gets a friendly message naming the columns
PlotKeeper looks for — never a silent zero-row import. Back up first
(**File → Back up database now**, which writes a dated copy beside
the database), and keep a copy somewhere other than this computer.

Example (one header row, one row per grave/occupant):

```
cemetery,town,state,section,lot_no,owner_name,deed_no,deed_date,price_paid,grave_no,row_no,col_no,status,marker_type,marker_condition,photo_path,first_name,middle_name,last_name,maiden_name,birth_date,death_date,burial_date,veteran,branch,notes
Pleasant Hollow,Exampleton,IL,Section A,A-1,Hartley Family,D-101,1928-04-12,40.00,1,1,1,Occupied,Headstone,Good,,Walter,James,Hartley,,1879-03-02,1948-06-15,1948-06-18,1,Army,
Pleasant Hollow,Exampleton,IL,Section A,A-1,Hartley Family,D-101,1928-04-12,40.00,4,1,4,Available,,,,,,,,,,,,0,,
```

## Your data file

One SQLite file, shared schema with the Linux version:

- `cemeteries(id, name, town, state, notes)`
- `sections(id, cemetery_id, name, notes)`
- `lots(id, section_id, lot_no, owner_name, deed_no, deed_date, price_paid, notes)`
- `graves(id, lot_id, grave_no, row_no, col_no, status, marker_type, marker_condition, photo_path, notes)`
- `occupants(id, grave_id, first_name, middle_name, last_name, maiden_name, birth_date, death_date, burial_date, veteran, branch, notes)`
- `deeds(id, lot_id, owner_name, deed_no, deed_date, price_paid, notes)`
- `meta(key, value)` — `app='PlotKeeper'`, `schema='1'`

Dates are ISO text with partial `yyyy` / `yyyy-mm` allowed; status
is Occupied/Reserved/Available/Unknown; veteran is 0/1. To move your
records, copy the `.db` file. To back them up, use **File → Back up
database now** or copy the file — and test that a backup restores
before you need it. Anyone who can open the file can read it, so
keep it and every export private.

## Terms

Plain English, in full in `TERMS.txt`: the program is provided
**as-is, with no warranty of any kind**; you use it at your own
risk; you are responsible for checking what it records and reports
and for your own backups; it is not a legal record, deed or survey;
and to the fullest extent permitted by law the authors are not
liable for any damages from using it. By installing, copying or
using PlotKeeper you accept those terms.

If you would like to support the effort, contributions are welcome
via Venmo **@Brett-Bensley-2**, or PayPal
https://www.paypal.me/BrettBensley or bdbensley@gmail.com.
Contributions do not create a warranty or a support contract.

## For programmers

Visual Basic .NET, WinForms, targeting .NET Framework 4.8 so the
same exe runs on Windows 7 SP1, 10 and 11. The window is a
designer-built form (`FMain.Designer.vb` — open it in Visual Studio
2019/2022 and rearrange controls as you like; every control is
declared there). All rules live in GUI-free `Logic.vb`, all data
access in `Db.vb` (written against System.Data.Common), so the
headless tests link the exact same sources and exercise the code
the window uses:

```
dotnet run --project PlotKeeper.Tests -c Release
```

103 checks — partial dates and age, duplicate warnings, CSV
delimiter/heading variants and friendly zero-row errors, search,
map-grid geometry, reports/labels/config/backup naming, schema
exactness, CRUD and cascade delete, CSV import reuse, backup
roundtrip, and demo counts — hand-computed expected values, exit
code 0 = all pass. The tests also generate databases:
`--seed-demo <path>` and `--create-clean <path>`; the app itself
accepts the same switches.

Verified here: clean Release build (0 warnings, 0 errors), 103/103
headless tests on .NET 8 against the same SQL and schema, designer
bounds checked for overlaps at 980/1180/1400 px widths (none), and
the staged package listed with both `x86` and `x64`
`SQLite.Interop.dll` folders present. The Windows GUI, map drawing
and printing were **not** run here (built on Linux): on first run,
please check that the window opens, the demo database loads from
**File → Open demo database**, a new occupant saves and reopens,
search finds them, the Map tab colours and click-selects, and
**Print preview** (report and grave labels) reaches your printer.

## Download
Release v1.0 assets: Windows zip, Linux zip, Windows source zip, Linux source zip, manual PDF. Extract to a real folder first; try the fictional demo before entering real records.

## License
Dual-licensed under MIT or Apache-2.0, at your option; source code is included in the release. The plain-English terms in TERMS.txt supplement the licenses. PlotKeeper is a record-keeping aid, not a deed, title, survey or official record — verify against the cemetery's own books and grounds.
