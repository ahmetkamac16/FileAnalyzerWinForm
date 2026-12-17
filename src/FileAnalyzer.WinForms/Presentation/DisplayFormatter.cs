namespace FileAnalyzer.WinForms.Presentation
{
    public static class DisplayFormatter
    {
        private const double Kilobyte = 1024;
        private const double Megabyte = Kilobyte * 1024;

        public static string FormatSize(long bytes)
        {
            if (bytes < Kilobyte)
            {
                return $"{bytes} B";
            }

            if (bytes < Megabyte)
            {
                return $"{bytes / Kilobyte:0.#} KB";
            }

            return $"{bytes / Megabyte:0.#} MB";
        }

        public static string FormatDate(DateTime date) => date.ToString("yyyy-MM-dd HH:mm");

        public static string FormatPercent(double ratio) => $"{ratio * 100:0.#}%";
    }
}