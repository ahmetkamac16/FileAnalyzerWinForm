using System.Text;
using DiffPlex;
using DiffPlex.Chunkers;
using DiffPlex.DiffBuilder;
using DiffPlex.DiffBuilder.Model;

namespace FileAnalyzer.Core.TextComparison
{
    public class TextDiffer
    {
        private readonly SideBySideDiffBuilder _builder =
            new(Differ.Instance, LineChunker.Instance, CharacterChunker.Instance);

        public TextComparisonResult Compare(string leftText, string rightText)
        {
            ArgumentNullException.ThrowIfNull(leftText);
            ArgumentNullException.ThrowIfNull(rightText);

            SideBySideDiffModel model = _builder.BuildDiffModel(
                leftText, rightText, ignoreWhitespace: false, ignoreCase: false);

            List<DiffLine> leftLines = model.OldText.Lines.Select(ToDiffLine).ToList();
            List<DiffLine> rightLines = model.NewText.Lines.Select(ToDiffLine).ToList();

            return new TextComparisonResult(leftLines, rightLines, CalculateSimilarity(leftLines, rightLines));
        }

        private static DiffLine ToDiffLine(DiffPiece piece)
        {
            DiffLineType type = ToLineType(piece.Type);

            if (type == DiffLineType.Empty)
            {
                return new DiffLine(null, type, string.Empty, []);
            }

            string text = piece.Text ?? string.Empty;

            IReadOnlyList<DiffSegment> segments = type == DiffLineType.Modified
                ? MergeSegments(piece.SubPieces)
                : text.Length == 0 ? [] : [new DiffSegment(text, type != DiffLineType.Unchanged)];

            return new DiffLine(piece.Position, type, text, segments);
        }

        private static DiffLineType ToLineType(ChangeType changeType) => changeType switch
        {
            ChangeType.Unchanged => DiffLineType.Unchanged,
            ChangeType.Deleted => DiffLineType.Deleted,
            ChangeType.Inserted => DiffLineType.Inserted,
            ChangeType.Modified => DiffLineType.Modified,
            ChangeType.Imaginary => DiffLineType.Empty,
            _ => throw new ArgumentOutOfRangeException(nameof(changeType), changeType, null)
        };

        private static IReadOnlyList<DiffSegment> MergeSegments(IEnumerable<DiffPiece> characters)
        {
            var segments = new List<DiffSegment>();
            var current = new StringBuilder();
            bool currentIsChanged = false;

            foreach (DiffPiece character in characters)
            {
                if (character.Type == ChangeType.Imaginary || string.IsNullOrEmpty(character.Text))
                {
                    continue;
                }

                bool isChanged = character.Type != ChangeType.Unchanged;

                if (current.Length > 0 && isChanged != currentIsChanged)
                {
                    segments.Add(new DiffSegment(current.ToString(), currentIsChanged));
                    current.Clear();
                }

                currentIsChanged = isChanged;
                current.Append(character.Text);
            }

            if (current.Length > 0)
            {
                segments.Add(new DiffSegment(current.ToString(), currentIsChanged));
            }

            return segments;
        }

        private static double CalculateSimilarity(IReadOnlyList<DiffLine> leftLines, IReadOnlyList<DiffLine> rightLines)
        {
            int leftLength = TotalLength(leftLines);
            int rightLength = TotalLength(rightLines);

            if (leftLength + rightLength == 0)
            {
                return 1;
            }

            int matched = leftLines.Sum(MatchedLength);
            return 2.0 * matched / (leftLength + rightLength);
        }

        private static int TotalLength(IEnumerable<DiffLine> lines) =>
            lines.Where(line => line.Type != DiffLineType.Empty).Sum(line => line.Text.Length + 1);

        private static int MatchedLength(DiffLine line) => line.Type switch
        {
            DiffLineType.Unchanged => line.Text.Length + 1,
            DiffLineType.Modified => line.Segments.Where(s => !s.IsChanged).Sum(s => s.Text.Length),
            _ => 0
        };
    }
}