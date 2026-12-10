namespace FileAnalyzer.WinForms.Views;

partial class MainForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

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
        lblTitle = new Label();
        pnlToolbar = new Panel();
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
        pnlDocumentAction = new Panel();
        btnAnalyze = new Button();
        pnlHeader.SuspendLayout();
        pnlToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.SuspendLayout();
        pnlDocumentAction.SuspendLayout();
        SuspendLayout();
        // 
        // btnLogout
        // 
        btnLogout.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnLogout.Location = new Point(827, 14);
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
        pnlHeader.Controls.Add(lblTitle);
        pnlHeader.Controls.Add(btnLogout);
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(929, 56);
        pnlHeader.TabIndex = 1;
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
        pnlToolbar.Controls.Add(lblDocumentsFolder);
        pnlToolbar.Controls.Add(btnRefresh);
        pnlToolbar.Controls.Add(cmbFileType);
        pnlToolbar.Controls.Add(lblFileType);
        pnlToolbar.Dock = DockStyle.Top;
        pnlToolbar.Location = new Point(0, 56);
        pnlToolbar.Name = "pnlToolbar";
        pnlToolbar.Size = new Size(929, 52);
        pnlToolbar.TabIndex = 2;
        // 
        // lblDocumentsFolder
        // 
        lblDocumentsFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblDocumentsFolder.AutoEllipsis = true;
        lblDocumentsFolder.ForeColor = SystemColors.GrayText;
        lblDocumentsFolder.Location = new Point(370, 17);
        lblDocumentsFolder.Name = "lblDocumentsFolder";
        lblDocumentsFolder.Size = new Size(700, 20);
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
        cmbFileType.Size = new Size(160, 20);
        cmbFileType.TabIndex = 1;
        cmbFileType.SelectedIndexChanged += cmbFileType_SelectedIndexChanged;
        // 
        // lblFileType
        // 
        lblFileType.AutoSize = true;
        lblFileType.Location = new Point(16, 17);
        lblFileType.Name = "lblFileType";
        lblFileType.Size = new Size(43, 12);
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
        splitMain.Panel1.Controls.Add(pnlDocumentAction);
        splitMain.Panel1MinSize = 350;
        splitMain.Size = new Size(929, 421);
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
        lblEmptyFolder.Size = new Size(480, 373);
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
        lvDocuments.MultiSelect = false;
        lvDocuments.Name = "lvDocuments";
        lvDocuments.Size = new Size(480, 373);
        lvDocuments.TabIndex = 1;
        lvDocuments.UseCompatibleStateImageBehavior = false;
        lvDocuments.View = View.Details;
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
        // pnlDocumentAction
        // 
        pnlDocumentAction.Controls.Add(btnAnalyze);
        pnlDocumentAction.Dock = DockStyle.Bottom;
        pnlDocumentAction.Location = new Point(0, 373);
        pnlDocumentAction.Name = "pnlDocumentAction";
        pnlDocumentAction.Size = new Size(480, 48);
        pnlDocumentAction.TabIndex = 0;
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
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(6F, 12F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(929, 529);
        Controls.Add(splitMain);
        Controls.Add(pnlToolbar);
        Controls.Add(pnlHeader);
        Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Pixel);
        Margin = new Padding(3, 2, 3, 2);
        MinimumSize = new Size(774, 488);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "File Analyzer";
        Load += MainForm_Load;
        pnlHeader.ResumeLayout(false);
        pnlHeader.PerformLayout();
        pnlToolbar.ResumeLayout(false);
        pnlToolbar.PerformLayout();
        splitMain.Panel1.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        pnlDocumentAction.ResumeLayout(false);
        ResumeLayout(false);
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
    private Panel pnlDocumentAction;
    private Button btnAnalyze;
    private ListView lvDocuments;
    private ColumnHeader colName;
    private ColumnHeader colSize;
    private ColumnHeader colModified;
    private Label lblEmptyFolder;
}
