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
using FileAnalyzer.Core.TextComparison;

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
        private readonly BatchAnalysisService _batchAnalysisService;

        private bool _isBusy;
        private AnalysisResult? _lastResult;
        private readonly UserSettingsStore _userSettingsStore;
        private readonly Func<SettingsForm> _createSettingsForm;
        private readonly Func<CompareForm> _createCompareForm;

        public MainForm(
            FileReaderFactory readerFactory,
            DocumentFolderService folderService,
            DocumentAnalysisService analysisService,
            BatchAnalysisService batchAnalysisService,
            DocumentFolderWatcher folderWatcher,
            IEnumerable<IResultExporter> exporters,
            UserSettingsStore userSettingsStore,
            Func<SettingsForm> createSettingsForm,
            Func<CompareForm> createCompareForm,
            IOptions<FileAnalyzerOptions> options,
            ILogger<MainForm> logger)
        {
            InitializeComponent();
            EnableFileDrop(this);
            _readerFactory = readerFactory;
            _folderService = folderService;
            _analysisService = analysisService;
            _batchAnalysisService = batchAnalysisService;
            _folderWatcher = folderWatcher;
            _exporters = exporters.OrderBy(exporter => exporter.FormatName).ToList();
            _userSettingsStore = userSettingsStore;
            _createSettingsForm = createSettingsForm;
            _createCompareForm = createCompareForm;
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

        private async void lvDocuments_ItemActivate(object? sender, EventArgs e) => await AnalyzeSelectedDocumentsAsync();

        private async void btnAnalyze_Click(object? sender, EventArgs e) => await AnalyzeSelectedDocumentsAsync();

        private async void btnBrowse_Click(object? sender, EventArgs e)
        {
            if (cmbFileType.SelectedItem is not FileTypeOption option)
            {
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Select documents to analyze",
                Filter = option.ToFileDialogFilter(),
                InitialDirectory = _folderService.FolderPath,
                RestoreDirectory = true,
                Multiselect = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await AnalyzeExternalFilesAsync(dialog.FileNames);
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

            string[] files = paths.Where(File.Exists).ToArray();
            if (files.Length == 0)
            {
                ShowWarning("Folders cannot be analyzed. Please drop one or more files.");
                return;
            }

            await AnalyzeExternalFilesAsync(files);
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

        private void btnCompareFiles_Click(object? sender, EventArgs e)
        {
            using CompareForm compareForm = _createCompareForm();
            IReadOnlyList<DocumentInfo> selected = GetSelectedDocuments();

            if (selected.Count == 2
                && TextComparisonService.AreSameFileType(selected[0].FullPath, selected[1].FullPath))
            {
                compareForm.SetInitialFiles(selected[0].FullPath, selected[1].FullPath);
            }

            compareForm.ShowDialog(this);
        }

        // Document List
        private void LoadDocuments()
        {
            if (cmbFileType.SelectedItem is not FileTypeOption option)
            {
                return;
            }

            var selectedPaths = new HashSet<string>(
                GetSelectedDocuments().Select(document => document.FullPath),
                StringComparer.OrdinalIgnoreCase);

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

                    if (selectedPaths.Contains(document.FullPath))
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

        private IReadOnlyList<DocumentInfo> GetSelectedDocuments() =>
            lvDocuments.SelectedItems
                .Cast<ListViewItem>()
                .Select(item => item.Tag)
                .OfType<DocumentInfo>()
                .ToList();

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
        private async Task AnalyzeSelectedDocumentsAsync()
        {
            List<string> filePaths = GetSelectedDocuments().Select(document => document.FullPath).ToList();
            await AnalyzeFilesAsync(filePaths);
        }

        private async Task AnalyzeExternalFilesAsync(IReadOnlyList<string> filePaths)
        {
            List<string> unsupported = filePaths.Where(path => !_readerFactory.IsSupported(path)).ToList();

            if (unsupported.Count > 0)
            {
                foreach (string path in unsupported)
                {
                    _logger.LogWarning("Unsupported file selected: {FileName}", Path.GetFileName(path));
                }

                ShowWarning(
                    $"The following files are not supported and will be skipped:{Environment.NewLine}" +
                    $"{string.Join(Environment.NewLine, unsupported.Select(Path.GetFileName))}{Environment.NewLine}{Environment.NewLine}" +
                    $"Supported types: {string.Join(", ", _readerFactory.SupportedExtensions)}");
            }

            await AnalyzeFilesAsync(filePaths.Except(unsupported).ToList());
        }

        private async Task AnalyzeFilesAsync(IReadOnlyList<string> filePaths)
        {
            if (filePaths.Count == 1)
            {
                await AnalyzeAsync(filePaths[0]);
            }
            else if (filePaths.Count > 1)
            {
                await AnalyzeBatchAsync(filePaths);
            }
        }

        private async Task AnalyzeBatchAsync(IReadOnlyList<string> filePaths)
        {
            if (_isBusy)
            {
                return;
            }

            string finalStatus = "Batch analysis failed";
            var progress = new Progress<BatchProgress>(ShowBatchProgress);
            var stopwatch = Stopwatch.StartNew();

            SetBusy(true);
            _logger.LogInformation("Batch analysis started for {DocumentCount} documents", filePaths.Count);

            try
            {
                BatchAnalysisResult batch = await Task.Run(() => _batchAnalysisService.Analyze(filePaths, progress));

                foreach (SkippedDocument skipped in batch.Skipped)
                {
                    _logger.LogWarning(skipped.Error, "Document skipped: {FilePath}", skipped.FilePath);
                }

                _logger.LogInformation(
                    "Batch analysis completed: {AnalyzedCount} analyzed, {SkippedCount} skipped ({ElapsedMilliseconds} ms)",
                    batch.AnalyzedCount, batch.Skipped.Count, stopwatch.ElapsedMilliseconds);

                if (batch.AnalyzedCount == 1)
                {
                    ShowResult(batch.Results[0]);
                }
                else if (batch.AnalyzedCount > 1)
                {
                    ShowResult(batch.ToCombinedResult($"combined_{batch.AnalyzedCount}_documents"));
                    lblFileName.Text = $"{batch.AnalyzedCount} documents combined";
                }

                finalStatus = $"Batch analysis completed: {batch.AnalyzedCount} analyzed, {batch.Skipped.Count} skipped";

                if (batch.Skipped.Count > 0)
                {
                    ShowSkippedDocuments(batch.Skipped);
                }
            }
            finally
            {
                SetBusy(false);
                lblStatus.Text = finalStatus;
            }
        }

        private void ShowBatchProgress(BatchProgress progress)
        {
            progressAnalysis.Value = progress.Total == 0 ? 100 : progress.Completed * 100 / progress.Total;
            lblStatus.Text = progress.CurrentFilePath is null
                ? "Combining results..."
                : $"Analyzing {progress.Completed + 1} of {progress.Total}: {Path.GetFileName(progress.CurrentFilePath)}";
        }

        private static void ShowSkippedDocuments(IReadOnlyList<SkippedDocument> skipped)
        {
            const int MaxListedFiles = 10;

            List<string> lines = skipped
                .Take(MaxListedFiles)
                .Select(document => $"• {Path.GetFileName(document.FilePath)}: {DescribeSkipReason(document.Error)}")
                .ToList();

            if (skipped.Count > MaxListedFiles)
            {
                lines.Add($"... and {skipped.Count - MaxListedFiles} more (see the log file)");
            }

            ShowWarning($"{skipped.Count} file(s) could not be analyzed and were skipped:" +
                        $"{Environment.NewLine}{Environment.NewLine}{string.Join(Environment.NewLine, lines)}");
        }

        private static string DescribeSkipReason(FileAnalyzerException error) => error switch
        {
            DocumentNotFoundException => "the file no longer exists",
            EmptyDocumentException => "the file contains no readable text",
            UnsupportedFileTypeException => "the file type is not supported",
            FileReadException => "the file could not be read",
            _ => "an unexpected error occurred"
        };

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
            int selectedCount = lvDocuments.SelectedItems.Count;

            btnAnalyze.Enabled = !_isBusy && selectedCount > 0;
            btnAnalyze.Text = selectedCount > 1 ? $"Analyze ({selectedCount})" : "Analyze";
            btnExport.Enabled = !_isBusy && _lastResult != null;
            btnCompareFiles.Enabled = !_isBusy;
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