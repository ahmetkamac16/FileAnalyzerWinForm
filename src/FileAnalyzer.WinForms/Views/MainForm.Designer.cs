namespace FileAnalyzer.WinForms.Views;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer? components = null;

    /// <summary>
    ///  Clean up any resources being used.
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
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        btnLogout = new Button();
        pnlHeader = new Panel();
        btnSettings = new Button();
        lblTitle = new Label();
        pnlToolbar = new Panel();
        btnBrowse = new Button();
        lblDocumentsFolder = new Label();
        btnRefresh = new Button();
        cmbFileType = new ComboBox();
        lblFileType = new Label();
        splitMain = new SplitContainer();
        lblEmptyFolder = new Label();
        lvDocuments = new ListView();
        colName = new ColumnHeader();
        colSize = new ColumnHeader();
        colModified = new ColumnHeader();
        pnlDocumentActions = new Panel();
        btnCompareFiles = new Button();
        btnAnalyze = new Button();
        tlpResults = new TableLayoutPanel();
        grpRepeatedWords = new GroupBox();
        dgvRepeatedWords = new DataGridView();
        grpPunctuation = new GroupBox();
        dgvPunctuation = new DataGridView();
        pnlSummary = new Panel();
        lblTotalPunctuation = new Label();
        lblDistinctWords = new Label();
        lblTotalWords = new Label();
        lblFileName = new Label();
        pnlResultActions = new Panel();
        btnExport = new Button();
        statusMain = new StatusStrip();
        progressAnalysis = new ToolStripProgressBar();
        lblStatus = new ToolStripStatusLabel();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        pnlDocumentActions.SuspendLayout();
        tlpResults.SuspendLayout();
        grpRepeatedWords.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRepeatedWords).BeginInit();
        grpPunctuation.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPunctuation).BeginInit();
        pnlSummary.SuspendLayout();
        pnlResultActions.SuspendLayout();
        statusMain.SuspendLayout();
        SuspendLayout();
        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(982, 14);
        btnLogout.Margin = new Padding(3, 2, 3, 2);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(90, 30);
        btnLogout.TabIndex = 0;
        btnLogout.Text = "Logout";
        btnLogout.UseVisualStyleBackColor = true;
        btnLogout.Click += btnLogout_Click;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Color.FromArgb(36, 87, 166);
        pnlHeader.Controls.Add(btnSettings);
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(1084, 56);
        pnlHeader.TabIndex = 1;
        // 
        // btnSettings
        // 
        btnSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSettings.Location = new Point(886, 14);
        btnSettings.Name = "btnSettings";
        btnSettings.Size = new Size(90, 30);
        btnSettings.TabIndex = 1;
        btnSettings.Text = "Settings";
        btnSettings.UseVisualStyleBackColor = true;
        btnSettings.Click += btnSettings_Click;
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblTitle.ForeColor = Color.White;
        lblTitle.Location = new Point(16, 14);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(124, 25);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "File Analyzer";
        // 
        // pnlToolbar
        // 
        pnlToolbar.Controls.Add(btnBrowse);
        pnlToolbar.Controls.Add(lblDocumentsFolder);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Controls.Add(cmbFileType);
        pnlToolbar.Controls.Add(lblFileType);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 56);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(1084, 52);
        pnlToolbar.TabIndex = 2;
        // 
        // btnBrowse
        // 
        btnBrowse.Location = new Point(364, 12);
        btnBrowse.Name = "btnBrowse";
        btnBrowse.Size = new Size(90, 28);
        btnBrowse.TabIndex = 4;
        btnBrowse.Text = "Browse...";
        btnBrowse.UseVisualStyleBackColor = true;
        btnBrowse.Click += btnBrowse_Click;
        // 
        // lblDocumentsFolder
        // 
        lblDocumentsFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDocumentsFolder.AutoEllipsis = true;
        lblDocumentsFolder.ForeColor = SystemColors.GrayText;
        lblDocumentsFolder.Location = new Point(470, 17);
        lblDocumentsFolder.Name = "lblDocumentsFolder";
        lblDocumentsFolder.Size = new Size(600, 20);
        lblDocumentsFolder.TabIndex = 3;
        lblDocumentsFolder.Text = "Documents: ";
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(262, 12);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(90, 28);
        btnRefresh.TabIndex = 2;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // cmbFileType
        // 
        cmbFileType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbFileType.FormattingEnabled = true;
        cmbFileType.Location = new Point(90, 13);
        cmbFileType.Name = "cmbFileType";
        cmbFileType.Size = new Size(160, 25);
        cmbFileType.TabIndex = 1;
        cmbFileType.SelectedIndexChanged += cmbFileType_SelectedIndexChanged;
        // 
        // lblFileType
        // 
        lblFileType.AutoSize = true;
        lblFileType.Location = new Point(16, 17);
        lblFileType.Name = "lblFileType";
        lblFileType.Size = new Size(59, 17);
        lblFileType.TabIndex = 0;
        lblFileType.Text = "File type:";
        // 
        // splitMain
        // 
        splitMain.Dock = DockStyle.Fill;
        splitMain.FixedPanel = FixedPanel.Panel1;
        splitMain.Location = new Point(0, 108);
        splitMain.Name = "splitMain";
        // 
        // splitMain.Panel1
        // 
        splitMain.Panel1.Controls.Add(lblEmptyFolder);
        splitMain.Panel1.Controls.Add(lvDocuments);
        splitMain.Panel1.Controls.Add(pnlDocumentActions);
        splitMain.Panel1MinSize = 350;
        // 
        // splitMain.Panel2
        // 
        splitMain.Panel2.Controls.Add(tlpResults);
        splitMain.Panel2.Controls.Add(pnlSummary);
        splitMain.Panel2.Controls.Add(pnlResultActions);
        splitMain.Size = new Size(1084, 531);
        splitMain.SplitterDistance = 480;
        splitMain.TabIndex = 3;
        // 
        // lblEmptyFolder
        // 
        lblEmptyFolder.BackColor = SystemColors.Window;
        lblEmptyFolder.Dock = DockStyle.Fill;
        lblEmptyFolder.ForeColor = SystemColors.GrayText;
        lblEmptyFolder.Location = new Point(0, 0);
        lblEmptyFolder.Name = "lblEmptyFolder";
        lblEmptyFolder.Size = new Size(480, 483);
        lblEmptyFolder.TabIndex = 2;
        lblEmptyFolder.Text = "No documents found.";
        lblEmptyFolder.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyFolder.Visible = false;
        // 
        // lvDocuments
        // 
        lvDocuments.Columns.AddRange(new ColumnHeader[] { colName, colSize, colModified });
        lvDocuments.Dock = DockStyle.Fill;
        lvDocuments.FullRowSelect = true;
        lvDocuments.Location = new Point(0, 0);
        lvDocuments.Name = "lvDocuments";
        lvDocuments.Size = new Size(480, 483);
        lvDocuments.TabIndex = 1;
        lvDocuments.UseCompatibleStateImageBehavior = false;
        lvDocuments.View = View.Details;
        lvDocuments.ItemActivate += lvDocuments_ItemActivate;
        lvDocuments.SelectedIndexChanged += lvDocuments_SelectedIndexChanged;
        // 
        // colName
        // 
        colName.Text = "Name";
        colName.Width = 240;
        // 
        // colSize
        // 
        colSize.Text = "Size";
        colSize.TextAlign = HorizontalAlignment.Right;
        colSize.Width = 80;
        // 
        // colModified
        // 
        colModified.Text = "Modified";
        colModified.Width = 130;
        // 
        // pnlDocumentActions
        // 
        pnlDocumentActions.Controls.Add(btnCompareFiles);
        pnlDocumentActions.Controls.Add(btnAnalyze);
        pnlDocumentActions.Dock = DockStyle.Bottom;
        pnlDocumentActions.Location = new Point(0, 483);
        pnlDocumentActions.Name = "pnlDocumentActions";
        pnlDocumentActions.Size = new Size(480, 48);
        pnlDocumentActions.TabIndex = 0;
        // 
        // btnCompareFiles
        // 
        btnCompareFiles.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCompareFiles.Location = new Point(262, 6);
        btnCompareFiles.Name = "btnCompareFiles";
        btnCompareFiles.Size = new Size(100, 30);
        btnCompareFiles.TabIndex = 1;
        btnCompareFiles.Text = "Compare...";
        btnCompareFiles.UseVisualStyleBackColor = true;
        btnCompareFiles.Click += btnCompareFiles_Click;
        // 
        // btnAnalyze
        // 
        btnAnalyze.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnAnalyze.Enabled = false;
        btnAnalyze.Location = new Point(370, 6);
        btnAnalyze.Name = "btnAnalyze";
        btnAnalyze.Size = new Size(100, 30);
        btnAnalyze.TabIndex = 0;
        btnAnalyze.Text = "Analyze";
        btnAnalyze.UseVisualStyleBackColor = true;
        btnAnalyze.Click += btnAnalyze_Click;
        // 
        // tlpResults
        // 
        tlpResults.ColumnCount = 2;
        tlpResults.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        tlpResults.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        tlpResults.Controls.Add(grpRepeatedWords, 0, 0);
        tlpResults.Controls.Add(grpPunctuation, 1, 0);
        tlpResults.Dock = DockStyle.Fill;
        tlpResults.Location = new Point(0, 84);
        tlpResults.Name = "tlpResults";
        tlpResults.Padding = new Padding(8, 0, 8, 8);
        tlpResults.RowCount = 1;
        tlpResults.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpResults.Size = new Size(600, 399);
        tlpResults.TabIndex = 1;
        // 
        // grpRepeatedWords
        // 
        grpRepeatedWords.Controls.Add(dgvRepeatedWords);
        grpRepeatedWords.Dock = DockStyle.Fill;
        grpRepeatedWords.Location = new Point(11, 3);
        grpRepeatedWords.Name = "grpRepeatedWords";
        grpRepeatedWords.Size = new Size(344, 385);
        grpRepeatedWords.TabIndex = 0;
        grpRepeatedWords.TabStop = false;
        grpRepeatedWords.Text = "Repeated words";
        // 
        // dgvRepeatedWords
        // 
        dgvRepeatedWords.AllowUserToAddRows = false;
        dgvRepeatedWords.AllowUserToDeleteRows = false;
        dgvRepeatedWords.AllowUserToResizeColumns = false;
        dgvRepeatedWords.AllowUserToResizeRows = false;
        dgvRepeatedWords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRepeatedWords.BackgroundColor = SystemColors.Window;
        dgvRepeatedWords.BorderStyle = BorderStyle.None;
        dgvRepeatedWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvRepeatedWords.Dock = DockStyle.Fill;
        dgvRepeatedWords.Location = new Point(3, 21);
        dgvRepeatedWords.Name = "dgvRepeatedWords";
        dgvRepeatedWords.ReadOnly = true;
        dgvRepeatedWords.RowHeadersVisible = false;
        dgvRepeatedWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRepeatedWords.Size = new Size(338, 361);
        dgvRepeatedWords.TabIndex = 0;
        // 
        // grpPunctuation
        // 
        grpPunctuation.Controls.Add(dgvPunctuation);
        grpPunctuation.Dock = DockStyle.Fill;
        grpPunctuation.Location = new Point(361, 3);
        grpPunctuation.Name = "grpPunctuation";
        grpPunctuation.Size = new Size(228, 385);
        grpPunctuation.TabIndex = 1;
        grpPunctuation.TabStop = false;
        grpPunctuation.Text = "Punctuation marks";
        // 
        // dgvPunctuation
        // 
        dgvPunctuation.AllowUserToAddRows = false;
        dgvPunctuation.AllowUserToDeleteRows = false;
        dgvPunctuation.AllowUserToResizeColumns = false;
        dgvPunctuation.AllowUserToResizeRows = false;
        dgvPunctuation.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPunctuation.BackgroundColor = SystemColors.Window;
        dgvPunctuation.BorderStyle = BorderStyle.None;
        dgvPunctuation.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvPunctuation.Dock = DockStyle.Fill;
        dgvPunctuation.Location = new Point(3, 21);
        dgvPunctuation.Name = "dgvPunctuation";
        dgvPunctuation.ReadOnly = true;
        dgvPunctuation.RowHeadersVisible = false;
        dgvPunctuation.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPunctuation.Size = new Size(222, 361);
        dgvPunctuation.TabIndex = 0;
        // 
        // pnlSummary
        // 
        pnlSummary.Controls.Add(lblTotalPunctuation);
        pnlSummary.Controls.Add(lblDistinctWords);
        pnlSummary.Controls.Add(lblTotalWords);
        pnlSummary.Controls.Add(lblFileName);
        pnlSummary.Dock = DockStyle.Top;
        pnlSummary.Location = new Point(0, 0);
        pnlSummary.Name = "pnlSummary";
        pnlSummary.Size = new Size(600, 84);
        pnlSummary.TabIndex = 0;
        // 
        // lblTotalPunctuation
        // 
        lblTotalPunctuation.AutoSize = true;
        lblTotalPunctuation.Location = new Point(388, 48);
        lblTotalPunctuation.Name = "lblTotalPunctuation";
        lblTotalPunctuation.Size = new Size(126, 17);
        lblTotalPunctuation.TabIndex = 3;
        lblTotalPunctuation.Text = "Punctuation marks: -";
        // 
        // lblDistinctWords
        // 
        lblDistinctWords.AutoSize = true;
        lblDistinctWords.Location = new Point(200, 48);
        lblDistinctWords.Name = "lblDistinctWords";
        lblDistinctWords.Size = new Size(102, 17);
        lblDistinctWords.TabIndex = 2;
        lblDistinctWords.Text = "Distinct words: -";
        // 
        // lblTotalWords
        // 
        lblTotalWords.AutoSize = true;
        lblTotalWords.Location = new Point(12, 48);
        lblTotalWords.Name = "lblTotalWords";
        lblTotalWords.Size = new Size(88, 17);
        lblTotalWords.TabIndex = 1;
        lblTotalWords.Text = "Total words: -";
        // 
        // lblFileName
        // 
        lblFileName.AutoSize = true;
        lblFileName.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
        lblFileName.Location = new Point(12, 12);
        lblFileName.Name = "lblFileName";
        lblFileName.Size = new Size(200, 20);
        lblFileName.TabIndex = 0;
        lblFileName.Text = "No document analyzed yet.";
        // 
        // pnlResultActions
        // 
        pnlResultActions.Controls.Add(btnExport);
        pnlResultActions.Dock = DockStyle.Bottom;
        pnlResultActions.Location = new Point(0, 483);
        pnlResultActions.Name = "pnlResultActions";
        pnlResultActions.Size = new Size(600, 48);
        pnlResultActions.TabIndex = 2;
        // 
        // btnExport
        // 
        btnExport.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnExport.Enabled = false;
        btnExport.Location = new Point(488, 6);
        btnExport.Name = "btnExport";
        btnExport.Size = new Size(100, 30);
        btnExport.TabIndex = 0;
        btnExport.Text = "Export...";
        btnExport.UseVisualStyleBackColor = true;
        btnExport.Click += btnExport_Click;
        // 
        // statusMain
        // 
        statusMain.Items.AddRange(new ToolStripItem[] { progressAnalysis, lblStatus });
        statusMain.Location = new Point(0, 639);
        statusMain.Name = "statusMain";
        statusMain.Size = new Size(1084, 22);
        statusMain.TabIndex = 6;
        statusMain.Text = "statusStrip1";
        // 
        // progressAnalysis
        // 
        progressAnalysis.Name = "progressAnalysis";
        progressAnalysis.Size = new Size(200, 16);
        progressAnalysis.Visible = false;
        // 
        // lblStatus
        // 
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(1069, 17);
        lblStatus.Spring = true;
        lblStatus.Text = "Ready";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1084, 661);
        Controls.Add(splitMain);
        Controls.Add(statusMain);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
        Margin = new Padding(3, 2, 3, 2);
        MinimumSize = new Size(900, 600);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "File Analyzer";
        FormClosing += MainForm_FormClosing;
        FormClosed += MainForm_FormClosed;
        Load += MainForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlDocumentActions.ResumeLayout(false);
        tlpResults.ResumeLayout(false);
        grpRepeatedWords.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRepeatedWords).EndInit();
        grpPunctuation.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPunctuation).EndInit();
        pnlSummary.ResumeLayout(false);
        pnlSummary.PerformLayout();
        pnlResultActions.ResumeLayout(false);
        statusMain.ResumeLayout(false);
        statusMain.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Button btnLogout;
    private Panel pnlHeader;
    private Label lblTitle;
    private Panel pnlToolbar;
    private Label lblFileType;
    private Label lblDocumentsFolder;
    private Button btnRefresh;
    private ComboBox cmbFileType;
    private SplitContainer splitMain;
    private Panel pnlDocumentActions;
    private Button btnAnalyze;
    private ListView lvDocuments;
    private ColumnHeader colName;
    private ColumnHeader colSize;
    private ColumnHeader colModified;
    private Label lblEmptyFolder;
    private Panel pnlSummary;
    private Label lblTotalPunctuation;
    private Label lblDistinctWords;
    private Label lblTotalWords;
    private Label lblFileName;
    private TableLayoutPanel tlpResults;
    private GroupBox grpRepeatedWords;
    private GroupBox grpPunctuation;
    private DataGridView dgvRepeatedWords;
    private DataGridView dgvPunctuation;
    private StatusStrip statusMain;
    private ToolStripProgressBar progressAnalysis;
    private ToolStripStatusLabel lblStatus;
    private Button btnBrowse;
    private Panel pnlResultActions;
    private Button btnExport;
    private Button btnSettings;
    private Button btnCompareFiles;
}