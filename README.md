# FileAnalyzer

FileAnalyzer analyzes text-based documents (`.txt`, `.docx`, `.pdf`, `.xlsx`) and reports word and punctuation statistics. It is a .NET 10 solution with two front ends that share the same business logic:

- **FileAnalyzer.WinForms**: a Windows Forms desktop application (the main application of this repository)
- **FileAnalyzer.ConsoleApp**: the original console application

All reading and analysis code lives in a separate class library, **FileAnalyzer.Core**, so it is written once and reused by both applications (and later by a worker service).

![Main window](docs/screenshots/main-window.png)

## Contents

- [Features](#features)
- [Screenshots](#screenshots)
- [Architecture](#architecture)
- [Requirements](#requirements)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Files created at runtime](#files-created-at-runtime)
- [Analysis rules](#analysis-rules)
- [Extending the application](#extending-the-application)
- [Tests](#tests)
- [Known limitations](#known-limitations)
- [AI assistance](#ai-assistance)

## Features

### Sign-in

- The application starts with a **sign-in** screen; new users can **create an account** on the same form.
- Passwords are never stored in plain text: they are hashed with **PBKDF2-HMAC-SHA256** (600,000 iterations, random salt).
- **Logout** returns to the sign-in screen with a fresh main window.

### Documents folder and file types

- The documents folder is read from `appsettings.json` and created on startup if it does not exist.
- A **file type** list (`All`, `.docx`, `.pdf`, `.txt`, `.xlsx`) is generated from the registered file readers.
- Matching files are listed with **name, size and last modified date**. If no file matches, an informative message is shown in the list area.
- **Refresh** reloads the list. The folder is also **watched**: added, deleted, changed or renamed files appear in the list automatically.

### Choosing files

Documents can be chosen in three ways, and each way supports **multiple files**:

1. **Document list**: select one or more files (Ctrl / Shift / Ctrl+A) and click **Analyze**, double-click a file or press Enter.
2. **Browse**: opens a file dialog in the documents folder, filtered to the selected file type.
3. **Drag and drop**: drop files anywhere on the main window. Unsupported files are reported with the list of supported types; folders are ignored.

### Analysis

- Reading and analysis run in the background with `async/await`; the window stays responsive and a **progress bar** shows the current stage.
- Results are shown in tables (`DataGridView`):
  - total and **distinct** word counts
  - **repeated words**, sorted from the most to the least frequent
  - every **punctuation mark** and how many times it occurs
- **Multiple files** are analyzed together: progress shows "Analyzing 2 of 5", results are combined, and files that cannot be read are skipped and listed with a short reason afterwards.

### Export

- Results (single or combined) can be exported with a **Save As** dialog as **JSON**, **CSV** or **Excel** (`.xlsx` with Summary, Words and Punctuation sheets).
- The dialog opens in the configured export folder with a suggested file name.

### Settings

- The **Settings** screen lets the user change the documents folder with a folder browser.
- The change is applied immediately (list, folder watching and the Browse dialog) and is kept after logout and restart.

### Error handling and logging

- Missing, empty, corrupted or unsupported files, inaccessible folders and invalid settings show a clear message; the application does not crash.
- Important operations and all errors are logged with **Serilog** to a daily file, for example `Logs/log-20261217.txt`:

  ```
  [2026-12-17 14:32:10] INFO - File analyzed successfully: report.txt (412 ms)
  [2026-12-17 14:33:05] ERROR - Failed to read pdf file: scan.pdf
  ```

- Log files older than a configurable number of days are deleted on startup.

## Screenshots

| Sign-in | Batch analysis |
|---|---|
| ![Sign-in](docs/screenshots/login.png) | ![Batch analysis](docs/screenshots/batch-analysis.png) |

| Analysis in progress | Export |
|---|---|
| ![Analysis in progress](docs/screenshots/progress.png) | ![Export dialog](docs/screenshots/export-dialog.png) |

| Settings | Unsupported file |
|---|---|
| ![Settings](docs/screenshots/settings.png) | ![Unsupported file warning](docs/screenshots/unsupported-file.png) |

| Empty file | Unsupported files are not listed |
|---|---|
| ![Empty file warning](docs/screenshots/empty-file.png) | ![The .jpg file in the folder is not listed](docs/screenshots/supported-files-only.png) |

**Tests**

![Tests](docs/screenshots/tests.png)

**Log file**

![Log file](docs/screenshots/log-file.png)

## Architecture

```
FileAnalyzer.slnx
├── src/
│   ├── FileAnalyzer.Core/          Class library (net10.0), no UI dependencies
│   │   ├── Readers/                IFileReader, Txt/Docx/Pdf/XlsxFileReader, FileReaderFactory
│   │   ├── Analysis/               TextAnalyzer, PunctuationAnalyzer, StopWords,
│   │   │                           DocumentAnalysisService, BatchAnalysisService
│   │   ├── Documents/              DocumentFolderService, DocumentFolderWatcher
│   │   ├── Export/                 IResultExporter, ResultExporterBase, JSON / CSV / Excel exporters
│   │   ├── Authentication/         AuthService, PasswordHasher, TxtUserRepository
│   │   ├── Models/                 Immutable result types (records)
│   │   ├── Exceptions/             FileAnalyzerException and derived types
│   │   └── DependencyInjection/    AddFileAnalyzerCore()
│   ├── FileAnalyzer.WinForms/      Windows Forms UI (net10.0-windows)
│   │   ├── Program.cs              Composition root: configuration, DI, Serilog, global error handlers
│   │   ├── Views/                  LoginForm, MainForm, SettingsForm
│   │   ├── Presentation/           Display helpers (file type options, formatting)
│   │   ├── Settings/               UserSettingsStore
│   │   └── Logging/                Serilog setup
│   └── FileAnalyzer.ConsoleApp/    Console UI
└── tests/
    └── FileAnalyzer.Core.Tests/    xUnit tests for Core
```

Key design decisions:

- **Core does not know about any UI.** It returns data and throws meaningful exceptions; the applications decide how to show them. Dependencies only point towards Core: `WinForms → Core`, `ConsoleApp → Core`, `Tests → Core`.
- **Forms contain no reading or analysis logic.** They call Core services, which they receive through constructor injection (`Microsoft.Extensions.DependencyInjection`).
- **Extensible by adding classes.** File readers and exporters are discovered by assembly scanning. The file type list, dialog filters, drag-and-drop check and export formats are all generated from them; nothing is hard-coded in the UI.
- **Core stays synchronous.** The UI moves long work to the background with `Task.Run` and receives progress through `IProgress<T>`.
- **Errors are handled at the UI boundary** by exception type; global handlers catch anything unexpected so the application keeps running.

## Requirements

- Windows 10 or later
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2026 (with the *.NET desktop development* workload), or the `dotnet` CLI

## Getting started

```bash
git clone https://github.com/ahmetkamac16/FileAnalyzerWinForm.git
cd FileAnalyzerWinForm
```

**Visual Studio**

1. Open `FileAnalyzer.slnx`.
2. Right-click **FileAnalyzer.WinForms** → **Set as Startup Project**.
3. Press **F5**, create an account on the sign-in screen and sign in.
4. Put some `.txt`, `.docx`, `.pdf` or `.xlsx` files into the documents folder (`C:\FileAnalyzer\Documents` by default).

**Command line**

```bash
dotnet build FileAnalyzer.slnx
dotnet run --project src/FileAnalyzer.WinForms
dotnet run --project src/FileAnalyzer.ConsoleApp
dotnet test FileAnalyzer.slnx
```

## Configuration

Settings are read from `appsettings.json` next to the executable:

```json
{
  "FileAnalyzer": {
    "DocumentsFolder": "C:\\FileAnalyzer\\Documents",
    "ExportFolder": "C:\\FileAnalyzer\\Exports",
    "LogRetentionDays": 30,
    "StopWords": [ "ve", "ile", "ama", "ancak", "..." ]
  }
}
```

| Key | Description |
|---|---|
| `DocumentsFolder` | Folder that is listed and watched. Required. |
| `ExportFolder` | Default folder of the export dialog (WinForms) and target folder of exports (console). Required. |
| `LogRetentionDays` | Log files older than this many days are deleted on startup (default 30). |
| `StopWords` | Conjunctions excluded from word counts. If empty, a built-in Turkish list is used. |

`appsettings.json` holds the defaults and is never modified by the application. When the user changes the documents folder on the Settings screen, the new value is written to **`usersettings.json`** in the same folder. This file is loaded after `appsettings.json` and overrides its values; delete it to return to the defaults.

## Files created at runtime

All of these are created next to the executable (for example `src/FileAnalyzer.WinForms/bin/Debug/net10.0-windows/`) and are excluded from Git:

| Path | Content |
|---|---|
| `Logs/log-yyyyMMdd.txt` | Daily log files |
| `Users/users.txt` | User accounts (`username\|iterations\|salt\|hash`), never plain-text passwords |
| `usersettings.json` | Settings changed by the user |

## Analysis rules

- Words are lowercased with Turkish rules (`Kitap` = `kitap`, `IRMAK` → `ırmak`).
- Suffixes after an apostrophe are removed (`Bursa'ya` → `bursa`).
- Numbers and conjunctions (`ve`, `ile`, `ama`, `ancak`, ...) are excluded.
- A repeated word is a word that occurs more than once. Words are sorted by count (descending), ties in Turkish alphabetical order.
- A punctuation mark is any character for which `char.IsPunctuation` returns true.
- From Excel files only non-empty text cells are read; numbers and dates are ignored.

## Extending the application

**A new file type** only needs a new reader class in `FileAnalyzer.Core/Readers`:

```csharp
public class CsvFileReader : IFileReader
{
    public string SupportedExtension => ".csv";

    public string ReadText(string filePath) => File.ReadAllText(filePath);
}
```

It is registered automatically and appears in the file type list, the Browse filter, drag-and-drop and the console menu.

**A new export format** only needs a class that derives from `ResultExporterBase` and implements `WriteFile`. It appears in the export dialog and the console export menu automatically.

## Tests

`FileAnalyzer.Core.Tests` contains **122 xUnit tests** for the Core library, including:

- text and punctuation analysis rules
- all file readers (files are generated during the test)
- single and batch analysis, progress reporting and skipped files
- the documents folder service and the folder watcher (debounce, ignored extensions, stop)
- JSON, CSV and Excel exporters
- authentication (password hashing with a known PBKDF2 test vector, user repository, sign-in rules)
- dependency injection registration

```bash
dotnet test FileAnalyzer.slnx
```

The Windows Forms UI is tested manually.

## Known limitations

- `.txt` files are read as UTF-8; files saved with a legacy encoding (for example Windows-1254) may show wrong Turkish characters.
- Scanned PDFs without a text layer contain no readable text (no OCR).
- User accounts are stored in a local text file; there is no database.

## AI assistance

AI tools were used during development as a guide; every line of code was written and reviewed by the developer. The rules and project knowledge given to the AI assistant are kept up to date in [`CLAUDE.md`](CLAUDE.md).