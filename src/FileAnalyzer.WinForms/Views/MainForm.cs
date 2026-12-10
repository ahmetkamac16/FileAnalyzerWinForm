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
    }
}