using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Readers;
using FileAnalyzer.Core.TextComparison;
using FileAnalyzer.WinForms.Presentation;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace FileAnalyzer.WinForms.Views
{
    public partial class CompareForm : Form
    {
        private readonly TextComparisonService _comparisonService;
        private readonly FileReaderFactory _readerFactory;
        private readonly DocumentFolderService _folderService;
        private readonly ILogger<CompareForm> _logger;

        private LoadedDocument? _left;
        private LoadedDocument? _right;
        private bool _isBusy;
        private bool _isSyncingScroll;
        private bool _hasComparison;
        private string? _initialLeftPath;
        private string? _initialRightPath;

        public CompareForm(
            TextComparisonService comparisonService,
            FileReaderFactory readerFactory,
            DocumentFolderService folderService,
            ILogger<CompareForm> logger)
        {
            InitializeComponent();
            _comparisonService = comparisonService;
            _readerFactory = readerFactory;
            _folderService = folderService;
            _logger = logger;
            LinkScrolling(rtbLeft, rtbRight);
            LinkScrolling(rtbRight, rtbLeft);
            UpdateControls();
        }
        public void SetInitialFiles(string leftPath, string rightPath)
        {
            _initialLeftPath = leftPath;
            _initialRightPath = rightPath;
        }

        // Events

        private void CompareForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isBusy)
            {
                e.Cancel = true;
                MessageBox.Show("Please wait until the comparison is finished.", "Comparison in Progress",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private async void CompareForm_Shown(object? sender, EventArgs e)
        {
            if (_initialLeftPath == null || _initialRightPath == null)
            {
                return;
            }

            await LoadFileAsync(ComparisonSide.Left, _initialLeftPath);
            await LoadFileAsync(ComparisonSide.Right, _initialRightPath);

            if (btnCompare.Enabled)
            {
                await CompareAsync();
            }
        }

        private async void btnOpenLeft_Click(object? sender, EventArgs e) => await OpenFileAsync(ComparisonSide.Left);

        private async void btnOpenRight_Click(object? sender, EventArgs e) => await OpenFileAsync(ComparisonSide.Right);

        private async void btnCompare_Click(object? sender, EventArgs e) => await CompareAsync();

        private async void btnSwitch_Click(object? sender, EventArgs e) => await SwitchAsync();

        private void btnClear_Click(object? sender, EventArgs e)
        {
            _left = null;
            _right = null;

            ShowPlainTexts();
            ShowReadyStatus();
            UpdateControls();
        }

        // Loading files

        private async Task OpenFileAsync(ComparisonSide side)
        {
            using var dialog = new OpenFileDialog
            {
                Title = $"Select the {SideName(side)} file",
                Filter = CreateFileFilter(side),
                InitialDirectory = _folderService.FolderPath,
                RestoreDirectory = true
            };

            if (dialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }

            await LoadFileAsync(side, dialog.FileName);
        }

        private async Task LoadFileAsync(ComparisonSide side, string filePath)
        {
            SetBusy(true, $"Reading {Path.GetFileName(filePath)}...");

            try
            {
                LoadedDocument document = await Task.Run(() => _comparisonService.Load(side, filePath));
                SetDocument(side, document);
                _logger.LogInformation("File loaded for comparison ({Side}): {FilePath}", side, filePath);
            }
            catch (TextComparisonException ex)
            {
                _logger.LogWarning(ex, "File could not be loaded for comparison ({Side}): {FilePath}", ex.Side, ex.FilePath);
                ShowWarning(DescribeLoadError(ex));
            }
            finally
            {
                SetBusy(false);
                ShowReadyStatus();
            }
        }

        private string CreateFileFilter(ComparisonSide side)
        {
            LoadedDocument? other = side == ComparisonSide.Left ? _right : _left;

            if (other == null)
            {
                return FileTypeOption.CreateAll(_readerFactory.SupportedExtensions)[0].ToFileDialogFilter();
            }

            string extension = other.Extension.ToLowerInvariant();
            return new FileTypeOption(extension, [extension]).ToFileDialogFilter();
        }

        private void SetDocument(ComparisonSide side, LoadedDocument document)
        {
            if (side == ComparisonSide.Left)
            {
                _left = document;
            }
            else
            {
                _right = document;
            }

            ShowPlainTexts();
        }

        // Comparing

        private async Task CompareAsync()
        {
            if (_left == null || _right == null)
            {
                return;
            }

            LoadedDocument left = _left;
            LoadedDocument right = _right;

            SetBusy(true, "Comparing...");
            var stopwatch = Stopwatch.StartNew();

            try
            {
                (TextComparisonResult result, string leftRtf, string rightRtf) = await Task.Run(() =>
                {
                    TextComparisonResult comparison = _comparisonService.Compare(left, right);
                    return (comparison,
                        DiffRtfBuilder.Build(comparison.LeftLines, ComparisonSide.Left),
                        DiffRtfBuilder.Build(comparison.RightLines, ComparisonSide.Right));
                });

                rtbLeft.Rtf = leftRtf;
                rtbRight.Rtf = rightRtf;
                lblSummary.Text = DescribeSummary(result);
                lblStatus.Text = result.HasDifferences ? "Comparison completed." : "The files are identical.";
                _hasComparison = true;
                _logger.LogInformation(
                    "Files compared: {LeftFile} vs {RightFile} ({Similarity} similar, {Modified} changed, {Inserted} added, {Deleted} removed, {ElapsedMilliseconds} ms)",
                    Path.GetFileName(left.FilePath), Path.GetFileName(right.FilePath),
                    DisplayFormatter.FormatPercent(result.Similarity),
                    result.ModifiedLineCount, result.InsertedLineCount, result.DeletedLineCount,
                    stopwatch.ElapsedMilliseconds);
            }
            catch (FileTypeMismatchException ex)
            {
                _logger.LogWarning(ex, "Files of different types could not be compared");
                ShowWarning($"Files of different types cannot be compared ({ex.LeftExtension} and {ex.RightExtension}).");
            }
            finally
            {
                SetBusy(false);
            }
        }

        private static string DescribeSummary(TextComparisonResult result)
        {
            string similarity = DisplayFormatter.FormatPercent(result.Similarity) + " similar";

            if (!result.HasDifferences)
            {
                return $"{similarity} · identical";
            }

            return $"{similarity} · {result.ModifiedLineCount} changed · " +
                   $"{result.InsertedLineCount} added · {result.DeletedLineCount} removed";
        }

        private async Task SwitchAsync()
        {
            bool wasCompared = _hasComparison;
            (_left, _right) = (_right, _left);

            ShowPlainTexts();
            ShowReadyStatus();
            UpdateControls();

            if (wasCompared)
            {
                await CompareAsync();
            }
        }

        // Display

        private void ShowPlainTexts()
        {
            ShowFile(_left, lblLeftFile, rtbLeft);
            ShowFile(_right, lblRightFile, rtbRight);
            lblSummary.Text = string.Empty;
            _hasComparison = false;
        }

        private void ShowFile(LoadedDocument? document, Label label, RichTextBox textBox)
        {
            label.Text = document == null ? "No file selected" : Path.GetFileName(document.FilePath);
            label.ForeColor = document == null ? SystemColors.GrayText : SystemColors.ControlText;
            toolTip.SetToolTip(label, document?.FilePath);
            textBox.Text = document?.Text ?? string.Empty;
        }

        private void ShowReadyStatus()
        {
            if (_left == null || _right == null)
            {
                lblStatus.Text = "Select two files of the same type.";
            }
            else if (!TextComparisonService.AreSameFileType(_left.FilePath, _right.FilePath))
            {
                lblStatus.Text = $"Files of different types cannot be compared ({_left.Extension} and {_right.Extension}).";
            }
            else
            {
                lblStatus.Text = "Ready to compare.";
            }
        }

        private static string DescribeLoadError(TextComparisonException ex)
        {
            string side = SideName(ex.Side);

            return ex.InnerException switch
            {
                DocumentNotFoundException => $"The {side} file no longer exists.",
                UnsupportedFileTypeException unsupported => $"Files with the '{unsupported.Extension}' extension are not supported.",
                FileReadException => $"The {side} file could not be read. Make sure it is a valid, unprotected document and try again.",
                _ => ex.Message
            };
        }

        private static string SideName(ComparisonSide side) => side == ComparisonSide.Left ? "left" : "right";

        private void ShowWarning(string message) =>
            MessageBox.Show(this, message, "Compare Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        // Scrolling

        private void LinkScrolling(RichTextBox source, RichTextBox target)
        {
            source.VScroll += (_, _) => SyncScroll(source, target);
            source.HScroll += (_, _) => SyncScroll(source, target);
            source.SelectionChanged += (_, _) => SyncScroll(source, target);
        }

        private void SyncScroll(RichTextBox source, RichTextBox target)
        {
            if (_isSyncingScroll)
            {
                return;
            }

            _isSyncingScroll = true;

            try
            {
                RichTextBoxScroll.SetPosition(target, RichTextBoxScroll.GetPosition(source));
            }
            finally
            {
                _isSyncingScroll = false;
            }
        }

        // State

        private void SetBusy(bool isBusy, string? status = null)
        {
            _isBusy = isBusy;
            progressCompare.Visible = isBusy;
            UseWaitCursor = isBusy;

            if (status != null)
            {
                lblStatus.Text = status;
            }

            UpdateControls();
        }

        private void UpdateControls()
        {
            bool hasAnyFile = _left != null || _right != null;
            bool canCompare = _left != null
                              && _right != null
                              && TextComparisonService.AreSameFileType(_left.FilePath, _right.FilePath);

            btnOpenLeft.Enabled = !_isBusy;
            btnOpenRight.Enabled = !_isBusy;
            btnCompare.Enabled = !_isBusy && canCompare;
            btnSwitch.Enabled = !_isBusy && hasAnyFile;
            btnClear.Enabled = !_isBusy && hasAnyFile;
            btnClose.Enabled = !_isBusy;
        }
    }
}