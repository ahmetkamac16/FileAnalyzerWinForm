using FileAnalyzer.Core.TextComparison;

namespace FileAnalyzer.Core.Tests;

public class TextDifferTests
{
    private readonly TextDiffer _differ = new();

    [Fact]
    public void Compare_IdenticalTexts_AllLinesUnchanged()
    {
        TextComparisonResult result = _differ.Compare("bir\niki", "bir\niki");

        Assert.All(result.LeftLines, line => Assert.Equal(DiffLineType.Unchanged, line.Type));
        Assert.All(result.RightLines, line => Assert.Equal(DiffLineType.Unchanged, line.Type));
        Assert.Equal([1, 2], result.LeftLines.Select(line => line.Number));
        Assert.False(result.HasDifferences);
        Assert.Equal(1.0, result.Similarity);
    }

    [Fact]
    public void Compare_ChangedLine_HighlightsChangedCharacters()
    {
        TextComparisonResult result = _differ.Compare("ali ali ali\nahmet", "ali ali ali\nmehmet");

        DiffLine left = result.LeftLines[1];
        DiffLine right = result.RightLines[1];

        Assert.Equal(DiffLineType.Modified, left.Type);
        Assert.Equal(DiffLineType.Modified, right.Type);
        Assert.Equal([new DiffSegment("a", true), new DiffSegment("hmet", false)], left.Segments);
        Assert.Equal([new DiffSegment("me", true), new DiffSegment("hmet", false)], right.Segments);
        Assert.Equal(1, result.ModifiedLineCount);
    }

    [Fact]
    public void Compare_ChangedLine_SimilarityCountsMatchingCharacters()
    {
        // Left: 12 + 6 = 18, right: 12 + 7 = 19, matched: 12 ("ali ali ali" + line break) + 4 ("hmet").
        TextComparisonResult result = _differ.Compare("ali ali ali\nahmet", "ali ali ali\nmehmet");

        Assert.Equal(2.0 * 16 / 37, result.Similarity, precision: 10);
    }

    [Fact]
    public void Compare_InsertedLine_LeavesEmptyLineOnLeft()
    {
        TextComparisonResult result = _differ.Compare("a\nc", "a\nb\nc");

        Assert.Equal(
            [DiffLineType.Unchanged, DiffLineType.Empty, DiffLineType.Unchanged],
            result.LeftLines.Select(line => line.Type));
        Assert.Equal(
            [DiffLineType.Unchanged, DiffLineType.Inserted, DiffLineType.Unchanged],
            result.RightLines.Select(line => line.Type));
        Assert.Equal([1, null, 2], result.LeftLines.Select(line => line.Number));
        Assert.Equal([1, 2, 3], result.RightLines.Select(line => line.Number));
        Assert.Equal(1, result.InsertedLineCount);
    }

    [Fact]
    public void Compare_DeletedLine_LeavesEmptyLineOnRight()
    {
        TextComparisonResult result = _differ.Compare("a\nb\nc", "a\nc");

        Assert.Equal(DiffLineType.Deleted, result.LeftLines[1].Type);
        Assert.Equal(DiffLineType.Empty, result.RightLines[1].Type);
        Assert.Empty(result.RightLines[1].Segments);
        Assert.Equal(1, result.DeletedLineCount);
    }

    [Fact]
    public void Compare_CompletelyDifferentTexts_SimilarityIsZero()
    {
        TextComparisonResult result = _differ.Compare("abc", "xyz");

        Assert.Equal(DiffLineType.Modified, result.LeftLines[0].Type);
        Assert.Equal([new DiffSegment("abc", true)], result.LeftLines[0].Segments);
        Assert.Equal(0, result.Similarity);
    }

    [Fact]
    public void Compare_TrailingSpace_IsADifference()
    {
        TextComparisonResult result = _differ.Compare("elma", "elma ");

        Assert.True(result.HasDifferences);
        Assert.Equal([new DiffSegment("elma", false), new DiffSegment(" ", true)], result.RightLines[0].Segments);
    }

    [Fact]
    public void Compare_BothEmpty_AreIdentical()
    {
        TextComparisonResult result = _differ.Compare(string.Empty, string.Empty);

        Assert.False(result.HasDifferences);
        Assert.Equal(1.0, result.Similarity);
    }

    [Fact]
    public void Compare_AnyTexts_BothSidesHaveSameNumberOfLines()
    {
        TextComparisonResult result = _differ.Compare("a\nb\nc\nd", "x\nb\nd\ne\nf");

        Assert.Equal(result.LeftLines.Count, result.RightLines.Count);
    }

    [Fact]
    public void Compare_NullText_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => _differ.Compare(null!, "a"));
        Assert.Throws<ArgumentNullException>(() => _differ.Compare("a", null!));
    }
}