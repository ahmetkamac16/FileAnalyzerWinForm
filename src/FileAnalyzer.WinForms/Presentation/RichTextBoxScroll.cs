using System.Runtime.InteropServices;

namespace FileAnalyzer.WinForms.Presentation
{
    internal static class RichTextBoxScroll
    {
        private const int WM_USER = 0x0400;
        private const int EM_GETSCROLLPOS = WM_USER + 221;
        private const int EM_SETSCROLLPOS = WM_USER + 222;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref Point lParam);

        public static Point GetPosition(RichTextBox textBox)
        {
            Point position = Point.Empty;
            SendMessage(textBox.Handle, EM_GETSCROLLPOS, IntPtr.Zero, ref position);
            return position;
        }

        public static void SetPosition(RichTextBox textBox, Point position) =>
            SendMessage(textBox.Handle, EM_SETSCROLLPOS, IntPtr.Zero, ref position);
    }
}