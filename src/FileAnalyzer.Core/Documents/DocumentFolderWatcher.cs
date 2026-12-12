using FileAnalyzer.Core.Exceptions;

namespace FileAnalyzer.Core.Documents
{
    public sealed class DocumentFolderWatcher : IDisposable
    {
        private readonly TimeSpan _debounceDelay;
        private readonly Timer _debounceTimer;
        private readonly object _sync = new();

        private FileSystemWatcher? _watcher;
        private HashSet<string> _extensions = new(StringComparer.OrdinalIgnoreCase);
        private bool _disposed;

        public DocumentFolderWatcher(TimeSpan debounceDelay)
        {
            _debounceDelay = debounceDelay;
            _debounceTimer = new Timer(_ => DocumentsChanged?.Invoke(this, EventArgs.Empty));
        }

        public event EventHandler? DocumentsChanged;

        public void Start(string folderPath, IEnumerable<string> extensions)
        {
            Stop();
            _extensions = new HashSet<string>(extensions, StringComparer.OrdinalIgnoreCase);

            FileSystemWatcher? watcher = null;
            try
            {
                watcher = new FileSystemWatcher(folderPath)
                {
                    NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
                    IncludeSubdirectories = false
                };

                watcher.Created += OnFileChanged;
                watcher.Changed += OnFileChanged;
                watcher.Deleted += OnFileChanged;
                watcher.Renamed += OnFileRenamed;
                watcher.Error += OnWatcherError;
                watcher.EnableRaisingEvents = true;

                _watcher = watcher;
            }
            catch (Exception ex) when (ex is ArgumentException
                                       || ex is IOException
                                       || ex is UnauthorizedAccessException)
            {
                watcher?.Dispose();
                throw new DocumentFolderAccessException(folderPath, ex);
            }
        }

        public void Stop()
        {
            if (_watcher == null)
            {
                return;
            }

            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            _watcher = null;

            lock (_sync)
            {
                if (!_disposed)
                {
                    _debounceTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
                }
            }
        }

        public void Dispose()
        {
            lock (_sync)
            {
                if (_disposed)
                {
                    return;
                }

                _disposed = true;
            }

            Stop();
            _debounceTimer.Dispose();
        }

        private void OnFileChanged(object sender, FileSystemEventArgs e)
        {
            if (IsWatchedFile(e.FullPath))
            {
                ScheduleNotification();
            }
        }

        private void OnFileRenamed(object sender, RenamedEventArgs e)
        {
            if (IsWatchedFile(e.FullPath) || IsWatchedFile(e.OldFullPath))
            {
                ScheduleNotification();
            }
        }

        private void OnWatcherError(object sender, ErrorEventArgs e) => ScheduleNotification();

        private bool IsWatchedFile(string path) => _extensions.Contains(Path.GetExtension(path));

        private void ScheduleNotification()
        {
            lock (_sync)
            {
                if (!_disposed)
                {
                    _debounceTimer.Change(_debounceDelay, Timeout.InfiniteTimeSpan);
                }
            }
        }
    }
}