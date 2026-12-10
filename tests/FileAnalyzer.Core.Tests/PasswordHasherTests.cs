using FileAnalyzer.Core.Authentication;
using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Tests;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void Verify_CorrectPassword_ReturnsTrue()
    {
        HashedPassword hashed = _hasher.Hash("Secret123!");

        Assert.True(_hasher.Verify("Secret123!", hashed.Hash, hashed.Salt, hashed.Iterations));
    }

    [Fact]
    public void Verify_WrongPassword_ReturnsFalse()
    {
        HashedPassword hashed = _hasher.Hash("Secret123!");

        Assert.False(_hasher.Verify("secret123!", hashed.Hash, hashed.Salt, hashed.Iterations));
    }

    [Fact]
    public void Hash_SamePasswordTwice_UsesDifferentSalts()
    {
        HashedPassword first = _hasher.Hash("Secret123!");
        HashedPassword second = _hasher.Hash("Secret123!");

        Assert.NotEqual(first.Salt, second.Salt);
        Assert.NotEqual(first.Hash, second.Hash);
    }

    [Fact]
    public void Verify_KnownPbkdf2Vector_ReturnsTrue()
    {
        // Salt = bytes 0..15, 600 000 iterations, PBKDF2-HMAC-SHA256, computed independently.
        const string salt = "AAECAwQFBgcICQoLDA0ODw==";
        const string hash = "PAkDxKhmTo6I24Xz38khUi6JR+kfY0v0vasoUGbAbbA=";

        Assert.True(_hasher.Verify("Secret123!", hash, salt, 600_000));
    }

    [Fact]
    public void Verify_InvalidBase64_ReturnsFalse()
    {
        HashedPassword hashed = _hasher.Hash("Secret123!");

        Assert.False(_hasher.Verify("Secret123!", hashed.Hash, "not-base64!", hashed.Iterations));
    }

    [Fact]
    public void Verify_IterationCountBelowMinimum_ReturnsFalse()
    {
        HashedPassword hashed = _hasher.Hash("Secret123!");

        Assert.False(_hasher.Verify("Secret123!", hashed.Hash, hashed.Salt, 1_000));
    }

    [Fact]
    public void Hash_BlankPassword_Throws()
    {
        Assert.Throws<ArgumentException>(() => _hasher.Hash("   "));
    }
}