namespace FileAnalyzer.WinForms.Views
{
    partial class CompareForm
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
            components = new System.ComponentModel.Container();
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlToolbar = new Panel();
            lblSummary = new Label();
            btnClear = new Button();
            btnSwitch = new Button();
            btnCompare = new Button();
            statusCompare = new StatusStrip();
            progressCompare = new ToolStripProgressBar();
            lblStatus = new ToolStripStatusLabel();
            pnlBottom = new Panel();
            btnClose = new Button();
            tlpFiles = new TableLayoutPanel();
            pnlLeftHeader = new Panel();
            lblLeftFile = new Label();
            btnOpenLeft = new Button();
            pnlRightHeader = new Panel();
            lblRightFile = new Label();
            btnOpenRight = new Button();
            rtbLeft = new RichTextBox();
            rtbRight = new RichTextBox();
            toolTip = new ToolTip(components);
            pnlHeader.SuspendLayout();
            pnlToolbar.SuspendLayout();
            statusCompare.SuspendLayout();
            pnlBottom.SuspendLayout();
            tlpFiles.SuspendLayout();
            pnlLeftHeader.SuspendLayout();
            pnlRightHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(36, 87, 166);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1084, 56);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(16, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(136, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Compare Files";
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(lblSummary);
            pnlToolbar.Controls.Add(btnClear);
            pnlToolbar.Controls.Add(btnSwitch);
            pnlToolbar.Controls.Add(btnCompare);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 56);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1084, 52);
            pnlToolbar.TabIndex = 1;
            // 
            // lblSummary
            // 
            lblSummary.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblSummary.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSummary.Location = new Point(570, 11);
            lblSummary.Name = "lblSummary";
            lblSummary.Size = new Size(500, 30);
            lblSummary.TabIndex = 3;
            lblSummary.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(242, 11);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(90, 30);
            btnClear.TabIndex = 2;
            btnClear.Text = "Clear all";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnSwitch
            // 
            btnSwitch.Location = new Point(124, 11);
            btnSwitch.Name = "btnSwitch";
            btnSwitch.Size = new Size(110, 30);
            btnSwitch.TabIndex = 1;
            btnSwitch.Text = "Switch texts";
            btnSwitch.UseVisualStyleBackColor = true;
            btnSwitch.Click += btnSwitch_Click;
            // 
            // btnCompare
            // 
            btnCompare.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnCompare.Location = new Point(16, 11);
            btnCompare.Name = "btnCompare";
            btnCompare.Size = new Size(100, 30);
            btnCompare.TabIndex = 0;
            btnCompare.Text = "Compare!";
            btnCompare.UseVisualStyleBackColor = true;
            btnCompare.Click += btnCompare_Click;
            // 
            // statusCompare
            // 
            statusCompare.Items.AddRange(new ToolStripItem[] { progressCompare, lblStatus });
            statusCompare.Location = new Point(0, 639);
            statusCompare.Name = "statusCompare";
            statusCompare.Size = new Size(1084, 22);
            statusCompare.TabIndex = 2;
            statusCompare.Text = "statusStrip1";
            // 
            // progressCompare
            // 
            progressCompare.Name = "progressCompare";
            progressCompare.Size = new Size(200, 16);
            progressCompare.Style = ProgressBarStyle.Marquee;
            progressCompare.Visible = false;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(1069, 17);
            lblStatus.Spring = true;
            lblStatus.Text = "Select two files of the same type.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnClose);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 591);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1084, 48);
            pnlBottom.TabIndex = 3;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(968, 9);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 30);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // tlpFiles
            // 
            tlpFiles.ColumnCount = 2;
            tlpFiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpFiles.Controls.Add(pnlLeftHeader, 0, 0);
            tlpFiles.Controls.Add(pnlRightHeader, 1, 0);
            tlpFiles.Controls.Add(rtbLeft, 0, 1);
            tlpFiles.Controls.Add(rtbRight, 1, 1);
            tlpFiles.Dock = DockStyle.Fill;
            tlpFiles.Location = new Point(0, 108);
            tlpFiles.Name = "tlpFiles";
            tlpFiles.Padding = new Padding(8, 0, 8, 0);
            tlpFiles.RowCount = 2;
            tlpFiles.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpFiles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFiles.Size = new Size(1084, 483);
            tlpFiles.TabIndex = 4;
            // 
            // pnlLeftHeader
            // 
            pnlLeftHeader.Controls.Add(lblLeftFile);
            pnlLeftHeader.Controls.Add(btnOpenLeft);
            pnlLeftHeader.Dock = DockStyle.Fill;
            pnlLeftHeader.Location = new Point(11, 3);
            pnlLeftHeader.Name = "pnlLeftHeader";
            pnlLeftHeader.Size = new Size(528, 38);
            pnlLeftHeader.TabIndex = 0;
            // 
            // lblLeftFile
            // 
            lblLeftFile.AutoEllipsis = true;
            lblLeftFile.Dock = DockStyle.Fill;
            lblLeftFile.ForeColor = SystemColors.GrayText;
            lblLeftFile.Location = new Point(0, 0);
            lblLeftFile.Name = "lblLeftFile";
            lblLeftFile.Size = new Size(418, 38);
            lblLeftFile.TabIndex = 1;
            lblLeftFile.Text = "No file selected";
            lblLeftFile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnOpenLeft
            // 
            btnOpenLeft.Dock = DockStyle.Right;
            btnOpenLeft.Location = new Point(418, 0);
            btnOpenLeft.Name = "btnOpenLeft";
            btnOpenLeft.Size = new Size(110, 38);
            btnOpenLeft.TabIndex = 0;
            btnOpenLeft.Text = "Open file...";
            btnOpenLeft.UseVisualStyleBackColor = true;
            btnOpenLeft.Click += btnOpenLeft_Click;
            // 
            // pnlRightHeader
            // 
            pnlRightHeader.Controls.Add(lblRightFile);
            pnlRightHeader.Controls.Add(btnOpenRight);
            pnlRightHeader.Dock = DockStyle.Fill;
            pnlRightHeader.Location = new Point(545, 3);
            pnlRightHeader.Name = "pnlRightHeader";
            pnlRightHeader.Size = new Size(528, 38);
            pnlRightHeader.TabIndex = 1;
            // 
            // lblRightFile
            // 
            lblRightFile.AutoEllipsis = true;
            lblRightFile.Dock = DockStyle.Fill;
            lblRightFile.ForeColor = SystemColors.GrayText;
            lblRightFile.Location = new Point(0, 0);
            lblRightFile.Name = "lblRightFile";
            lblRightFile.Size = new Size(418, 38);
            lblRightFile.TabIndex = 1;
            lblRightFile.Text = "No file selected";
            lblRightFile.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnOpenRight
            // 
            btnOpenRight.Dock = DockStyle.Right;
            btnOpenRight.Location = new Point(418, 0);
            btnOpenRight.Name = "btnOpenRight";
            btnOpenRight.Size = new Size(110, 38);
            btnOpenRight.TabIndex = 0;
            btnOpenRight.Text = "Open file...";
            btnOpenRight.UseVisualStyleBackColor = true;
            btnOpenRight.Click += btnOpenRight_Click;
            // 
            // rtbLeft
            // 
            rtbLeft.BackColor = SystemColors.Window;
            rtbLeft.BorderStyle = BorderStyle.FixedSingle;
            rtbLeft.DetectUrls = false;
            rtbLeft.Dock = DockStyle.Fill;
            rtbLeft.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rtbLeft.Location = new Point(11, 47);
            rtbLeft.Name = "rtbLeft";
            rtbLeft.ReadOnly = true;
            rtbLeft.Size = new Size(528, 433);
            rtbLeft.TabIndex = 2;
            rtbLeft.Text = "";
            rtbLeft.WordWrap = false;
            // 
            // rtbRight
            // 
            rtbRight.BackColor = SystemColors.Window;
            rtbRight.BorderStyle = BorderStyle.FixedSingle;
            rtbRight.DetectUrls = false;
            rtbRight.Dock = DockStyle.Fill;
            rtbRight.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 162);
            rtbRight.Location = new Point(545, 47);
            rtbRight.Name = "rtbRight";
            rtbRight.ReadOnly = true;
            rtbRight.Size = new Size(528, 433);
            rtbRight.TabIndex = 3;
            rtbRight.Text = "";
            rtbRight.WordWrap = false;
            // 
            // CompareForm
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(1084, 661);
            Controls.Add(tlpFiles);
            Controls.Add(pnlBottom);
            Controls.Add(statusCompare);
            Controls.Add(pnlToolbar);
            Controls.Add(pnlHeader);
            Font = new Font("Segoe UI", 9.75F);
            MinimizeBox = false;
            MinimumSize = new Size(900, 600);
            Name = "CompareForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "File Analyzer - Compare Files";
            FormClosing += CompareForm_FormClosing;
            Shown += CompareForm_Shown;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlToolbar.ResumeLayout(false);
            statusCompare.ResumeLayout(false);
            statusCompare.PerformLayout();
            pnlBottom.ResumeLayout(false);
            tlpFiles.ResumeLayout(false);
            pnlLeftHeader.ResumeLayout(false);
            pnlRightHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private Panel pnlToolbar;
        private Label lblSummary;
        private Button btnClear;
        private Button btnSwitch;
        private Button btnCompare;
        private StatusStrip statusCompare;
        private ToolStripProgressBar progressCompare;
        private ToolStripStatusLabel lblStatus;
        private Panel pnlBottom;
        private Button btnClose;
        private TableLayoutPanel tlpFiles;
        private Panel pnlLeftHeader;
        private Label lblLeftFile;
        private Button btnOpenLeft;
        private Panel pnlRightHeader;
        private Label lblRightFile;
        private Button btnOpenRight;
        private RichTextBox rtbLeft;
        private RichTextBox rtbRight;
        private ToolTip toolTip;
    }
}