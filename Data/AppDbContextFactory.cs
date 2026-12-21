using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace WinFormsApp2.Data
{
    /// <summary>
    /// Design-time factory used by the <c>dotnet ef</c> tooling (migrations, scaffolding).
    /// Reads the connection string from the environment variable
    /// <c>ConnectionStrings__DefaultConnection</c> first, then appsettings.json.
    /// Walks up from the current directory to find appsettings.json (BUG-041).
    /// </summary>
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            // Walk up from the current directory to the first folder with appsettings.json.
            DirectoryInfo? dir = new DirectoryInfo(Directory.GetCurrentDirectory());
            while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "appsettings.json")))
                dir = dir.Parent;

            string basePath = dir?.FullName ?? Directory.GetCurrentDirectory();

            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
                .AddEnvironmentVariables() // overrides JSON when set
                .Build();

            string connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' not found. Set the environment variable " +
                    "ConnectionStrings__DefaultConnection or add appsettings.json.");

            DbContextOptionsBuilder<AppDbContext> optionsBuilder = new();
            optionsBuilder.UseSqlServer(connectionString);

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
