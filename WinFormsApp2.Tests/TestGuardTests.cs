using WinFormsApp2.Testing;
using Xunit;

namespace WinFormsApp2.Tests;

public class TestGuardTests
{
    [Fact]
    public void AcceptsTestDatabase()
    {
        TestGuard.RequireTestDatabase("Server=localhost;Database=AP_Project_Test;Integrated Security=True;TrustServerCertificate=True;");
    }

    [Theory]
    [InlineData("Server=localhost;Database=AP_Project;Integrated Security=True;TrustServerCertificate=True;")]
    [InlineData("Server=localhost;Initial Catalog=AP_Project;Application Name=AP_Project_Test;Integrated Security=True;TrustServerCertificate=True;")]
    [InlineData("Server=localhost;Initial Catalog=AP_Project;Integrated Security=True;TrustServerCertificate=True;")]
    [InlineData("")]
    [InlineData("Server=localhost;Database=AP_Project_Tests;Integrated Security=True;TrustServerCertificate=True;")]
    [InlineData("Server=localhost;Database=AP_Project_Test2;Integrated Security=True;TrustServerCertificate=True;")]
    [InlineData("Server=localhost;Database=xAP_Project_Test;Integrated Security=True;TrustServerCertificate=True;")]
    [InlineData("Server=localhost;Initial Catalog=AP_Project;Integrated Security=True;TrustServerCertificate=True")]
    [InlineData("Server=localhost;Initial Catalog=AP_Project;Application Name=AP_Project_Test")]
    public void RejectsNonTestDatabase(string connectionString)
    {
        Assert.ThrowsAny<Exception>(() => TestGuard.RequireTestDatabase(connectionString));
    }
}