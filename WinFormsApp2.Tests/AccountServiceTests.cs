using WinFormsApp2.Services;
using Xunit;

namespace WinFormsApp2.Tests;

[Collection("database")]
public class AccountServiceTests
{
    [Fact]
    public void Register_SavesBcryptHash()
    {
        TestDb.ResetToNewSchema();

        AccountService.Register("Alice", "Passw0rd@");

        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.accounts WHERE Username = N'Alice'"));
        string stored = TestDb.Scalar<string>("SELECT Password FROM dbo.accounts WHERE Username = N'Alice'");
        Assert.NotEqual("Passw0rd@", stored);
        Assert.StartsWith("$2", stored);
        Assert.True(BCrypt.Net.BCrypt.Verify("Passw0rd@", stored));
    }

    [Fact]
    public void Register_DuplicateUsername_ThrowsFriendlyValidationException()
    {
        TestDb.ResetToNewSchema();
        AccountService.Register("Bob", "Passw0rd@");

        var ex = Assert.Throws<ValidationException>(() =>
            AccountService.Register("Bob", "Passw0rd@"));
        Assert.Equal("Username already exists", ex.Message);
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.accounts"));
    }

    [Fact]
    public async Task Register_ParallelSameUsername_OneSucceedsOneFriendlyError()
    {
        TestDb.ResetToNewSchema();

        using var gate = new ManualResetEventSlim(false);
        var tasks = Enumerable.Range(0, 2)
            .Select(_ => Task.Run(() =>
            {
                gate.Wait();
                try
                {
                    AccountService.Register("RaceUser", "Passw0rd@");
                    return (Exception?)null;
                }
                catch (Exception ex)
                {
                    return ex;
                }
            }))
            .ToArray();

        gate.Set();
        Exception?[] results = await Task.WhenAll(tasks);

        Assert.Equal(1, results.Count(r => r is null));
        Exception? error = Assert.Single(results, r => r is not null);
        ValidationException validation = Assert.IsType<ValidationException>(error);
        Assert.Equal("Username already exists", validation.Message);
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.accounts WHERE Username = N'RaceUser'"));
    }
}
