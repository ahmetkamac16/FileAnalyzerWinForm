using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace FileAnalyzer.WinForms.Views
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DocumentsFolder
        {
            get => txtDocumentsFolder.Text;
            set => txtDocumentsFolder.Text = value;
        }

        private void btnBrowseFolder_Click(object? sender, EventArgs e)
        {
            using var dialog = new FolderBrowserDialog
            {
                Description = "Select the documents folder",
                UseDescriptionForTitle = true,
                InitialDirectory = DocumentsFolder,
                SelectedPath = DocumentsFolder,
                ShowNewFolderButton = true
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                DocumentsFolder = dialog.SelectedPath;
            }
        }
    }
}
