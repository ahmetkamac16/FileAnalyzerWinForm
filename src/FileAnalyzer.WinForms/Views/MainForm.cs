using System.Diagnostics;
using FileAnalyzer.Core.Analysis;
using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;
using FileAnalyzer.WinForms.Presentation;
using Microsoft.Extensions.Logging;
using FileAnalyzer.Core.Export;
using FileAnalyzer.Core.Options;
using Microsoft.Extensions.Options;
using FileAnalyzer.WinForms.Settings;

namespace FileAnalyzer.WinForms.Views
{
    public partial class MainForm : Form
    {
        private readonly FileReaderFactory _readerFactory;
        private readonly DocumentFolderService _folderService;
        private readonly DocumentAnalysisService _analysisService;
        private readonly DocumentFolderWatcher _folderWatcher;
        private readonly IReadOnlyList<IResultExporter> _exporters;
        private readonly string _exportFolder;
        private readonly ILogger<MainForm> _logger;

        private bool _isBusy;
        private AnalysisResult? _lastResult;
        private readonly UserSettingsStore _userSettingsStore;
        private readonly Func<SettingsForm> _createSettingsForm;

        public MainForm(
            FileReaderFactory readerFactory,
            DocumentFolderService folderService,
            DocumentAnalysisService analysisService,
            DocumentFolderWatcher folderWatcher,
            IEnumerable<IResultExporter> exporters,
            UserSettingsStore userSettingsStore,
            Func<SettingsForm> createSettingsForm,
            IOptions<FileAnalyzerOptions> options,
            ILogger<MainForm> logger)
        {
            InitializeComponent();
            EnableFileDrop(this);
            _readerFactory = readerFactory;
            _folderService = folderService;
            _analysisService = analysisService;
            _folderWatcher = folderWatcher;
            _exporters = exporters.OrderBy(exporter => exporter.FormatName).ToList();
            _userSettingsStore = userSettingsStore;
            _createSettingsForm = createSettingsForm;
            _exportFolder = options.Value.ExportFolder;
            _logger = logger;

            _folderWatcher.DocumentsChanged += FolderWatcher_DocumentsChanged;
        }

        public bool LogoutRequested { get; private set; }

        // Events

        private void MainForm_Load(object? sender, EventArgs e)
        {
            ShowDocumentsFolderPath();

            foreach (FileTypeOption option in FileTypeOption.CreateAll(_readerFactory.SupportedExtensions))
            {
                cmbFileType.Items.Add(option);
            }

            cmbFileType.SelectedIndex = 0;
            StartWatchingDocumentsFolder();
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isBusy)
            {
                e.Cancel = true;
                MessageBox.Show("Please wait until the analysis is finished.", "Analysis in Progress",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _folderWatcher.DocumentsChanged -= FolderWatcher_DocumentsChanged;
            _folderWatcher.Stop();
        }

        private void cmbFileType_SelectedIndexChanged(object? sender, EventArgs e) => LoadDocuments();

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadDocuments();

        private void lvDocuments_SelectedIndexChanged(object? sender, EventArgs e) => UpdateActionButtons();

        private async void lvDocuments_ItemActivate(object? sender, EventArgs e) => await AnalyzeSelectedDocumentAsync();

        private async void btnAnalyze_Click(object? sender, EventArgs e) => await AnalyzeSelectedDocumentAsync();

        private async void btnBrowse_Click(object? sender, EventArgs e)
        {
            if (cmbFileType.SelectedItem is not FileTypeOption option)
            {
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Select a document to analyze",
                Filter = option.ToFileDialogFilter(),
                InitialDirectory = _folderService.FolderPath,
                RestoreDirectory = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await AnalyzeExternalFileAsync(dialog.FileName);
        }
        private void Control_DragEnter(object? sender, DragEventArgs e)
        {
            bool hasFiles = e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
            e.Effect = hasFiles && !_isBusy ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private async void Control_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is not string[] paths || paths.Length == 0)
            {
                return;
            }

            // Let Windows finish the drop first; otherwise a message box here would freeze File Explorer.
            await Task.Yield();

            if (paths.Length > 1)
            {
                ShowWarning("Please drop a single file. Only one document can be analyzed at a time.");
                return;
            }

            if (Directory.Exists(paths[0]))
            {
                ShowWarning("Folders cannot be analyzed. Please drop a single file.");
                return;
            }

            await AnalyzeExternalFileAsync(paths[0]);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void FolderWatcher_DocumentsChanged(object? sender, EventArgs e)
        {
            // Raised on a background thread: controls may only be touched on the UI thread.
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                BeginInvoke(RefreshDocumentsFromWatcher);
            }
            catch (InvalidOperationException)
            {
                // The form was closed between the check above and BeginInvoke; there is nothing to refresh.
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using SettingsForm settingsForm = _createSettingsForm();
            settingsForm.DocumentsFolder = _folderService.FolderPath;

            if (settingsForm.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            ChangeDocumentsFolder(settingsForm.DocumentsFolder);
        }

        // Document List
        private void LoadDocuments()
        {
            if (cmbFileType.SelectedItem is not FileTypeOption option)
            {
                return;
            }

            string? selectedPath = GetSelectedDocument()?.FullPath;

            lvDocuments.BeginUpdate();
            lvDocuments.Items.Clear();

            try
            {
                if (_folderService.EnsureFolderExists())
                {
                    _logger.LogInformation("Documents folder created: {FolderPath}", _folderService.FolderPath);
                    StartWatchingDocumentsFolder();
                }

                IReadOnlyList<DocumentInfo> documents = _folderService.GetDocuments(option.Extensions);

                foreach (DocumentInfo document in documents)
                {
                    var item = new ListViewItem(document.Name) { Tag = document };
                    item.SubItems.Add(DisplayFormatter.FormatSize(document.SizeInBytes));
                    item.SubItems.Add(DisplayFormatter.FormatDate(document.LastModified));
                    lvDocuments.Items.Add(item);

                    if (string.Equals(document.FullPath, selectedPath, StringComparison.OrdinalIgnoreCase))   // yeni
                    {
                        item.Selected = true;
                    }
                }

                ShowListMessage(documents.Count == 0
                    ? $"No {string.Join(", ", option.Extensions)} files found in the documents folder."
                    : null);
            }
            catch (DocumentFolderAccessException ex)
            {
                _logger.LogError(ex, "Documents could not be listed: {FolderPath}", ex.FolderPath);
                ShowListMessage($"The documents folder could not be accessed:{Environment.NewLine}{ex.FolderPath}");
            }
            finally
            {
                lvDocuments.EndUpdate();
                UpdateActionButtons();
            }
        }

        private void ShowListMessage(string? message)
        {
            lblEmptyFolder.Text = message ?? string.Empty;
            lblEmptyFolder.Visible = message != null;
        }

        private void StartWatchingDocumentsFolder()
        {
            try
            {
                _folderWatcher.Start(_folderService.FolderPath, _readerFactory.SupportedExtensions);
                _logger.LogInformation("Watching documents folder: {FolderPath}", _folderService.FolderPath);
            }
            catch (DocumentFolderAccessException ex)
            {
                _logger.LogWarning(ex, "Documents folder could not be watched: {FolderPath}", ex.FolderPath);
            }
        }

        private void RefreshDocumentsFromWatcher()
        {
            LoadDocuments();

            if (!_isBusy)
            {
                lblStatus.Text = $"Document list updated automatically: {lvDocuments.Items.Count} file(s)";
            }
        }

        private DocumentInfo? GetSelectedDocument() =>
            lvDocuments.SelectedItems.Count == 1 ? lvDocuments.SelectedItems[0].Tag as DocumentInfo : null;

        private void ShowDocumentsFolderPath()
        {
            lblDocumentsFolder.Text = $"Documents: {_folderService.FolderPath}";
        }

        private void ChangeDocumentsFolder(string newFolder)
        {
            string oldFolder = _folderService.FolderPath;

            if (string.Equals(newFolder, oldFolder, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            try
            {
                _userSettingsStore.SaveDocumentsFolder(newFolder);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                _logger.LogError(ex, "Settings could not be saved to {FileName}", UserSettingsStore.FileName);
                MessageBox.Show("The settings could not be saved, so the documents folder was not changed.",
                    "Settings Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _folderService.ChangeFolder(newFolder);
            _logger.LogInformation("Documents folder changed from {OldFolder} to {NewFolder}", oldFolder, newFolder);

            ShowDocumentsFolderPath();
            StartWatchingDocumentsFolder();
            LoadDocuments();
            lblStatus.Text = $"Documents folder changed: {lvDocuments.Items.Count} file(s)";
        }

        // Analyze
        private async Task AnalyzeSelectedDocumentAsync()
        {
            if (GetSelectedDocument() is not DocumentInfo document)
            {
                return;
            }

            await AnalyzeAsync(document.FullPath);
        }

        private async Task AnalyzeExternalFileAsync(string filePath)
        {
            if (!_readerFactory.IsSupported(filePath))
            {
                string fileName = Path.GetFileName(filePath);
                _logger.LogWarning("Unsupported file selected: {FileName}", fileName);
                ShowWarning($"'{fileName}' is not a supported file type.{Environment.NewLine}" +
                            $"Supported types: {string.Join(", ", _readerFactory.SupportedExtensions)}");
                return;
            }

            await AnalyzeAsync(filePath);
        }

        private async Task AnalyzeAsync(string filePath)
        {
            if (_isBusy)
            {
                return;
            }

            string fileName = Path.GetFileName(filePath);
            string finalStatus = $"Analysis failed: {fileName}";
            var progress = new Progress<AnalysisStage>(ShowProgress);
            var stopwatch = Stopwatch.StartNew();

            SetBusy(true);

            try
            {
                AnalysisResult result = await Task.Run(() => _analysisService.Analyze(filePath, progress));

                ShowResult(result);
                finalStatus = $"Analysis completed: {fileName}";
                _logger.LogInformation("File analyzed successfully: {FileName} ({ElapsedMilliseconds} ms)",
                    fileName, stopwatch.ElapsedMilliseconds);
            }
            catch (DocumentNotFoundException ex)
            {
                _logger.LogWarning("File no longer exists: {FilePath}", ex.FilePath);
                ShowWarning("The file no longer exists. The document list will be refreshed.");
                LoadDocuments();
            }
            catch (EmptyDocumentException ex)
            {
                _logger.LogWarning("File contains no readable text: {FilePath}", ex.FilePath);
                ShowWarning("The file is empty or contains no readable text.");
            }
            catch (UnsupportedFileTypeException ex)
            {
                _logger.LogWarning("Unsupported file type: {Extension}", ex.Extension);
                ShowWarning($"Files with the '{ex.Extension}' extension are not supported.");
            }
            catch (FileReadException ex)
            {
                _logger.LogError(ex, "Failed to read {FileType} file: {FileName}",
                    Path.GetExtension(filePath).TrimStart('.'), fileName);
                ShowError("The file could not be read. Make sure it is a valid, unprotected document and try again.");
            }
            finally
            {
                SetBusy(false);
                lblStatus.Text = finalStatus;
            }
        }

        private void ShowProgress(AnalysisStage stage)
        {
            (int value, string text) = stage switch
            {
                AnalysisStage.Reading => (15, "Reading file..."),
                AnalysisStage.AnalyzingWords => (50, "Analyzing words..."),
                AnalysisStage.AnalyzingPunctuation => (85, "Analyzing punctuation..."),
                _ => (100, "Finishing...")
            };

            progressAnalysis.Value = value;
            lblStatus.Text = text;
        }

        private void ShowResult(AnalysisResult result)
        {
            _lastResult = result;
            lblFileName.Text = Path.GetFileName(result.FilePath);
            lblTotalWords.Text = $"Total words: {result.Words.TotalWordCount:N0}";
            lblDistinctWords.Text = $"Distinct words: {result.Words.DistinctWordCount:N0}";
            lblTotalPunctuation.Text = $"Punctuation marks: {result.TotalPunctuationCount:N0}";

            dgvRepeatedWords.DataSource = result.Words.RepeatedWords.ToList();
            dgvPunctuation.DataSource = result.Punctuation
                .Select(mark => new { Mark = mark.Mark.ToString(), mark.Count })
                .ToList();
        }

        private IResultExporter? FindExporterByExtension(string filePath)
        {
            string extension = Path.GetExtension(filePath);

            return _exporters.FirstOrDefault(exporter =>
                string.Equals(exporter.FileExtension, extension, StringComparison.OrdinalIgnoreCase));
        }

        // State Management
        private void SetBusy(bool busy)
        {
            _isBusy = busy;
            UseWaitCursor = busy;
            progressAnalysis.Value = 0;
            progressAnalysis.Visible = busy;
            cmbFileType.Enabled = !busy;
            btnRefresh.Enabled = !busy;
            btnBrowse.Enabled = !busy;
            btnLogout.Enabled = !busy;
            btnSettings.Enabled = !busy;
            UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            btnAnalyze.Enabled = !_isBusy && lvDocuments.SelectedItems.Count == 1;
            btnExport.Enabled = !_isBusy && _lastResult != null;
        }

        private static void ShowWarning(string message) =>
            MessageBox.Show(message, "Analysis", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private static void ShowError(string message) =>
            MessageBox.Show(message, "Analysis Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void EnableFileDrop(Control control)
        {
            control.AllowDrop = true;
            control.DragEnter += Control_DragEnter;
            control.DragDrop += Control_DragDrop;

            foreach (Control child in control.Controls)
            {
                EnableFileDrop(child);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_lastResult is null)
            {
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export analysis results",
                Filter = string.Join("|", _exporters.Select(exporter =>
                    $"{exporter.FormatName} files (*{exporter.FileExtension})|*{exporter.FileExtension}")),
                InitialDirectory = _exportFolder,
                FileName = ExportFileName.Create(_lastResult),
                AddExtension = true,
                OverwritePrompt = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            IResultExporter exporter = FindExporterByExtension(dialog.FileName)
                                       ?? _exporters[dialog.FilterIndex - 1];
            string filePath = Path.ChangeExtension(dialog.FileName, exporter.FileExtension);

            try
            {
                exporter.ExportToFile(_lastResult, filePath);

                _logger.LogInformation("Analysis results exported as {Format}: {FilePath}", exporter.FormatName, filePath);
                lblStatus.Text = $"Results exported: {Path.GetFileName(filePath)}";
                MessageBox.Show($"The results were exported to:{Environment.NewLine}{filePath}", "Export Completed",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ResultExportException ex)
            {
                _logger.LogError(ex, "Analysis results could not be exported: {TargetPath}", ex.TargetPath);
                MessageBox.Show(
                    $"The results could not be saved to:{Environment.NewLine}{ex.TargetPath}{Environment.NewLine}{Environment.NewLine}" +
                    "Make sure the file is not open in another program and that you can write to that folder.",
                    "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}