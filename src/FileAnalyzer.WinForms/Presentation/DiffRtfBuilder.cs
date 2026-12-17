using System.Text;
using FileAnalyzer.Core.TextComparison;

namespace FileAnalyzer.WinForms.Presentation
{
    public static class DiffRtfBuilder
    {
        // Indexes in the RTF color table. Index 0 is the default text color.
        private const int NumberColor = 1;
        private const int LineColor = 2;
        private const int ChangeColor = 3;

        private const string LeftColors =
            @"{\colortbl;\red140\green140\blue140;\red255\green235\blue233;\red255\green175\blue165;}";
        private const string RightColors =
            @"{\colortbl;\red140\green140\blue140;\red230\green255\blue236;\red150\green230\blue170;}";

        public static string Build(IReadOnlyList<DiffLine> lines, ComparisonSide side)
        {
            int numberWidth = lines.Select(line => line.Number ?? 0).DefaultIfEmpty(0).Max().ToString().Length;

            var rtf = new StringBuilder();
            rtf.Append(@"{\rtf1\ansi\deff0{\fonttbl{\f0\fmodern Consolas;}}");
            rtf.Append(side == ComparisonSide.Left ? LeftColors : RightColors);
            rtf.Append(@"\f0\fs20 ");

            foreach (DiffLine line in lines)
            {
                AppendLineNumber(rtf, line.Number, numberWidth);
                AppendSegments(rtf, line);
                rtf.Append(@"\par ");
            }

            rtf.Append('}');
            return rtf.ToString();
        }

        private static void AppendLineNumber(StringBuilder rtf, int? number, int width)
        {
            string text = (number?.ToString() ?? string.Empty).PadLeft(width) + "  ";

            rtf.Append(@"{\cf").Append(NumberColor).Append(' ');
            AppendEscaped(rtf, text);
            rtf.Append('}');
        }

        private static void AppendSegments(StringBuilder rtf, DiffLine line)
        {
            foreach (DiffSegment segment in line.Segments)
            {
                int? highlight = segment.IsChanged ? ChangeColor
                    : line.Type == DiffLineType.Modified ? LineColor
                    : null;

                if (highlight == null)
                {
                    AppendEscaped(rtf, segment.Text);
                    continue;
                }

                rtf.Append(@"{\highlight").Append(highlight.Value).Append(' ');
                AppendEscaped(rtf, segment.Text);
                rtf.Append('}');
            }
        }

        private static void AppendEscaped(StringBuilder rtf, string text)
        {
            foreach (char c in text)
            {
                switch (c)
                {
                    case '\\':
                        rtf.Append(@"\\");
                        break;
                    case '{':
                        rtf.Append(@"\{");
                        break;
                    case '}':
                        rtf.Append(@"\}");
                        break;
                    case '\t':
                        rtf.Append(@"\tab ");
                        break;
                    case < ' ':
                        rtf.Append(' ');
                        break;
                    case > '\x7f':
                        rtf.Append(@"\u").Append((short)c).Append('?');
                        break;
                    default:
                        rtf.Append(c);
                        break;
                }
            }
        }
    }
}