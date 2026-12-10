using Microsoft.Extensions.Logging;

namespace FileAnalyzer.WinForms.Views
{
    public partial class MainForm : Form
    {
        private readonly ILogger<MainForm> _logger;

        public MainForm(ILogger<MainForm> logger)
        {
            InitializeComponent();
            _logger = logger;
        }

        public bool LogoutRequested { get; private set; }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutRequested = true;
            Close();
        }
    }
}