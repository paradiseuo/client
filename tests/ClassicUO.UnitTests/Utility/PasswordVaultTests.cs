using System;
using System.IO;
using ClassicUO.Utility;
using FluentAssertions;
using Xunit;

namespace ClassicUO.UnitTests.Utility;

public sealed class PasswordVaultTests : IDisposable
{
    private readonly string _folder = Directory.CreateTempSubdirectory("password-vault-").FullName;

    public PasswordVaultTests() => PasswordVault.KeyFolderOverride = _folder;

    public void Dispose()
    {
        PasswordVault.KeyFolderOverride = null;
        Directory.Delete(_folder, true);
    }

    [Fact]
    public void Password_ComesBackUnchanged() =>
        Crypter.Decrypt(Crypter.Encrypt("Tr0ub4dor & 3")).Should().Be("Tr0ub4dor & 3");

    [Fact]
    public void SamePassword_NeverLooksTheSameTwice() =>
        PasswordVault.Encrypt("password").Should().NotBe(PasswordVault.Encrypt("password"));

    [Fact]
    public void WithoutTheKey_NothingComesBack()
    {
        string saved = PasswordVault.Encrypt("password");
        File.Delete(Path.Combine(_folder, "login.key"));

        PasswordVault.Decrypt(saved).Should().BeEmpty();
    }

    [Fact]
    public void ChangedText_NothingComesBack()
    {
        char[] saved = PasswordVault.Encrypt("password").ToCharArray();
        saved[10] = saved[10] == 'A' ? 'B' : 'A';

        PasswordVault.Decrypt(new string(saved)).Should().BeEmpty();
    }

    [Fact]
    public void DamagedKey_IsReplaced()
    {
        File.WriteAllText(Path.Combine(_folder, "login.key"), "short");

        PasswordVault.Decrypt(PasswordVault.Encrypt("password")).Should().Be("password");
    }

    [Fact]
    public void Empty_StaysEmpty() => PasswordVault.Encrypt("").Should().BeEmpty();

    [Fact]
    public void OldFormat_IsStillRead()
    {
        string key = Environment.MachineName;
        string old = "1-" + ((byte)('a' ^ key[0])).ToString("X2");

        Crypter.Decrypt(old).Should().Be("a");
        Crypter.IsCurrent(old).Should().BeFalse();
    }
}
