using FileAnalyzer.Core.Authentication;
using FileAnalyzer.Core.Exceptions;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class TxtUserRepositoryTests : IDisposable
{
    private readonly string _folder =
        Path.Combine(Path.GetTempPath(), "FileAnalyzerTests", Guid.NewGuid().ToString());

    private readonly string _filePath;
    private readonly TxtUserRepository _repository;

    public TxtUserRepositoryTests()
    {
        _filePath = Path.Combine(_folder, "Users", "users.txt");
        _repository = new TxtUserRepository(_filePath);
    }

    public void Dispose()
    {
        if (Directory.Exists(_folder))
        {
            Directory.Delete(_folder, recursive: true);
        }
    }

    [Fact]
    public void GetByUsername_FileDoesNotExist_ReturnsNull()
    {
        Assert.Null(_repository.GetByUsername("ahmet"));
    }

    [Fact]
    public void Add_CreatesFolderAndWritesExpectedFormat()
    {
        _repository.Add(new User("ahmet", "hash", "salt", 600_000));

        Assert.Equal("ahmet|600000|salt|hash" + Environment.NewLine, File.ReadAllText(_filePath));
    }

    [Fact]
    public void Add_ThenGetByUsername_ReturnsSameUser()
    {
        var user = new User("ahmet", "hash", "salt", 600_000);
        _repository.Add(user);

        Assert.Equal(user, _repository.GetByUsername("ahmet"));
    }

    [Fact]
    public void GetByUsername_IsCaseInsensitive()
    {
        _repository.Add(new User("ahmet", "hash", "salt", 600_000));

        Assert.Equal("ahmet", _repository.GetByUsername("AHMET")?.Username);
    }

    [Fact]
    public void GetByUsername_SkipsBlankLines()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, Environment.NewLine + "ahmet|600000|salt|hash" + Environment.NewLine + Environment.NewLine);

        Assert.NotNull(_repository.GetByUsername("ahmet"));
    }

    [Theory]
    [InlineData("ahmet|600000|salt")]
    [InlineData("ahmet|abc|salt|hash")]
    [InlineData("ahmet|0|salt|hash")]
    [InlineData("ahmet|600000| |hash")]
    public void GetByUsername_InvalidRecord_ThrowsUserStoreException(string invalidLine)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        File.WriteAllText(_filePath, invalidLine + Environment.NewLine);

        Assert.Throws<UserStoreException>(() => _repository.GetByUsername("ahmet"));
    }
}