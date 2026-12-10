using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;
using FileAnalyzer.Core.Readers;
using FileAnalyzer.WinForms.Presentation;
using Microsoft.Extensions.Logging;

namespace FileAnalyzer.WinForms.Views
{
    public partial class MainForm : Form
    {
        private readonly FileReaderFactory _readerFactory;
        private readonly DocumentFolderService _folderService;
        private readonly ILogger<MainForm> _logger;

        public MainForm(
            FileReaderFactory readerFactory,
            DocumentFolderService folderService,
            ILogger<MainForm> logger)
        {
            InitializeComponent();
            _readerFactory = readerFactory;
            _folderService = folderService;
            _logger = logger;
        }

        public bool LogoutRequested { get; private set; }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            lblDocumentsFolder.Text = $"Documents: {_folderService.FolderPath}";

            foreach (FileTypeOption option in FileTypeOption.CreateAll(_readerFactory.SupportedExtensions))
            {
                cmbFileType.Items.Add(option);
            }

            cmbFileType.SelectedIndex = 0;
        }

        private void cmbFileType_SelectedIndexChanged(object? sender, EventArgs e) => LoadDocuments();

        private void btnRefresh_Click(object? sender, EventArgs e) => LoadDocuments();

        private void lvDocuments_SelectedIndexChanged(object? sender, EventArgs e) => UpdateActionButtons();

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }

        private void LoadDocuments()
        {
            if (cmbFileType.SelectedItem is not FileTypeOption option)
            {
                return;
            }

            lvDocuments.BeginUpdate();
            lvDocuments.Items.Clear();

            try
            {
                if (_folderService.EnsureFolderExists())
                {
                    _logger.LogInformation("Documents folder created: {FolderPath}", _folderService.FolderPath);
                }

                IReadOnlyList<DocumentInfo> documents = _folderService.GetDocuments(option.Extensions);

                foreach (DocumentInfo document in documents)
                {
                    var item = new ListViewItem(document.Name) { Tag = document };
                    item.SubItems.Add(DisplayFormatter.FormatSize(document.SizeInBytes));
                    item.SubItems.Add(DisplayFormatter.FormatDate(document.LastModified));
                    lvDocuments.Items.Add(item);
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

        private void UpdateActionButtons()
        {
            btnAnalyze.Enabled = lvDocuments.SelectedItems.Count == 1;
        }
    }
}