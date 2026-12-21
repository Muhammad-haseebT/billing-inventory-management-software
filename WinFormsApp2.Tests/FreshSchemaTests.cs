using WinFormsApp2.Data;
using WinFormsApp2.Services;
using Xunit;

namespace WinFormsApp2.Tests;

[Collection("database")]
public class FreshSchemaTests
{
    [Fact]
    public void FreshInstall_MatchesMigratedSchema_AndSeedsNoAccount()
    {
        // Schema after old schema + migrations\001_phase1.sql
        TestDb.ResetToNewSchema();
        string migrated = TestDb.SchemaFingerprint();

        // Fresh install from CreateDatabase.sql (CREATE DATABASE / USE batches skipped)
        TestDb.DropAllTables();
        TestDb.ApplyFreshInstallScript();
        string fresh = TestDb.SchemaFingerprint();

        Assert.Equal(migrated, fresh);
        Assert.Equal(0, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.accounts"));
        Assert.Equal(1, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.schema_version WHERE version = 1"));
        Assert.Equal(3, TestDb.Scalar<int>("SELECT COUNT(*) FROM dbo.product"));
    }

    [Fact]
    public void SchemaGuard_ThrowsOnOldSchema_AndPassesOnNewSchema()
    {
        TestDb.ResetToOldSchema();
        TestDb.InitializeApp();

        var ex = Assert.Throws<StartupException>(() => SchemaCheck.EnsureSchemaVersion());
        Assert.Contains(@"Run migrations\001_phase1.sql", ex.Message);

        TestDb.ResetToNewSchema();
        SchemaCheck.EnsureSchemaVersion(); // must not throw
    }
}

public class AppLogTests
{
    [Fact]
    public void Error_WritesFullDetailToLogFile_AndReturnsShortErrorId()
    {
        string id = WinFormsApp2.Services.AppLog.Error("test context", new InvalidOperationException("boom detail"));

        Assert.Equal(8, id.Length);
        Assert.True(File.Exists(WinFormsApp2.Services.AppLog.LogFilePath));

        string text = File.ReadAllText(WinFormsApp2.Services.AppLog.LogFilePath);
        Assert.Contains($"ErrorId {id}", text);
        Assert.Contains("test context", text);
        Assert.Contains("boom detail", text);
    }
}
