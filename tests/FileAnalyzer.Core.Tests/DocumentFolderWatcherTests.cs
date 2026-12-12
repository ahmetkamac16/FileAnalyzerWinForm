using FileAnalyzer.Core.Documents;
using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Tests;

public class DocumentFolderWatcherTests : IDisposable
{
    private static readonly TimeSpan DebounceDelay = TimeSpan.FromMilliseconds(200);
    private static readonly TimeSpan EventTimeout = TimeSpan.FromSeconds(5);
    private static readonly TimeSpan QuietPeriod = TimeSpan.FromSeconds(1);
    private static readonly string[] Extensions = { ".txt", ".pdf" };

    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly DocumentFolderWatcher _watcher = new(DebounceDelay);
    private readonly SemaphoreSlim _notified = new(0);
    private int _notificationCount;

    public DocumentFolderWatcherTests()
    {
        Directory.CreateDirectory(_folder);

        _watcher.DocumentsChanged += (_, _) =>
        {
            Interlocked.Increment(ref _notificationCount);
            _notified.Release();
        };
    }

    public void Dispose()
    {
        _watcher.Dispose();
        _notified.Dispose();
        Directory.Delete(_folder, recursive: true);
    }

    private void CreateFile(string name) => File.WriteAllText(Path.Combine(_folder, name), "content");

    [Fact]
    public void FileCreated_RaisesDocumentsChanged()
    {
        _watcher.Start(_folder, Extensions);

        CreateFile("new.txt");

        Assert.True(_notified.Wait(EventTimeout));
    }

    [Fact]
    public void FileDeleted_RaisesDocumentsChanged()
    {
        CreateFile("old.pdf");
        _watcher.Start(_folder, Extensions);

        File.Delete(Path.Combine(_folder, "old.pdf"));

        Assert.True(_notified.Wait(EventTimeout));
    }

    [Fact]
    public void FileWithUnwatchedExtension_DoesNotRaise()
    {
        _watcher.Start(_folder, Extensions);

        CreateFile("image.png");

        Assert.False(_notified.Wait(QuietPeriod));
    }

    [Fact]
    public void ManyChanges_AreCombinedIntoSingleNotification()
    {
        _watcher.Start(_folder, Extensions);

        for (int i = 1; i <= 5; i++)
        {
            CreateFile($"file{i}.txt");
        }

        Assert.True(_notified.Wait(EventTimeout));
        Thread.Sleep(QuietPeriod);
        Assert.Equal(1, Volatile.Read(ref _notificationCount));
    }

    [Fact]
    public void Stop_PreventsFurtherNotifications()
    {
        _watcher.Start(_folder, Extensions);
        _watcher.Stop();

        CreateFile("new.txt");

        Assert.False(_notified.Wait(QuietPeriod));
    }

    [Fact]
    public void Start_MissingFolder_ThrowsDocumentFolderAccessException()
    {
        string missingFolder = Path.Combine(_folder, "missing");

        var exception = Assert.Throws<DocumentFolderAccessException>(() =>
            _watcher.Start(missingFolder, Extensions));

        Assert.Equal(missingFolder, exception.FolderPath);
    }

    [Fact]
    public void Dispose_CalledTwice_DoesNotThrow()
    {
        _watcher.Start(_folder, Extensions);

        _watcher.Dispose();
        _watcher.Dispose();
    }
}