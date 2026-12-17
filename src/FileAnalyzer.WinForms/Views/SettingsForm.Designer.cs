namespace FileAnalyzer.WinForms.Views
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblDocumentsFolderCaption = new Label();
            txtDocumentsFolder = new TextBox();
            btnBrowseFolder = new Button();
            lblDocumentsFolderHint = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // lblDocumentsFolderCaption
            // 
            lblDocumentsFolderCaption.AutoSize = true;
            lblDocumentsFolderCaption.Location = new Point(16, 20);
            lblDocumentsFolderCaption.Name = "lblDocumentsFolderCaption";
            lblDocumentsFolderCaption.Size = new Size(105, 15);
            lblDocumentsFolderCaption.TabIndex = 0;
            lblDocumentsFolderCaption.Text = "Documents folder:";
            // 
            // txtDocumentsFolder
            // 
            txtDocumentsFolder.Location = new Point(16, 44);
            txtDocumentsFolder.Name = "txtDocumentsFolder";
            txtDocumentsFolder.ReadOnly = true;
            txtDocumentsFolder.Size = new Size(420, 23);
            txtDocumentsFolder.TabIndex = 1;
            // 
            // btnBrowseFolder
            // 
            btnBrowseFolder.Location = new Point(448, 42);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Size = new Size(96, 28);
            btnBrowseFolder.TabIndex = 2;
            btnBrowseFolder.Text = "Browse...";
            btnBrowseFolder.UseVisualStyleBackColor = true;
            btnBrowseFolder.Click += btnBrowseFolder_Click;
            // 
            // lblDocumentsFolderHint
            // 
            lblDocumentsFolderHint.AutoSize = true;
            lblDocumentsFolderHint.ForeColor = SystemColors.GrayText;
            lblDocumentsFolderHint.Location = new Point(16, 80);
            lblDocumentsFolderHint.Name = "lblDocumentsFolderHint";
            lblDocumentsFolderHint.Size = new Size(405, 15);
            lblDocumentsFolderHint.TabIndex = 3;
            lblDocumentsFolderHint.Text = "The document list, the folder watcher and the Browse dialog use this folder.";
            // 
            // btnSave
            // 
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Location = new Point(344, 120);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 30);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(448, 120);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(96, 30);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // SettingsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(561, 167);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblDocumentsFolderHint);
            Controls.Add(btnBrowseFolder);
            Controls.Add(txtDocumentsFolder);
            Controls.Add(lblDocumentsFolderCaption);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Settings";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblDocumentsFolderCaption;
        private TextBox txtDocumentsFolder;
        private Button btnBrowseFolder;
        private Label lblDocumentsFolderHint;
        private Button btnSave;
        private Button btnCancel;
    }
}